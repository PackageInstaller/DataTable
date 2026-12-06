using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

[CreateAssetMenu(menuName = "VR/Graphic Profile")]
public class GraphicProfile : ScriptableObject
{
	public enum QualityLevel
	{
		Unknown,
		Custom,
		Eco,
		Low,
		Middle,
		High
	}

	public enum CommonLevel
	{
		Low,
		Middle,
		High
	}

	public enum BloomMode
	{
		Default,
		DirectSub,
		Adjust1
	}

	[Serializable]
	public class QualitySetting
	{
		public QualityLevel level;

		public int qualityIndex;

		public CommonLevel resolution;

		public CommonLevel effectLevel;

		public bool paa;

		public bool highFrameRate;

		public CommonLevel msaa;

		public bool hdr;

		public QualitySetting(QualitySetting other)
		{
			level = other.level;
			qualityIndex = other.qualityIndex;
			resolution = other.resolution;
			effectLevel = other.effectLevel;
			paa = other.paa;
			highFrameRate = other.highFrameRate;
			msaa = other.msaa;
			hdr = other.hdr;
		}
	}

	[Serializable]
	public class BloomSetting
	{
		public BloomMode bloomMode;

		[Range(1f, 3f)]
		public int startHalfRes = 2;

		[Range(2f, 16f)]
		public int maxIteration = 8;

		[Range(1f, 5f)]
		public int startDownSample = 2;

		public void Apply()
		{
			if (bloomMode == BloomMode.DirectSub)
			{
				Shader.EnableKeyword("_BLOOM_DIRECTSUB");
				Shader.DisableKeyword("_BLOOM_ADJUST1");
			}
			else if (bloomMode == BloomMode.Adjust1)
			{
				Shader.DisableKeyword("_BLOOM_DIRECTSUB");
				Shader.EnableKeyword("_BLOOM_ADJUST1");
			}
			else
			{
				Shader.DisableKeyword("_BLOOM_DIRECTSUB");
				Shader.DisableKeyword("_BLOOM_ADJUST1");
			}
			PostProcessPass.bloomSetting.startHalfRes = startHalfRes;
			PostProcessPass.bloomSetting.startDownSample = startDownSample;
			PostProcessPass.bloomSetting.maxIteration = maxIteration;
		}
	}

	[Serializable]
	public class FadeSetting
	{
		public Texture2D alphaMap;

		public float mapTiling = 200f;

		public float startDistance = 1f;

		public float endDistance = 0.5f;

		public void Apply()
		{
			Shader.SetGlobalTexture("_gFadeMap", alphaMap);
			Shader.SetGlobalFloat("_gFadeTexTiling", mapTiling);
			Shader.SetGlobalFloat("_gFadeStartDistance", startDistance);
			Shader.SetGlobalFloat("_gFadeEndDistance", endDistance);
		}
	}

	[Serializable]
	public class GPUPerfBench
	{
		[Serializable]
		public class GPUPerf
		{
			public string model;

			public double score;
		}

		public double highEndGPUScore_android;

		public double middleEndGPUScore_android;

		public double highEndGPUScore_ios;

		public double middleEndGPUScore_ios;

		public GPUPerf[] perfData;

		private Dictionary<string, double> _modelPerf = new Dictionary<string, double>();

		public static GPUPerfBench FromJson(string json)
		{
			GPUPerfBench gPUPerfBench = JsonUtility.FromJson<GPUPerfBench>(json);
			GPUPerf[] array = gPUPerfBench.perfData;
			foreach (GPUPerf gPUPerf in array)
			{
				gPUPerfBench._modelPerf.Add(gPUPerf.model, gPUPerf.score);
			}
			return gPUPerfBench;
		}

		public QualityLevel GetQualityLevel(string gpuName)
		{
			double? item = QueryPerformance(gpuName).Performance;
			if (item.HasValue)
			{
				if (item.Value >= highEndGPUScore_android)
				{
					return QualityLevel.High;
				}
				if (item.Value >= middleEndGPUScore_android)
				{
					return QualityLevel.Middle;
				}
				return QualityLevel.Low;
			}
			return QualityLevel.Unknown;
		}

