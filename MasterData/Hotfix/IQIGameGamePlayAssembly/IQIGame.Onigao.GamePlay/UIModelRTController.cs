using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class UIModelRTController
{
	protected class UIB_UIModelRTController
	{
		public ExRawImage rawImage { get; protected set; }

		public Camera rtCamera { get; protected set; }

		public CelLight celLight { get; protected set; }

		public Transform modelParent { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("rawImage", out var value);
			rawImage = value;
			__binding.TryGetVariableValue<Camera>("rtCamera", out var value2);
			rtCamera = value2;
			__binding.TryGetVariableValue<CelLight>("celLight", out var value3);
			celLight = value3;
			__binding.TryGetVariableValue<Transform>("modelParent", out var value4);
			modelParent = value4;
		}
	}

	protected UIB_UIModelRTController ui;

	protected RenderTexture _rt;

	public UIModelRTController(ObjectBinding binding)
	{
		ui = new UIB_UIModelRTController();
		ui.InitBinding(binding);
		ui.rtCamera.enabled = false;
	}

	protected abstract void ApplyRenderTexture();

	protected abstract void ReleaseRT();

	public void Enable()
	{
		GameRender.Instance.AddMainLight(ui.celLight);
		ApplyRenderTexture();
	}

	public void LateUpdateRender()
	{
		ui.rtCamera.Render();
	}

	public virtual void Disable()
	{
		GameRender.Instance.RemoveMainLight(ui.celLight);
		ui.rawImage.texture = null;
		ui.rtCamera.targetTexture = null;
		ReleaseRT();
	}
}
