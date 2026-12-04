using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class UIBackgroundAdapter : UITransformAdapter
{
	[Header("用作模糊（单张背景图可忽略）")]
	public bool specifiedAsBlur;

	private string blurRTName;

	private bool isInitRawImg;

	private RawImage m_rawImage;

	private RawImage rawImage
	{
		get
		{
			if (!isInitRawImg)
			{
				m_rawImage = GetComponent<RawImage>();
				isInitRawImg = true;
			}
			return m_rawImage;
		}
	}

	public void SetBlurRT(RenderTexture rt, string rtName)
	{
		if (rawImage != null)
		{
			rawImage.texture = rt;
			blurRTName = rtName;
		}
	}

	public void ReleaseRt()
	{
		if (blurRTName != null)
		{
			RenderBlurUtil.ReleaseBlurRT(blurRTName);
			blurRTName = null;
			rawImage.texture = null;
		}
	}

	public void SetBGRawImageTexture(Texture2D texture)
	{
		if (rawImage != null)
		{
			ReleaseRt();
			rawImage.texture = texture;
		}
	}

	protected override void OnDestroy()
	{
		ReleaseRt();
		base.OnDestroy();
	}
}
