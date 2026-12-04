using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CollectEntranceWithProgressBar : UIBaseNode
{
	protected class UIB_UIN_CollectEntranceWithProgressBar
	{
		public GameObject collect { get; protected set; }

		public ExImage processing { get; protected set; }

		public GameObject completeView { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("collect", out var value);
			collect = value;
			__binding.TryGetVariableValue<ExImage>("processing", out var value2);
			processing = value2;
			__binding.TryGetVariableValue<GameObject>("completeView", out var value3);
			completeView = value3;
		}
	}

	private UIN_CollectEntrance _collectEntrace;

	protected UIB_UIN_CollectEntranceWithProgressBar ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CollectEntranceWithProgressBar();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_collectEntrace = InitChildNode<UIN_CollectEntrance>(ui.collect);
		_collectEntrace.onProgressChanged += OnProgressChanged;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgRegionInstance cfgRegion)
	{
		Show();
		_collectEntrace.Show(cfgRegion);
		if (cfgRegion == null)
		{
			ui.processing.fillAmount = 0f;
			ui.completeView.SetActive(value: false);
		}
	}

	private void OnProgressChanged(int ownedNum, int totalNum)
	{
		ui.processing.fillAmount = ((totalNum > 0) ? ((float)ownedNum / (float)totalNum) : 0f);
		ui.completeView.SetActive(totalNum > 0 && ownedNum >= totalNum);
	}
}
