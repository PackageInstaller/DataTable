using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class GuideStepClickAreaTemplateData : IReusableClass
{
	private const int ClickAreaExpectedPartsCount = 17;

	public GuideStepTemplateType templateType => GuideStepTemplateType.ClickArea;

	public int order { get; set; }

	public string centerImagePath { get; set; }

	public string punchImagePath { get; set; }

	public int imgWidth { get; set; }

	public int imgHeight { get; set; }

	public string guidePath { get; set; }

	public float offsetX { get; set; }

	public float offsetY { get; set; }

	public int startTime { get; set; }

	public int closeTime { get; set; }

	public float alpha { get; set; }

	public int showPos { get; set; }

	public int npcID { get; set; }

	public int bubbleID { get; set; }

	public string btnText { get; set; }

	public float yOffset { get; set; }

	public bool longPress { get; set; }

	public uint MaxStore => 5u;

	public GuideStepClickAreaTemplateData Sync(string clickAreaStr, int guideStepId = 0)
	{
		if (clickAreaStr == null || string.IsNullOrEmpty(clickAreaStr))
		{
			return null;
		}
		string[] array = clickAreaStr.Split(',');
		if (array.Length != 17)
		{
			LogGame.LogError($"子引导点击区域配置错误, 长度应该为{17}, 实际长度为{array.Length} guideStep.id = {guideStepId}");
			return null;
		}
		if (int.TryParse(array[0], out var result))
		{
			order = result;
		}
		centerImagePath = array[1].Replace(" ", "").Trim('"').ToString();
		punchImagePath = array[2].Replace(" ", "").Trim('"').ToString();
		if (int.TryParse(array[3], out var result2))
		{
			imgWidth = result2;
		}
		if (int.TryParse(array[4], out var result3))
		{
			imgHeight = result3;
		}
		guidePath = array[5].Replace(" ", "").Trim('"').ToString();
		if (float.TryParse(array[6], out var result4))
		{
			offsetX = result4;
		}
		if (float.TryParse(array[7], out var result5))
		{
			offsetY = result5;
		}
		if (int.TryParse(array[8], out var result6))
		{
			startTime = result6;
		}
		if (int.TryParse(array[9], out var result7))
		{
			closeTime = result7;
		}
		if (float.TryParse(array[10], out var result8))
		{
			alpha = result8;
		}
		if (int.TryParse(array[11], out var result9))
		{
			showPos = result9;
		}
		if (int.TryParse(array[12], out var result10))
		{
			npcID = result10;
		}
		if (int.TryParse(array[13], out var result11))
		{
			bubbleID = result11;
		}
		btnText = array[14].Replace(" ", "").Trim('"').ToString();
		if (float.TryParse(array[15], out var result12))
		{
			yOffset = result12;
		}
		if (int.TryParse(array[16], out var result13))
		{
			longPress = result13 > 0;
		}
		return this;
	}

	private void Clear()
	{
		order = 0;
		centerImagePath = null;
		punchImagePath = null;
		imgWidth = 0;
		imgHeight = 0;
		guidePath = null;
		offsetX = 0f;
		offsetY = 0f;
		startTime = 0;
		closeTime = 0;
		alpha = 0f;
		showPos = 0;
		npcID = 0;
		bubbleID = 0;
		btnText = null;
		yOffset = 0f;
		longPress = false;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool<GuideStepClickAreaTemplateData>.Put(this);
	}

	public static GuideStepClickAreaTemplateData NewFromPool()
	{
		return ClassPool<GuideStepClickAreaTemplateData>.Get();
	}
}
