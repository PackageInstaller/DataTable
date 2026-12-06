using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIComponent_StaminaItem : MonoBehaviour
{
	[Header("需要着色")]
	public UI2DSprite[] sprites_colorChange;

	public UILabel label_letter;

	[Header("道具")]
	public UI2DSprite sprite_icon;

	public UI2DSprite sprite_rarity;

	public UILabel label_itemName;

	public UILabel label_itemEffect;

	[Header("拥有")]
	public UILabel label_haveNum;

	public UILabel label_haveText;

	[Header("上限")]
	public Transform trans_limit;

	public UILabel label_limit;

	private Action _clickAction;

	private int _addStamina;

	private int _exchangeCount = -1;

	private bool _isNoItem;

	private bool _useItemLimit;

	public void CB_ClickItem()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master != null)
		{
			if (_isNoItem)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UIPop_ExchangeStaminaText12"));
			}
			else if (_useItemLimit)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UIPop_ExchangeStaminaText13"));
			}
			else if (master.Stamina >= master.StaminaLimit)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UIPop_ExchangeStaminaText2"));
			}
			else if (master.Stamina + _addStamina >= master.StaminaLimit)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UIPop_ExchangeStaminaText3"));
			}
			else
			{
				_clickAction?.Invoke();
			}
		}
	}

	public void RefreshData(GameData_Item data)
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master != null && data != null)
		{
			RefreshIcon(data);
			RefreshRarity(data.rare);
			RefreshName(data.name);
			RefreshItemEffect(DataMisc.GetItemStaminaValue(data.ID));
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(data.ID);
			RefreshOwnNum(itemNumber);
			_isNoItem = itemNumber == 0;
			SetColorChange(_isNoItem);
			RefreshLimit(isLimit: false, 0, 0);
			_clickAction = () =>
			{
				int val = Mathf.FloorToInt((float)(master.StaminaLimit - master.Stamina) / (float)_addStamina);
				int itemNumber2 = master.PackageSubSystem.GetItemNumber(data.ID);
				CommonUI.ShowGiftTips(new ProtoData_Item(data.ID, Math.Min(val, itemNumber2)));
			};
		}
	}

	public void RefreshData(GameData_ItemExchange exchangeData)
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master == null || exchangeData == null)
		{
			return;
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(exchangeData.useItemId);
		if (data == null)
		{
			return;
		}
		RefreshIcon(data);
		RefreshRarity(data.rare);
		RefreshItemEffect(exchangeData.itemNum);
		int haveNum = master.PackageSubSystem.GetItemNumber(exchangeData.useItemId);
		RefreshOwnNum(haveNum);
		EasyBuy.WaitExchangeCountMsg(exchangeData.ID, (int count) =>
		{
			_exchangeCount = count;
			int costNum = exchangeData.useItemNum + EasyBuy.GetExtraAddNum(_exchangeCount, exchangeData.frequency, exchangeData.useItemAdd);
			RefreshName(data.name + "x" + costNum);
			int limit = exchangeData.limit;
			_isNoItem = CheckItemExchangeEnough(costNum, haveNum, exchangeData.useItemId);
			SetColorChange(_isNoItem);
			if (limit != 0)
			{
				RefreshLimit(isLimit: true, _exchangeCount, limit);
				_useItemLimit = _exchangeCount >= limit;
			}
			else
			{
				RefreshLimit(isLimit: false, 0, 0);
			}
		});
		_clickAction = () =>
		{
			if (_exchangeCount != -1)
			{
				int costNum = exchangeData.useItemNum + EasyBuy.GetExtraAddNum(_exchangeCount, exchangeData.frequency, exchangeData.useItemAdd);
				if (haveNum >= costNum)
				{
					ExchangeItem(exchangeData, costNum, _exchangeCount);
				}
				else if (exchangeData.useItemId == 5)
				{
					EasyBuy.QuickExchange(5, costNum - haveNum, () =>
					{
						ExchangeItem(exchangeData, costNum, _exchangeCount);
					});
				}
			}
		};
	}

	private void ExchangeItem(GameData_ItemExchange exchangeData, int costNum, int exchangeCount)
	{
		string limitStr = ((exchangeData.limit != 0) ? GLMisc.StringText("UIPop_ExchangeStaminaText4", exchangeCount.ToString(), exchangeData.limit.ToString()) : "");
		EasyBuy.ShowExchangeItemConfirm(new List<VecInt2>
		{
			new VecInt2(exchangeData.useItemId, costNum)
		}, new VecInt2(exchangeData.ID, exchangeData.itemNum), () =>
		{
			EasyBuy.SendExchangeItemMsg(exchangeData.ID, 1, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ExchangeStamina_RefreshPanel>()?.Invoke();
			}, showRewardTips: true);
		}, limitStr);
	}

	private bool CheckItemExchangeEnough(int costNum, int haveNum, int cItemId)
	{
		if (cItemId == 5)
		{
			return false;
		}
		return costNum > haveNum;
	}

	private void RefreshIcon(GameData_Item in_itemData)
	{
		sprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(in_itemData.icon);
	}

	private void RefreshRarity(int rare)
	{
		sprite_rarity.color = CommonColor.C_RARITYS[rare - 1];
	}

	private void RefreshItemEffect(int stamina)
	{
		_addStamina = stamina;
		GLMisc.SetText(label_itemEffect, GLMisc.StringText("UIPop_ExchangeStaminaText5", stamina.ToString()));
	}

	private void RefreshName(string name)
	{
		GLMisc.SetText(label_itemName, name);
	}

	private void RefreshOwnNum(int ownNum)
	{
		GLMisc.SetText(label_haveNum, GLMisc.DealItemNum(ownNum));
	}

	private void RefreshLimit(bool isLimit, int useCount, int limitMax)
	{
		GLMisc.SetActive(trans_limit, isLimit);
		GLMisc.SetText(label_limit, GLMisc.StringText("UIPop_ExchangeStaminaText6", useCount.ToString(), limitMax.ToString()));
	}

	private void SetColorChange(bool isGrey)
	{
		for (int i = 0; i < sprites_colorChange.Length; i++)
		{
			if (!(sprites_colorChange[i] == null))
			{
				GLMisc.SetSpriteGray(sprites_colorChange[i], isGrey);
			}
		}
		if (isGrey)
		{
			label_itemName.effectColor = CommonColor.C_929292;
			label_letter.color = CommonColor.C_929292;
		}
		else
		{
			label_itemName.effectColor = CommonColor.C_FF8560;
			label_letter.color = CommonColor.C_FF8560;
		}
	}
}
