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

	public bool Equals(CameraConditionShakeData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (IsConditionMatch == _1.IsConditionMatch && IsNoiseEnabled == _1.IsNoiseEnabled && Amplitude == _1.Amplitude && Frequncy == _1.Frequncy)
		{
			return NoiseSetting == _1.NoiseSetting;
		}
		return false;
	}
}
