using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GerstnerWaveData", menuName = "Crest/Gerstner Wave Data", order = 10001)]
public class GerstnerWaveDataAsset : ScriptableObject
{
	[Serializable]
	public struct WaveComponent
	{
		public float twoPiOverWavelength;

		public float amplitude;

		public float waveDirectionX;

		public float waveDirectionZ;

		public float omega;

		public float phase;

		public float chopAmplitude;

		public float amplitude2;

		public float chopAmplitude2;

		public float phase2;
	}

	[Serializable]
	public struct CascadeData
	{
		public int startIndex;

		public int waveCount;

		public float minWavelength;

		public float maxWavelength;
	}

	[Header("Wave Data")]
	public WaveComponent[] waves;

	[Header("Cascade Information")]
	public CascadeData[] cascades;

	[Header("Generation Parameters")]
	public int componentsPerOctave;

	public int randomSeed;

	public float windSpeed;

	public float gravity;

	public string spectrumName;

	public WaveComponent[] GetCascadeWaves(int cascadeIndex)
	{
		if (cascadeIndex < 0 || cascadeIndex >= cascades.Length)
		{
			return null;
		}
		if (waves == null || waves.Length == 0)
		{
			return null;
		}
		CascadeData cascadeData = cascades[cascadeIndex];
		if (cascadeData.startIndex < 0 || cascadeData.startIndex >= waves.Length)
		{
			return null;
		}
		int num = Mathf.Min(cascadeData.waveCount, waves.Length - cascadeData.startIndex);
		if (num <= 0)
		{
			return null;
		}
		WaveComponent[] array = new WaveComponent[num];
		Array.Copy(waves, cascadeData.startIndex, array, 0, num);
		return array;
	}
}
