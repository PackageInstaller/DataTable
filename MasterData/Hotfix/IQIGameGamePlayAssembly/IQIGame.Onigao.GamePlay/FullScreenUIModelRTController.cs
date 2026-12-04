using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class FullScreenUIModelRTController : UIModelRTController
{
	private const float WHRatio4FOV = 2.17f;

	private const float DefaultFOV = 5f;

	private Vector2 _defaultRawImgScale;

	public FullScreenUIModelRTController(ObjectBinding binding)
		: base(binding)
	{
		_defaultRawImgScale = ui.rawImage.transform.localScale;
	}

	protected override void ApplyRenderTexture()
	{
		int width = Screen.width;
		int height = Screen.height;
		float num = (float)width / (float)height;
		float num2 = 2.17f / num;
		_rt = GameRender.Instance.GetTemporaryRT(width, height, "UIModelRTController");
		ui.rtCamera.targetTexture = _rt;
		ui.rtCamera.fieldOfView = 5f * num2;
		ui.rawImage.texture = _rt;
		ui.rawImage.transform.localScale = _defaultRawImgScale * num2;
		Vector2 sizeDelta = ui.rawImage.rectTransform.sizeDelta;
		sizeDelta.x = sizeDelta.y * num;
		ui.rawImage.rectTransform.sizeDelta = sizeDelta;
	}

	protected override void ReleaseRT()
	{
		GameRender.Instance.ReleaseTemporaryRT(_rt);
	}
}
