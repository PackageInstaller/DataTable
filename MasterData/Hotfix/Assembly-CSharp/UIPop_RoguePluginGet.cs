using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_RoguePluginGet : UIBase
{
	private static readonly string PLUGIN_ABANDON_PATH = "PluginAbandon";

	private static readonly string SUPPLY_ABANDON_PATH = "SupplyAbandon";

	private static readonly string SUPPLY_DESTORY_PATH = "SupplyDestory";

	private static readonly string PLUGIN_ACHIEVE_PATH = "PluginAchieve";

	private static readonly string SUPPLY_ACHIEVE_PATH = "SupplyAchieve";

	public UITexture texture_titleTop;

	public UITexture texture_titleBottom;

	public UILabel label_title;

	public UILabel label_titleLetter;

	public UI2DSprite sprite_titleBg;

	public UIComponent_RogueShopItem source_item;

	public Transform trans_effectAppear;

	public Transform trans_effectDisappear;

	private Action _closeAction;

	private int _type;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RoguePluginGet_RefreshPlugin>(CallBack_RefreshPlugin);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RoguePluginGet_RefreshPlugin>(CallBack_RefreshPlugin);
	}

	public void CallBack_RefreshPlugin(int type, int pluginId, Action action)
	{
		_closeAction = action;
		_type = type;
		switch (type)
		{
		case 1:
		case 2:
		{
			GameData_RoguePlugin data2 = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(pluginId);
			source_item.RefreshShopData(data2, null);
			break;
		}
		case 5:
		case 6:
		case 9:
		{
			GameData_RogueSupply data = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(pluginId);
			source_item.RefreshShopData(data, null);
			break;
		}
		}
		RefreshTopTitle(type);
		GLMisc.SetActive(source_item, in_enable: true);
		GLMisc.SetActive(trans_effectAppear, in_enable: false);
		GLMisc.SetActive(trans_effectDisappear, in_enable: false);
		PlayAnim("UIPop_RoguePluginGet_Appear", 1);
	}

	private void RefreshTopTitle(int type)
	{
		GLMisc.SetText(label_title, GLMisc.StringText("Rogue_BagChange_Name" + type));
		GLMisc.SetText(label_titleLetter, GLMisc.StringText("Rogue_BagChange_Letter" + type));
		switch (type)
		{
		case 2:
			GLMisc.SetUITexture(texture_titleBottom, GLMisc.LoadUITexture(PLUGIN_ABANDON_PATH, "Rogue/title"));
			GLMisc.SetUITexture(texture_titleTop, GLMisc.LoadUITexture(PLUGIN_ABANDON_PATH, "Rogue/title"));
			GLMisc.SetColor(sprite_titleBg, CommonColor.C_929292);
			break;
		case 6:
			GLMisc.SetUITexture(texture_titleBottom, GLMisc.LoadUITexture(SUPPLY_ABANDON_PATH, "Rogue/title"));
			GLMisc.SetUITexture(texture_titleTop, GLMisc.LoadUITexture(SUPPLY_ABANDON_PATH, "Rogue/title"));
			GLMisc.SetColor(sprite_titleBg, CommonColor.C_929292);
			break;
		case 9:
			GLMisc.SetUITexture(texture_titleBottom, GLMisc.LoadUITexture(SUPPLY_DESTORY_PATH, "Rogue/title"));
			GLMisc.SetUITexture(texture_titleTop, GLMisc.LoadUITexture(SUPPLY_DESTORY_PATH, "Rogue/title"));
			GLMisc.SetColor(sprite_titleBg, CommonColor.C_929292);
			break;
		case 1:
			GLMisc.SetUITexture(texture_titleBottom, GLMisc.LoadUITexture(PLUGIN_ACHIEVE_PATH, "Rogue/title"));
			GLMisc.SetUITexture(texture_titleTop, GLMisc.LoadUITexture(PLUGIN_ACHIEVE_PATH, "Rogue/title"));
			GLMisc.SetColor(sprite_titleBg, CommonColor.C_FF8560);
			break;
		case 5:
			GLMisc.SetUITexture(texture_titleBottom, GLMisc.LoadUITexture(SUPPLY_ACHIEVE_PATH, "Rogue/title"));
			GLMisc.SetUITexture(texture_titleTop, GLMisc.LoadUITexture(SUPPLY_ACHIEVE_PATH, "Rogue/title"));
			GLMisc.SetColor(sprite_titleBg, CommonColor.C_FF8560);
			break;
		}
	}

	public override void CB_BottomBack()
	{
		if (_type == 6 || _type == 9 || _type == 2)
		{
			GLMisc.SetActive(trans_effectDisappear, in_enable: true);
			GLMisc.SetActive(source_item, in_enable: false);
			DelayInvoke(0.7f, () =>
			{
				closeMe();
				_closeAction?.Invoke();
			});
		}
		else
		{
			closeMe();
			_closeAction?.Invoke();
		}
	}

	public void CallBack_ShowEffect()
	{
		if (_type == 5 || _type == 1)
		{
			GLMisc.SetActive(trans_effectAppear, in_enable: true);
		}
	}

	public void CallBack_ShowDisappear()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
