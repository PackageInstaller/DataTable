using System;
using UnityEngine;

namespace WXB;

[Serializable]
public class DSprite : HFMKEFCNACE
{
	public Sprite sprite;

	public int width => (int)sprite.rect.height;

	public int height => (int)sprite.rect.width;

	public DSprite(Sprite IFECOKPIPNB)
	{
		sprite = IFECOKPIPNB;
	}

	public Sprite GMBACJEEACH()
	{
		return sprite;
	}

	public void DDKJHBAGJNB()
	{
	}

	public void EGFHCKOEIMD()
	{
	}
}
