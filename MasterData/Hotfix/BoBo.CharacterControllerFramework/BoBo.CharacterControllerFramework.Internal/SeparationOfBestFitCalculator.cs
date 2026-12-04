using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class SeparationOfBestFitCalculator
{
	private const int maxIterations = 10;

	private static readonly float[] errors = new float[5];

	public static Vector3 GetSeparationOfBestFit(Vector3[] directions, float[] distances, int n)
	{
		Vector3 initialGuess = GetInitialGuess(directions, distances, n);
		for (int i = 0; i < 10; i++)
		{
			PopulateErrors(initialGuess, directions, distances, n);
			Vector3 gradient = GetGradient(directions, n);
			if (Math.IsNearlyZero(gradient) || !TryGetStep(gradient, directions, n, out var step))
			{
				break;
			}
			initialGuess += step;
		}
		return initialGuess;
	}

	private static Vector3 GetGradientAt(Vector3 x, Vector3[] directions, float[] distances, int n)
	{
		PopulateErrors(x, directions, distances, n);
		return GetGradient(directions, n);
	}

	private static Vector3 GetInitialGuess(Vector3[] directions, float[] distances, int n)
	{
		Vector3 result = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < n; i++)
		{
			result += distances[i] * directions[i];
		}
		return result;
	}

	private static void PopulateErrors(Vector3 x, Vector3[] directions, float[] distances, int n)
	{
		for (int i = 0; i < n; i++)
		{
			errors[i] = Math.Dot(x, directions[i]) - distances[i];
		}
	}

	private static Vector3 GetGradient(Vector3[] directions, int n)
	{
		Vector3 result = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < n; i++)
		{
			result += errors[i] * directions[i];
		}
		return result;
	}

	private static bool TryGetStep(Vector3 gradient, Vector3[] directions, int n, out Vector3 step)
	{
		float num = 0f;
		float num2 = 0f;
		Vector3 vector = Math.Normalized(gradient);
		for (int i = 0; i < n; i++)
		{
			float num3 = Math.Dot(vector, directions[i]);
			num += num3 * errors[i];
			num2 += num3 * num3;
		}
		if (Math.IsNearlyZero(num2))
		{
			step = default;
			return false;
		}
		step = (0f - num) / num2 * vector;
		return true;
	}
}
