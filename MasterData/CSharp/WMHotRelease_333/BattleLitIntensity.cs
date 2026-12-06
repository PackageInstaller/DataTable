using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleLitIntensity : HotBehaviour
{
	public bool test;

	private AnimationCurve curve;

	public static float ORIGIN_LIGHT_INTENSITY = 0.4f;

	public static float ORIGIN_COLOR_INTENSITY = 1f;

	public const float MAX_LIGHT_INTENSITY = 8f;

	public const float Max_COLOR_INTENSITY = 8f;

	private List<ILitIntensity> _elements = new List<ILitIntensity>();

	private float _tick;

	private bool _execute;

	private float _endTime = 1f;

	public static BattleLitIntensity inst
	{
		[CompilerGenerated]
		get
		{
			return GameCamera.inst.litIntensityCtrl;
		}
	}

	private void Start()
	{
		LoadCurve();
	}

	public void Play()
	{
		if (WMUtilPlatform.IsEditor)
		{
			LoadCurve();
		}
		_tick = 0f;
		_execute = true;
	}

	public void Stop()
	{
		_tick = 0f;
		_execute = false;
	}

	public float LightIntensityByPercent(float percent)
	{
		return (8f - ORIGIN_LIGHT_INTENSITY) * percent + ORIGIN_LIGHT_INTENSITY;
	}

	public float ColorIntensityByPercent(float percent)
	{
		return (8f - ORIGIN_COLOR_INTENSITY) * percent + ORIGIN_COLOR_INTENSITY;
	}

	public void Add(ILitIntensity e)
	{
		_elements.Add(e);
	}

	private void Execute(float tick)
	{
		float percent = curve.Evaluate(tick);
		for (int num = _elements.Count - 1; num >= 0; num--)
		{
			if (_elements.get_Item(num) != null)
			{
				_elements.get_Item(num).LitIntensity(percent);
			}
			else
			{
				_elements.RemoveAt(num);
			}
		}
	}

	private void Revert()
	{
		for (int num = _elements.Count - 1; num >= 0; num--)
		{
			if (_elements.get_Item(num) != null)
			{
				_elements.get_Item(num).Revert();
			}
			else
			{
				_elements.RemoveAt(num);
			}
		}
	}

	public void Clear()
	{
		_elements.Clear();
	}

	private void LoadCurve()
	{
		string path = "Battle/other/BattleLitIntensity.json.txt";
		TextAsset textAsset = WMResources.Load<TextAsset>(path, showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			Debug.LogError("没有找到配置文件 BattleLitIntensity, 使用默认数据");
			Keyframe keyframe = default;
			Keyframe keyframe2 = new Keyframe
			{
				time = 0.5f
			};
			curve = new AnimationCurve(keyframe, keyframe2);
		}
		else
		{
			string[] array = textAsset.text.Split(';');
			Keyframe[] array2 = new Keyframe[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Keyframe keyframe3 = default;
				string[] array3 = array[i].Split(',');
				int num = 0;
				keyframe3.time = float.Parse(array3[num++]);
				keyframe3.value = float.Parse(array3[num++]);
				keyframe3.inTangent = float.Parse(array3[num++]);
				keyframe3.outTangent = float.Parse(array3[num++]);
				keyframe3.inWeight = float.Parse(array3[num++]);
				keyframe3.outWeight = float.Parse(array3[num++]);
				keyframe3.weightedMode = (WeightedMode)int.Parse(array3[num++]);
				array2[i] = keyframe3;
			}
			curve = new AnimationCurve(array2);
		}
		_endTime = curve.get_Item(curve.length - 1).time;
	}
}
