using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UINetLock : UIBaseWindow
{
	protected class UIB_UINetLock
	{
		public GameObject panel { get; protected set; }

		public RectTransform image { get; protected set; }

		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("panel", out var value);
			panel = value;
			__binding.TryGetVariableValue<RectTransform>("image", out var value2);
			image = value2;
			__binding.TryGetVariableValue<ExText>("text", out var value3);
			text = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UINetLock",
		layer = EUILayer.Loading,
		businessType = 2,
		permanent = true
	};

	private uint _delayShowTimer;

	private uint _outTimeTimer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UINetLock ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	private Transform tweenerTrans => ui.image.transform;

	protected override void BeforeInit()
	{
		ui = new UIB_UINetLock();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.panel.SetActive(value: false);
	}

	protected override void OnShow(UIBaseData data)
	{
		StopTimer();
		DelayShowAnimatedImage().Forget();
		CheckOutTime().Forget();
	}

	private void StopTimer()
	{
		if (_delayShowTimer != 0)
		{
			_delayShowTimer.StopTimer();
			_delayShowTimer = 0u;
		}
		if (_outTimeTimer != 0)
		{
			_outTimeTimer.StopTimer();
			_outTimeTimer = 0u;
		}
	}

	private async UniTaskVoid DelayShowAnimatedImage()
	{
		_delayShowTimer = ManagerCenter.Timer.StartOneTimer(1f);
		await _delayShowTimer.AwaitTimer();
		_delayShowTimer = 0u;
		ui.panel.SetActive(value: true);
		await ((Tweener)tweenerTrans.DOLocalRotate(new Vector3(0f, 0f, 360f), 2f, RotateMode.FastBeyond360)).SetEase(Ease.Linear).SetLoops(-1).ToUniTask();
	}

	private async UniTaskVoid CheckOutTime()
	{
		_outTimeTimer = ManagerCenter.Timer.StartOneTimer(35f);
		await _outTimeTimer.AwaitTimer();
		_outTimeTimer = 0u;
		Close();
	}

	protected override void OnHide()
	{
		ui.panel.SetActive(value: false);
		tweenerTrans.DOKill();
		StopTimer();
	}

	protected override void OnDispose()
	{
	}
}
