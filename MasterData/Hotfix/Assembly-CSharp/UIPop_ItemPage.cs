using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ItemPage : UIBase
{
	private static readonly int _MAX_LIMIT_COUNT = 30;

	private Ctrl_BackPack _ctrlBackPack;

	private CompItemData _nowCompItemData;

	private GameData_Item _gameDataItem;

	private int _useCount;

	private int _maxNum;

	public UILabel uiLabel_title;

	public UILabel uiLabel_itemDesc;

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public UILabel uiLabel_selectMax;

	public UILabel uiLabel_OwnNum;

	public UISlider UISlider;

	public UILabel uiLabel_useCount;

	private int UseCount
	{
		get
		{
			return _useCount;
		}
		set
		{
			_useCount = value;
			Refresh_View();
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Pop_ShowItemDetail>(CallBack_SetItemInformation);
		_ctrlBackPack = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BackPack>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Pop_ShowItemDetail>(CallBack_SetItemInformation);
	}

	public void CB_ClickTipUse()
	{
		if (_ctrlBackPack != null)
		{
			_ctrlBackPack.DoUse(_nowCompItemData, _useCount);
		}
	}

	public void CB_UseIncrease()
	{
		if (_useCount == _maxNum)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText63"),
				string.Empty
			});
		}
		else
		{
			UseCount++;
		}
	}

	public void CB_UseDecrease()
	{
		if (_useCount == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText64"),
				string.Empty
			});
		}
		else
		{
			UseCount--;
		}
	}

	public void CallBack_SetItemInformation(CompItemData compItemData)
	{
		if (compItemData.Valid())
		{
			_nowCompItemData = compItemData;
			_gameDataItem = compItemData.Item;
			_maxNum = ((compItemData.Proto.itemNum < _MAX_LIMIT_COUNT) ? compItemData.Proto.itemNum : _MAX_LIMIT_COUNT);
			RefreshItemIcon();
			RefreshItemDesc();
			RefreshItemNum();
		}
	}

	public void RefreshItemIcon()
	{
		GLMisc.SetUI2DSprite(uiSprite_icon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(_gameDataItem.icon));
		int rare = _gameDataItem.rare;
		GLMisc.SetUI2DSprite(uiSprite_rarity, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + ((rare == 0) ? 1 : rare)));
	}

	public void RefreshItemDesc()
	{
		GLMisc.SetText(uiLabel_itemDesc, _gameDataItem.intro);
	}

	public void RefreshItemNum()
	{
		GLMisc.SetText(uiLabel_OwnNum, _nowCompItemData.Proto.itemNum.ToString());
		GLMisc.SetText(uiLabel_selectMax, "/" + _maxNum);
	}

	public void OnChangeScrollValue()
	{
		int b = (int)Math.Round(UISlider.value * (float)_maxNum);
		_useCount = Mathf.Max(1, b);
		uiLabel_useCount.text = _useCount.ToString();
	}

	private void Refresh_View()
	{
		UISlider.value = (float)_useCount / (float)_maxNum;
		uiLabel_useCount.text = _useCount.ToString();
	}
}
