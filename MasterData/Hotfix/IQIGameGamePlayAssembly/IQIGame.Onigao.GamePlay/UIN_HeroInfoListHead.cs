using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoListHead : UIBaseNode
{
	protected class UIB_UIN_HeroInfoListHead
	{
		public GameObject chooseFrame { get; protected set; }

		public ExImage image { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("chooseFrame", out var value);
			chooseFrame = value;
			__binding.TryGetVariableValue<ExImage>("image", out var value2);
			image = value2;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value3);
			dynamicRedDot = value3;
		}
	}

	private HeroData _heroData;

	protected UIB_UIN_HeroInfoListHead ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoListHead();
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

	public void RefreshIcon(HeroData heroData)
	{
		_heroData = heroData;
		int num = heroData.skinCid;
		if (num <= 0)
		{
			num = TableCenter.hero.Get(heroData.cid).DefaultSkin;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(num);
		SetImageSprite(ui.image, cfgSkin.LittleStoryHeadIcon_fullPath);
		Show();
	}

	public void CheckRedPoint()
	{
		ui.dynamicRedDot.Refresh(RedDotId.HeroItem, _heroData.cid);
	}
}
