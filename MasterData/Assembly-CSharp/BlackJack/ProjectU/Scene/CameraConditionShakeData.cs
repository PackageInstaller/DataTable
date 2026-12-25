using System;
using Cinemachine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class CameraConditionShakeData : IEquatable<CameraConditionShakeData>
{
	public bool IsConditionMatch;

	public bool IsNoiseEnabled;

	public float Amplitude;

	public float Frequncy;

	public NoiseSettings NoiseSetting;

	public bool Equals(CameraConditionShakeData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (IsConditionMatch == p1.IsConditionMatch && IsNoiseEnabled == p1.IsNoiseEnabled && Amplitude == p1.Amplitude && Frequncy == p1.Frequncy)
		{
			return NoiseSetting == p1.NoiseSetting;
		}
		return false;
	}
}
