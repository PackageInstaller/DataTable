using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GuideStepNpcTalkTemplateData : IReusableClass
{
	public const int NpcTalkExpectedPartsCount = 11;

	public GuideStepTemplateType templateType => GuideStepTemplateType.NpcTalk;

	public int order { get; set; }

	public int npcID { get; set; }

	public float scaleX { get; set; }

	public float scaleY { get; set; }

	public float offsetX { get; set; }

	public float offsetY { get; set; }

	public int cvid { get; set; }

	public Color bgColor { get; set; }

	public bool showBg { get; set; }

	public bool showLive2D { get; set; }

	public int showPos { get; set; }

	public uint MaxStore => 5u;

	public GuideStepNpcTalkTemplateData Sync(string npcTalk, int guideStepId = 0)
	{
		if (npcTalk == null || string.IsNullOrEmpty(npcTalk))
		{
			return null;
		}
		string[] array = npcTalk.Split(',');
		if (array.Length != 11)
		{
			LogGame.LogError($"子引NPC对话配置错误, 长度应该为{11}, 实际长度为{array.Length}");
			return null;
		}
		if (int.TryParse(array[0], out var result))
		{
			order = result;
		}
		if (int.TryParse(array[1], out var result2))
		{
			npcID = result2;
		}
		if (float.TryParse(array[2], out var result3))
		{
			scaleX = result3;
		}
		if (float.TryParse(array[3], out var result4))
		{
			scaleY = result4;
		}
		if (float.TryParse(array[4], out var result5))
		{
			offsetX = result5;
		}
		if (float.TryParse(array[5], out var result6))
		{
			offsetY = result6;
		}
		if (int.TryParse(array[6], out var result7))
		{
			cvid = result7;
		}
		bgColor = ParseHtmlColor(array[7]);
		if (int.TryParse(array[8], out var result8))
		{
			showBg = result8 == 1;
		}
		if (int.TryParse(array[9], out var result9))
		{
			showLive2D = result9 == 1;
		}
		if (int.TryParse(array[10], out var result10))
		{
			showPos = result10;
		}
		return this;
	}

	private Color ParseHtmlColor(string htmlColor)
	{
		htmlColor = htmlColor.TrimStart('#');
		if (htmlColor.Length != 6 && htmlColor.Length != 8)
		{
			Debug.LogError("颜色字符串格式不正确: " + htmlColor);
			return Color.clear;
		}
		int num = Convert.ToInt32(htmlColor, 16);
		float r = (float)((num >> 24) & 0xFF) / 255f;
		float g = (float)((num >> 16) & 0xFF) / 255f;
		float b = (float)((num >> 8) & 0xFF) / 255f;
		float a = ((htmlColor.Length == 8) ? ((float)(num & 0xFF) / 255f) : 1f);
		return new Color(r, g, b, a);
	}

	public void Clear()
	{
		order = 0;
		npcID = 0;
		scaleX = 0f;
		scaleY = 0f;
		offsetX = 0f;
		offsetY = 0f;
		cvid = 0;
		bgColor = default;
		showBg = false;
		showLive2D = false;
		showPos = 0;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool<GuideStepNpcTalkTemplateData>.Put(this);
	}

	public static GuideStepNpcTalkTemplateData NewFromPool()
	{
		return ClassPool<GuideStepNpcTalkTemplateData>.Get();
	}
}
