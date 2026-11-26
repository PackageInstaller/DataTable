using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("在相机播放媒体包特效(内联)", 0)]
[Category("世界/通用/表现")]
[Description("直接在主相机 Transform 上异步创建媒体包特效与音频。\n回调为成员函数，OnStop 时自动释放特效句柄。\n若 OnStop 先于异步回调触发，回调内会立即释放。")]
public class PlayMediaPackageOnCameraEffect : WorldFlowNode
{
	private FlowOutput _out;

	private ValueInput<string> _mediaPackageName;

	private EffectPool.EffectHandleRef _effectHandleRef;

	private bool _stopped;

	private string _capturedMediaPackName;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		_out = AddFlowOutput("Out");
		_mediaPackageName = AddValueInput<string>("包名", "mediaPackageName");
	}

	private void OnInput(Flow f)
	{
		_stopped = false;
		_effectHandleRef = EffectPool.EffectHandleRef.s_null;
		string value = _mediaPackageName.value;
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(value);
		if (mediaPack == null)
		{
			_out.Call(f);
			return;
		}
		_capturedMediaPackName = value;
		string vfxPrefab = mediaPack.GetVfxPrefab(0);
		_effectHandleRef = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, OnEffectLoaded);
		_out.Call(f);
	}

	private void OnEffectLoaded(IEffect effect, EffectPool.EffectHandleRef effectRef)
	{
		_effectHandleRef = effectRef;
		if (_stopped)
		{
			EffectManager.FreeEffectHandleRefImmediately(_effectHandleRef);
			return;
		}
		Transform transform = effect.transform;
		transform.SetParent(CameraManager.mainCamera.transform);
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		transform.localScale = Vector3.one;
		effect.atomSourceWrap = MediaPackUtility.MediaPackPlayAudioByMediaPack(null, _capturedMediaPackName, transform);
		effect.Play();
	}

	protected override void OnStop()
	{
		_stopped = true;
		EffectManager.FreeEffectHandleRefImmediately(_effectHandleRef);
	}
}
