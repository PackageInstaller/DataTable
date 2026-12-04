using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SingleUIModelRTController : UIModelRTController
{
	private ExRawImage _otherImg;

	public Transform modelParent => ui.modelParent;

	public SingleUIModelRTController(ObjectBinding binding)
		: base(binding)
	{
	}

	protected override void ApplyRenderTexture()
	{
		Rect rect = ui.rawImage.rectTransform.rect;
		_rt = GameRender.Instance.GetTemporaryRT((int)rect.width, (int)rect.height, "UIModelRTController");
		ui.rtCamera.targetTexture = _rt;
		ui.rawImage.texture = _rt;
		if ((bool)_otherImg)
		{
			_otherImg.texture = _rt;
		}
	}

	public void SetOtherRawImage(ExRawImage rawImage)
	{
		_otherImg = rawImage;
		if ((bool)rawImage)
		{
			_otherImg.texture = _rt;
			ui.rawImage.SetActive(isActive: false);
		}
	}

	public void ShowRawImage()
	{
		ui.rawImage.SetActive(isActive: true);
	}

	public void HideRawImage()
	{
		ui.rawImage.SetActive(isActive: false);
	}

	protected override void ReleaseRT()
	{
		GameRender.Instance.ReleaseTemporaryRT(_rt);
	}
}
