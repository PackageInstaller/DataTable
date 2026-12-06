using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct UIReplaceSkinGroup
{
	public string tag;

	public Graphic[] replaceColors;

	public Image[] replaceImageDir;

	public void OPACLMJBNOH(Color DEMILDDLMBN)
	{
		if (replaceColors == null)
		{
			return;
		}
		for (int i = 0; i < replaceColors.Length; i++)
		{
			Graphic graphic = replaceColors[i];
			if (!(graphic == null))
			{
				DEMILDDLMBN.a = graphic.color.a;
				graphic.color = DEMILDDLMBN;
			}
		}
	}

	public void HIANLHCBBAF(string ACCPPFCJFKG)
	{
		if (replaceImageDir == null)
		{
			return;
		}
		for (int i = 0; i < replaceImageDir.Length; i++)
		{
			Image image = replaceImageDir[i];
			if (image == null)
			{
				continue;
			}
			Sprite sprite = image.sprite;
			if (sprite == null)
			{
				Debug.LogError("Image必须有个原始的图片用作替换文件夹：" + image.gameObject.DKGODJFHGNL());
				continue;
			}
			Sprite sprite2 = null;
			if (Application.isPlaying)
			{
				sprite2 = APCFNMEIDEM.CIADIFGOGOE(ACCPPFCJFKG + sprite.name);
			}
			if (sprite2 == null)
			{
				Debug.LogError(ACCPPFCJFKG + "目录下没有" + sprite.name + "的图片");
			}
			else
			{
				image.sprite = sprite2;
			}
		}
	}
}
