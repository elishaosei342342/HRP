import os
import numpy as np
import onnxruntime as ort
from flask import Flask, request, jsonify

app = Flask(__name__)

# ==========================
# Load ONNX models
# ==========================
MODEL_DIR = os.path.dirname(os.path.abspath(__file__))

models = {
    "diabetes": ort.InferenceSession(os.path.join(MODEL_DIR, "diabetes_model.onnx")),
    "stroke": ort.InferenceSession(os.path.join(MODEL_DIR, "stroke_model.onnx")),
    "heart": ort.InferenceSession(os.path.join(MODEL_DIR, "heart_disease_model.onnx")),
}

# Helper: Run prediction
def run_inference(model, input_data):
    input_name = model.get_inputs()[0].name
    output_name = model.get_outputs()[0].name

    # Convert input into correct shape (batch_size, n_features)
    input_array = np.array(input_data, dtype=np.float32).reshape(1, -1)

    pred = model.run([output_name], {input_name: input_array})[0]
    prediction = int(np.argmax(pred, axis=1)[0]) if pred.ndim > 1 else int(pred[0])

    return prediction


# ==========================
# API Endpoints
# ==========================

@app.route("/")
def home():
    return jsonify({
        "message": "Medical Risk Prediction API",
        "models": list(models.keys()),
        "usage": {
            "endpoint": "/predict/<disease>",
            "method": "POST",
            "example_input": {"features": [1, 2, 3, 4]}
        }
    })


@app.route("/predict/<disease>", methods=["POST"])
def predict(disease):
    if disease not in models:
        return jsonify({"error": f"Unknown model: {disease}"}), 400

    data = request.get_json()
    if not data or "features" not in data:
        return jsonify({"error": "Request must contain 'features' list"}), 400

    try:
        features = data["features"]
        prediction = run_inference(models[disease], features)
        return jsonify({
            "disease": disease,
            "prediction": prediction,
            "status": "positive" if prediction == 1 else "negative"
        })
    except Exception as e:
        return jsonify({"error": str(e)}), 500


# ==========================
# Run Flask App
# ==========================
if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5001, debug=True)