		private (double? Performance, bool Estimated) QueryPerformance(string input)
		{
			string normalizedInput = NormalizeString(input);
			if (normalizedInput.Length == 0)
			{
				return (Performance: null, Estimated: false);
			}
			List<double> list = (from pair in _modelPerf
				where NormalizeString(pair.Key) == normalizedInput
				select pair.Value).ToList();
			if (list.Count < 1 && normalizedInput.Contains("Apple"))
			{
				list = (from pair in _modelPerf
					where ExtractAppleModel(pair.Key) == ExtractAppleModel(normalizedInput)
					select pair.Value).ToList();
			}
			if (list.Count >= 1)
			{
				return (Performance: Math.Floor(list.get_Item(0)), Estimated: false);
			}
			if (normalizedInput.Contains("Mali"))
			{
				return QueryMali(normalizedInput);
			}
			if (normalizedInput.Contains("Adreno"))
			{
				return QueryAdreno(normalizedInput);
			}
			return (Performance: null, Estimated: false);
			static string ExtractAppleModel(string text)
			{
				if (!text.Contains(" "))
				{
					return "";
				}
				return text.Split(' ')[1];
			}
			static int ExtractNumber(string input2)
			{
				Match match = Regex.Match(input2, "\\d+");
				if (match.Success)
				{
					return int.Parse(match.Value);
				}
				return -1;
			}
			static string NormalizeString(string text)
			{
				if (text.Contains("Adreno"))
				{
					text = text.Replace("(TM)", "").Trim();
				}
				else if (text.Contains("Mali") || text.Contains("Immortalis"))
				{
					text = text.Replace("_", "-").Trim();
				}
				else
				{
					if (!text.Contains("PowerVR"))
					{
						if (text.Contains("Apple A"))
						{
							return text;
						}
						return "";
					}
					text = text.Replace("Rogue ", "").Trim();
				}
				text = Regex.Replace(text, "\\s{2,}", " ");
				return text;
			}
			(double? Performance, bool Estimated) QueryAdreno(string input2)
			{
				int queryNumber = ExtractNumber(input2);
				if (queryNumber != -1)
				{
					KeyValuePair<string, double> keyValuePair = (from pair in _modelPerf
						where pair.Key.Contains("Adreno") && ExtractNumber(pair.Key) != -1
						orderby Math.Abs(queryNumber - ExtractNumber(pair.Key))
						select pair).FirstOrDefault();
					if (keyValuePair.Key != null)
					{
						return (Performance: Math.Floor(keyValuePair.Value), Estimated: true);
					}
				}
				return (Performance: null, Estimated: false);
			}
			(double? Performance, bool Estimated) QueryMali(string text)
			{
				string inputPrefix = text.Split(' ')[0];
				List<double> source = (from pair in _modelPerf
					where pair.Key.Contains(inputPrefix)
					select pair.Value).ToList();
				if (source.Any())
				{
					return (Performance: Math.Floor(source.Average()), Estimated: true);
				}
				if (int.TryParse(Regex.Match(inputPrefix.Split('-')[1], "\\d+").Value, out var numberPart))
				{
					KeyValuePair<string, double> keyValuePair = (from pair in _modelPerf
						where (pair.Key.Contains("Mali") || pair.Key.Contains("Immortalis")) && Regex.IsMatch(pair.Key, "G\\d+")
						orderby Math.Abs(numberPart - int.Parse(Regex.Match(pair.Key, "\\d+").Value))
						select pair).FirstOrDefault();
					if (keyValuePair.Key != null)
					{
						return (Performance: Math.Floor(keyValuePair.Value), Estimated: true);
					}
				}
				return (Performance: null, Estimated: false);
			}
		}
	}

	public TextAsset gpuPerfBenchJson;

	public QualitySetting[] settings;

	public BloomSetting bloomSetting;

	public FadeSetting fadeSetting;

	private QualitySetting _customSetting;

	public QualitySetting GetSetting(QualityLevel level)
	{
		switch (level)
		{
		case QualityLevel.Custom:
			return _customSetting;
		default:
		{
			QualitySetting[] array = settings;
			foreach (QualitySetting qualitySetting in array)
			{
				if (qualitySetting.level == level)
				{
					return qualitySetting;
				}
			}
			break;
		}
		case QualityLevel.Unknown:
			break;
		}
		return null;
	}

	public QualityLevel GetLevelByGPUName(string name)
	{
		return GPUPerfBench.FromJson(gpuPerfBenchJson.text)?.GetQualityLevel(name) ?? QualityLevel.Unknown;
	}

	private void Awake()
	{
		QualitySetting[] array = settings;
		foreach (QualitySetting qualitySetting in array)
		{
			if (qualitySetting.level == QualityLevel.Custom)
			{
				_customSetting = new QualitySetting(qualitySetting);
			}
		}
	}
}
