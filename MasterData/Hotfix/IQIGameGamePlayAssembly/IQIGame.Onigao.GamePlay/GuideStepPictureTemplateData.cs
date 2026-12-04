using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class GuideStepPictureTemplateData : IReusableClass
{
	private const int ShowPictureExpectedPartsCount = 9;

	public GuideStepTemplateType templateType => GuideStepTemplateType.ShowPicture;

	public int order { get; set; }

	public string picturePath { get; set; }

	public string guidePath { get; set; }

	public float width { get; set; }

	public float height { get; set; }

	public float offsetX { get; set; }

	public float offsetY { get; set; }

	public int startTime { get; set; }

	public int closeTime { get; set; }

	public uint MaxStore => 5u;

	public GuideStepPictureTemplateData Sync(string pictureStr, int guideStepId = 0)
	{
		if (pictureStr == null || string.IsNullOrEmpty(pictureStr))
		{
			return null;
		}
		string[] array = pictureStr.Split(',');
		if (array.Length != 9)
		{
			LogGame.LogError($"子引导播放特效配置错误, 长度应该为{9}, 实际长度为{array.Length} guideStep.id = {guideStepId}");
			return null;
		}
		if (int.TryParse(array[0], out var result))
		{
			order = result;
		}
		picturePath = array[1].Replace(" ", "").Trim('"').ToString();
		guidePath = array[2].Replace(" ", "").Trim('"').ToString();
		if (float.TryParse(array[3], out var result2))
		{
			width = result2;
		}
		if (float.TryParse(array[4], out var result3))
		{
			height = result3;
		}
		if (float.TryParse(array[5], out var result4))
		{
			offsetX = result4;
		}
		if (float.TryParse(array[6], out var result5))
		{
			offsetY = result5;
		}
		if (int.TryParse(array[7], out var result6))
		{
			startTime = result6;
		}
		if (int.TryParse(array[8], out var result7))
		{
			closeTime = result7;
		}
		return this;
	}

	public void Clear()
	{
		order = 0;
		picturePath = null;
		guidePath = null;
		offsetX = 0f;
		offsetY = 0f;
		width = 0f;
		height = 0f;
		startTime = 0;
		closeTime = 0;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool<GuideStepPictureTemplateData>.Put(this);
	}

	public static GuideStepPictureTemplateData NewFromPool()
	{
		return ClassPool<GuideStepPictureTemplateData>.Get();
	}
}
