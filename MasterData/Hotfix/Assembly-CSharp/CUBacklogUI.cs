using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class CUBacklogUI : MonoBehaviour
{
	[Header("高斯模糊背景")]
	public RawImage uiRawImage_blur;

	public void OnShow()
	{
		DoBlur();
		Singleton<SignalManager>.Get().Find<Signal_Volume_NaniUI_EnablePP>()?.Invoke(enable: false);
	}

	private void DoBlur()
	{
		Invoke("MidFunc", 0.1f);
	}

	private void MidFunc()
	{
		Camera camera = null;
		Transform transform = base.transform.parent?.parent?.transform;
		if ((object)transform != null)
		{
			camera = transform?.Find("CameraManager").GetChild(0).GetChild(0)
				.GetComponent<Camera>();
		}
		if (camera != null)
		{
			uiRawImage_blur.texture = GLMisc.GetNaniUIScreenShotTexture(2, camera);
		}
	}

	public void CB_Close()
	{
		GetComponentInParent<BacklogPanel>().Hide();
		Singleton<SignalManager>.Get().Find<Signal_Volume_NaniUI_EnablePP>()?.Invoke(enable: true);
	}
}
