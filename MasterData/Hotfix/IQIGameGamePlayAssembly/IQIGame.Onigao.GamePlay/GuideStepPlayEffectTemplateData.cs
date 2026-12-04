using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class GuideStepPlayEffectTemplateData : IReusableClass
{
	private const int PlayEffectExpectedPartsCount = 9;

	public GuideStepTemplateType templateType => GuideStepTemplateType.PlayEffect;

	public int order { get; set; }

	public int effectID { get; set; }

	public string guidePath { get; set; }

	public float offsetX { get; set; }

	public float offsetY { get; set; }

	public int startTime { get; set; }

	public int closeTime { get; set; }

	public float scaleX { get; set; }

	public float scaleY { get; set; }

	public uint MaxStore => 5u;

	public GuideStepPlayEffectTemplateData Sync(string effectStr, int guideStepId = 0)
	{
		if (effectStr == null || string.IsNullOrEmpty(effectStr))
		{
			return null;
		}
		string[] array = effectStr.Split(',');
		if (array.Length != 9)
		{
			LogGame.LogError($"子引导播放特效配置错误, 长度应该为{9}, 实际长度为{array.Length} guideStep.id = {guideStepId}");
			return null;
		}
		if (int.TryParse(array[0], out var result))
		{
			order = result;
		}
		if (int.TryParse(array[1], out var result2))
		{
			effectID = result2;
		}
		guidePath = array[2].Replace(" ", "").Trim('"').ToString();
		if (float.TryParse(array[3], out var result3))
		{
			offsetX = result3;
		}
		if (float.TryParse(array[4], out var result4))
		{
			offsetY = result4;
		}
		if (int.TryParse(array[5], out var result5))
		{
			startTime = result5;
		}
		if (int.TryParse(array[6], out var result6))
		{
			closeTime = result6;
		}
		if (float.TryParse(array[7], out var result7))
		{
			scaleX = result7;
		}
		if (float.TryParse(array[8], out var result8))
		{
			scaleY = result8;
		}
		return this;
	}

	public void Clear()
	{
		order = 0;
		effectID = 0;
		guidePath = null;
		offsetX = 0f;
		offsetY = 0f;
		startTime = 0;
		closeTime = 0;
		scaleX = 0f;
		scaleY = 0f;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool<GuideStepPlayEffectTemplateData>.Put(this);
	}

	public static GuideStepPlayEffectTemplateData NewFromPool()
	{
		return ClassPool<GuideStepPlayEffectTemplateData>.Get();
	}
}
