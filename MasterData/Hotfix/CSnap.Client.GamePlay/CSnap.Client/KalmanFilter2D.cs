using UnityEngine;

namespace CSnap.Client;

public class KalmanFilter2D
{
	private Vector2 estimate;

	private Vector2 errorCovariance;

	private float processNoise = 0.001f;

	private float measurementNoise = 0.05f;

	public Vector2 Filter(Vector2 measurement)
	{
		errorCovariance += Vector2.one * processNoise;
		Vector2 vector = errorCovariance / (errorCovariance + Vector2.one * measurementNoise);
		estimate += vector * (measurement - estimate);
		errorCovariance = (Vector2.one - vector) * errorCovariance;
		return estimate;
	}

	public void SetMeasurementNoise(float value)
	{
		measurementNoise = value * 0.05f;
	}
}
