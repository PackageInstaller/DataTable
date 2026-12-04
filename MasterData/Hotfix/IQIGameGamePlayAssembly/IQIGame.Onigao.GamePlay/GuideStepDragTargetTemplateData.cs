using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class GuideStepDragTargetTemplateData : IReusableClass
{
	private const int DragTargetExpectedPartsCount = 13;

	public GuideStepTemplateType templateType => GuideStepTemplateType.DragTarget;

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

	public int npcID { get; set; }

	public int bubbleID { get; set; }

	public float dragDistance { get; set; }

	public uint MaxStore => 5u;

	public GuideStepDragTargetTemplateData Sync(string clickAreaStr, int guideStepId = 0)
	{
		if (clickAreaStr == null || string.IsNullOrEmpty(clickAreaStr))
		{
			return null;
		}
		string[] array = clickAreaStr.Split(',');
		if (array.Length != 13)
		{
			LogGame.LogError($"子引导拖拽模板配置错误, 长度应该为{13}, 实际长度为{array.Length} guideStep.id = {guideStepId}");
			return null;
		}
		centerImagePath = array[0].Replace(" ", "").Trim('"').ToString();
		punchImagePath = array[1].Replace(" ", "").Trim('"').ToString();
		if (int.TryParse(array[2], out var result))
		{
			imgWidth = result;
		}
		if (int.TryParse(array[3], out var result2))
		{
			imgHeight = result2;
		}
		guidePath = array[4].Replace(" ", "").Trim('"').ToString();
		if (float.TryParse(array[5], out var result3))
		{
			offsetX = result3;
		}
		if (float.TryParse(array[6], out var result4))
		{
			offsetY = result4;
		}
		if (int.TryParse(array[7], out var result5))
		{
			startTime = result5;
		}
		if (int.TryParse(array[8], out var result6))
		{
			closeTime = result6;
		}
		if (float.TryParse(array[9], out var result7))
		{
			alpha = result7;
		}
		if (int.TryParse(array[10], out var result8))
		{
			npcID = result8;
		}
		if (int.TryParse(array[11], out var result9))
		{
			bubbleID = result9;
		}
		if (float.TryParse(array[12], out var result10))
		{
			dragDistance = result10;
		}
		return this;
	}

	private void Clear()
	{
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
		npcID = 0;
		bubbleID = 0;
		dragDistance = 0f;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool<GuideStepDragTargetTemplateData>.Put(this);
	}

	public static GuideStepDragTargetTemplateData NewFromPool()
	{
		return ClassPool<GuideStepDragTargetTemplateData>.Get();
	}
}
