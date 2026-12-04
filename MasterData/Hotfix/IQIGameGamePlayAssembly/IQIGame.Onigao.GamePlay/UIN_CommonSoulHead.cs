using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonSoulHead : UIBaseNode
{
	protected class UIB_UIN_CommonSoulHead
	{
		public GameObject chooseFrame { get; protected set; }

		public ExImage image { get; protected set; }

		public GameObject favorability { get; protected set; }

		public ExText favorTxt { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("chooseFrame", out var value);
			chooseFrame = value;
			__binding.TryGetVariableValue<ExImage>("image", out var value2);
			image = value2;
			__binding.TryGetVariableValue<GameObject>("favorability", out var value3);
			favorability = value3;
			__binding.TryGetVariableValue<ExText>("favorTxt", out var value4);
			favorTxt = value4;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value5);
			dynamicRedDot = value5;
		}
	}

	private SoulData _soul;

	protected UIB_UIN_CommonSoulHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonSoulHead();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		SetDefaultShow();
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

	private void SetDefaultShow()
	{
		ui.favorability.SetActive(value: false);
	}

	public void RefreshIcon(SoulData soul)
	{
		_soul = soul;
		int num = soul.skinCid;
		if (num <= 0)
		{
			num = TableCenter.soul.Get(soul.cid).DefaultSkin;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(num);
		SetImageSprite(ui.image, cfgSkin.LittleStoryHeadIcon_fullPath);
		Show();
	}

	public void ShowFavor(int lv)
	{
		ui.favorability.SetActive(value: true);
		ui.favorTxt.text = lv.ToString();
	}

	public void CheckRedPoint()
	{
		ui.dynamicRedDot.Refresh(RedDotId.GirlSoul, _soul.cid);
	}
}
