using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryPoolItemToggle : UIBaseNode
{
	protected class UIB_UIN_LotteryPoolItemToggle
	{
		public ExToggle toggle { get; protected set; }

		public ExImage icon1 { get; protected set; }

		public ExImage icon2 { get; protected set; }

		public ExImage imgTag1 { get; protected set; }

		public ExImage imgTag2 { get; protected set; }

		public ExText textTag1 { get; protected set; }

		public ExText textTag2 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
			__binding.TryGetVariableValue<ExImage>("icon1", out var value2);
			icon1 = value2;
			__binding.TryGetVariableValue<ExImage>("icon2", out var value3);
			icon2 = value3;
			__binding.TryGetVariableValue<ExImage>("imgTag1", out var value4);
			imgTag1 = value4;
			__binding.TryGetVariableValue<ExImage>("imgTag2", out var value5);
			imgTag2 = value5;
			__binding.TryGetVariableValue<ExText>("textTag1", out var value6);
			textTag1 = value6;
			__binding.TryGetVariableValue<ExText>("textTag2", out var value7);
			textTag2 = value7;
		}
	}

	private CfgLottery _cfgLottery;

	protected UIB_UIN_LotteryPoolItemToggle ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public ExToggle toggle => ui.toggle;

	public CfgLottery cfgLottery => _cfgLottery;

	public int index { get; private set; }

	public Action<CfgLottery, int> onSelectPool { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryPoolItemToggle();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_cfgLottery = null;
		index = 0;
		onSelectPool = null;
	}

	protected override void AddUGUIListener()
	{
		ui.toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgLottery cfgLottery, int index)
	{
		_cfgLottery = cfgLottery;
		this.index = index;
		ui.toggle.UniformlySetAllTexts(cfgLottery.Name);
		ui.toggle.gameObject.name = "LotteryPoolItemToggle_" + cfgLottery.Id;
		string lotteryImage_fullPath = cfgLottery.LotteryImage_fullPath;
		string lotteryToggleTagBg = APIUILottery.GetLotteryToggleTagBg(cfgLottery.InsureId);
		string toggleTagLabel = cfgLottery.ToggleTagLabel;
		SetImageSprite(ui.icon1, lotteryImage_fullPath);
		SetImageSprite(ui.icon2, lotteryImage_fullPath);
		SetImageSprite(ui.imgTag1, lotteryToggleTagBg);
		SetImageSprite(ui.imgTag2, lotteryToggleTagBg);
		ui.textTag1.text = toggleTagLabel;
		ui.textTag2.text = toggleTagLabel;
	}

	private void OnToggleValueChanged(bool isOn)
	{
		if (isOn)
		{
			onSelectPool?.Invoke(_cfgLottery, index);
		}
	}
}
