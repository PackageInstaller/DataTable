using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class DList_PackageSuit : DynamicListBase
{
	private List<CompSuitData> _suitShows = new List<CompSuitData>();

	private UIComponent_item _uiComponentSuit;

	private CompSuitData _compSuitShow = CompSuitData.Default;

	private UIComponent_item _lastUIComponentSuit;

	private List<CompSuitData> _selectDatas = new List<CompSuitData>();

	private List<CompSuitData> _listCommonShow = new List<CompSuitData>();

	private List<int> _listDecomposeStar = new List<int>();

	private bool _enableDiscard;

	[Header("物品数量")]
	public UILabel uiLabel_count;

	[Header("分解后获得")]
	public UILayoutTable uiLayout_reward;

	public GameObject[] arrObj_rewards = new GameObject[3];

	public UI2DSprite[] arrSprite_rewards = new UI2DSprite[3];

	public UILabel[] arrLabel_rewards = new UILabel[3];

	[Header("无物品时隐藏")]
	public GameObject[] uiObj_noneHidden;

	public GameObject uiObj_empty;

	[Header("分解无物品隐藏")]
	public GameObject uiObj_decomposeHidden;

	public void PreInitData(List<CompSuitData> suitDatas)
	{
		GLMisc.SetActive(uiObj_noneHidden, suitDatas.Count > 0);
		GLMisc.SetActive(uiObj_empty, suitDatas.Count == 0);
		CompSuitData compSuitShow = CompSuitData.Default;
		_suitShows.Clear();
		_listCommonShow.Clear();
		List<int> list = new List<int>();
		for (int i = 0; i < suitDatas.Count; i++)
		{
			CompSuitData item = suitDatas.get_Item(i);
			_suitShows.Add(item);
			_listCommonShow.Add(item);
			for (int num = _selectDatas.Count - 1; num >= 0; num--)
			{
				if (item.Proto.itemId == _selectDatas.get_Item(num).Proto.itemId)
				{
					list.Add(i);
					break;
				}
			}
			if (_compSuitShow.Valid() && item.Proto.itemId == _compSuitShow.Proto.itemId)
			{
				compSuitShow = _compSuitShow;
			}
		}
		_selectDatas.Clear();
		for (int j = 0; j < list.Count; j++)
		{
			_selectDatas.Add(_suitShows.get_Item(list.get_Item(j)));
			if (!compSuitShow.Valid())
			{
				compSuitShow = _selectDatas.get_Item(j);
			}
		}
		_compSuitShow = compSuitShow;
		_enableDiscard = PlayerPrefs.HasKey(UI_PackageSuitDecompose.SUIT_DECOMPOSE_DISCARD_SELECT) && PlayerPrefs.GetInt(UI_PackageSuitDecompose.SUIT_DECOMPOSE_DISCARD_SELECT) == 1;
		_listDecomposeStar.Clear();
	}

	public override void InitList()
	{
		if (_suitShows != null)
		{
			InitList(_suitShows.Count);
			SetSelectRewards();
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_RefreshData>()?.Invoke(_compSuitShow);
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int index = startComponent + i;
			int num = startData + i;
			GameObject gameObject = componentPool.get_Item(index);
			UIComponent_item uIComponent_item = gameObject.GetComponent<UIComponent_item>();
			if (uIComponent_item == null)
			{
				uIComponent_item = gameObject.AddComponent<UIComponent_item>();
			}
			uIComponent_item.Reset();
			int num2 = Mathf.CeilToInt(uiPanel.GetViewSize().y / rowSpace) * column;
			if (num < 0 || (_suitShows.Count <= num2 && num >= num2))
			{
				GLMisc.SetActive(uIComponent_item, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uIComponent_item, in_enable: true);
			}
			CompSuitData data = CompSuitData.Default;
			if (num >= 0 && num < _suitShows.Count)
			{
				data = _suitShows.get_Item(num);
			}
			if (data.Valid())
			{
				uIComponent_item.ShowBlank(isShow: false);
				uIComponent_item.RefreshData(data, (GameObject o) =>
				{
					UIComponent_item component = o.GetComponent<UIComponent_item>();
					ClickSuit(component, data);
				}, (GameObject o) =>
				{
					UIComponent_item component = o.GetComponent<UIComponent_item>();
					if (!(component == null))
					{
						if (IsSelect(data))
						{
							_selectDatas.Remove(data);
							SetSelectRewards();
						}
						component.RefreshSelect(isSelected: false);
					}
				});
				uIComponent_item.RefreshSelect(IsSelect(data));
				uIComponent_item.RefreshCurrent(IsCurrent(data));
			}
			else
			{
				uIComponent_item.ShowBlank(isShow: true);
				uIComponent_item.RefreshData(data);
				uIComponent_item.RefreshSelect(isSelected: false);
				uIComponent_item.RefreshCurrent(isCurrent: false);
			}
		}
	}

	private bool IsSelect(CompSuitData compData)
	{
		bool result = false;
		if (compData.Valid())
		{
			for (int i = 0; i < _selectDatas.Count; i++)
			{
				if (_selectDatas.get_Item(i).Valid() && _selectDatas.get_Item(i).Proto.itemId == compData.Proto.itemId)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool IsCurrent(CompSuitData compData)
	{
		bool result = false;
		if (compData.Valid() && _compSuitShow.Valid() && _compSuitShow.Proto.itemId == compData.Proto.itemId)
		{
			result = true;
		}
		return result;
	}

	private void ClickSuit(UIComponent_item obj, CompSuitData suitData)
	{
		_uiComponentSuit = obj;
		_compSuitShow = suitData;
		bool flag = suitData.Proto.locked == 1;
		Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_RefreshData>()?.Invoke(_compSuitShow);
		if (flag)
		{
			if (IsSelect(_compSuitShow))
			{
				_selectDatas.Remove(_compSuitShow);
			}
			obj.RefreshCurrent(isCurrent: true);
			obj.RefreshSelect(isSelected: false);
		}
		else
		{
			if (IsSelect(_compSuitShow))
			{
				_selectDatas.Remove(_compSuitShow);
				obj.RefreshSelect(isSelected: false);
			}
			else
			{
				_selectDatas.Add(suitData);
				obj.RefreshSelect(isSelected: true);
			}
			obj.RefreshCurrent(isCurrent: true);
		}
		if (_lastUIComponentSuit != null && _lastUIComponentSuit != obj)
		{
			_lastUIComponentSuit.RefreshCurrent(isCurrent: false);
		}
		_lastUIComponentSuit = obj;
		SetSelectRewards();
	}

	public void RefreshSuitLock(bool isLock)
	{
		if (_uiComponentSuit != null)
		{
			_uiComponentSuit.RefreshLock(isLock);
			if (isLock && IsSelect(_compSuitShow))
			{
				_selectDatas.Remove(_compSuitShow);
				_uiComponentSuit.RefreshSelect(isSelected: false);
			}
		}
		SetSelectRewards();
	}

	public void RefreshSuitDiscard(long itemId)
	{
		if (_uiComponentSuit != null)
		{
			_uiComponentSuit.RefreshDiscard(itemId);
		}
	}

	private void SetSelectRewards()
	{
		uiLabel_count.text = string.Format(Localization.Get("UI_PackageSuitDecompose"), _selectDatas.Count);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < _selectDatas.Count; i++)
		{
			string[] array = _selectDatas.get_Item(i).Item.decomposeGet.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(';');
				if (array2.Length > 1)
				{
					if (dictionary.ContainsKey(Convert.ToInt32(array2[0])))
					{
						dictionary.get_Item(Convert.ToInt32(array2[0])) += Convert.ToInt32(array2[1]);
					}
					else
					{
						dictionary.Add(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]));
					}
				}
			}
		}
		for (int k = 0; k < 3; k++)
		{
			GLMisc.SetActive(arrObj_rewards[k], in_enable: false);
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			GLMisc.SetActive(arrObj_rewards[num], in_enable: true);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item.Key);
			arrSprite_rewards[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			arrLabel_rewards[num].text = item.Value.ToString();
			num++;
		}
		GLMisc.SetActive(uiObj_decomposeHidden, num != 0);
		uiLayout_reward.Reposition();
	}

	public void CB_SellFunc()
	{
		bool flag = false;
		for (int i = 0; i < _selectDatas.Count; i++)
		{
			if (_selectDatas.get_Item(i).Rarity == 5)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			CommonUI.ShowCommonTips(Localization.Get("UITip_Error1"), string.Empty, () =>
			{
				DoSellFunc(_selectDatas, () =>
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_InitData>()?.Invoke();
				});
			});
		}
		else
		{
			DoSellFunc(_selectDatas, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_InitData>()?.Invoke();
			});
		}
	}

	public void DoSellFunc(List<CompSuitData> sellList, Action action = null)
	{
		List<VecLongInt> list = new List<VecLongInt>();
		if (sellList != null)
		{
			foreach (CompSuitData sell in sellList)
			{
				list.Add(new VecLongInt(sell.Proto.itemId, 1));
			}
		}
		if (list.Count != 0)
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__decompose(list, (ProtoData_Item[] protoDataItems) =>
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(protoDataItems);
				action?.Invoke();
			});
		}
	}

	public void RefreshQuickSelectSetting(List<int> stars, bool enabled)
	{
		_listDecomposeStar.Clear();
		if (stars != null)
		{
			for (int i = 0; i < stars.Count; i++)
			{
				_listDecomposeStar.Add(stars.get_Item(i));
			}
		}
		_enableDiscard = enabled;
		PlayerPrefs.SetInt(UI_PackageSuitDecompose.SUIT_DECOMPOSE_DISCARD_SELECT, _enableDiscard ? 1 : 0);
	}

	public void RefreshQuickSelect()
	{
		_suitShows.Clear();
		List<CompSuitData> list = new List<CompSuitData>();
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		for (int i = 0; i < itemOfType.Count; i++)
		{
			if (itemOfType.get_Item(i).locked == 1 || Singleton<EquipManager>.Get().GetEquipOwner(itemOfType.get_Item(i).itemId) != null)
			{
				continue;
			}
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(i).cItemId);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType.get_Item(i).cItemId);
			if (equipSuit == null || data == null || data.rare < 3)
			{
				continue;
			}
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemOfType.get_Item(i).itemId);
			if ((_listDecomposeStar != null && _listDecomposeStar.Contains(data.rare)) || (discardFlag && _enableDiscard))
			{
				GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(data.rare, itemOfType.get_Item(i).level);
				GameData_EquipSuitGroup equipSuitGroupData = DataMisc.GetEquipSuitGroupData(equipSuit.groupId);
				if (equipSuitLevelData != null && equipSuitGroupData != null)
				{
					list.Add(new CompSuitData(itemOfType.get_Item(i), data, equipSuit, equipSuitGroupData, equipSuitLevelData));
				}
			}
		}
		list.Sort((CompSuitData x, CompSuitData y) =>
		{
			bool discardFlag2 = Singleton<EquipManager>.Get().GetDiscardFlag(x.Proto.itemId);
			bool discardFlag3 = Singleton<EquipManager>.Get().GetDiscardFlag(y.Proto.itemId);
			if (discardFlag2 && !discardFlag3)
			{
				return -1;
			}
			return (!discardFlag2 & discardFlag3) ? 1 : 0;
		});
		for (int num = 0; num < list.Count; num++)
		{
			_suitShows.Add(list.get_Item(num));
		}
		for (int num2 = 0; num2 < _listCommonShow.Count; num2++)
		{
			bool flag = false;
			for (int num3 = 0; num3 < _suitShows.Count; num3++)
			{
				if (_listCommonShow.get_Item(num2).Proto.itemId == _suitShows.get_Item(num3).Proto.itemId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_suitShows.Add(_listCommonShow.get_Item(num2));
			}
		}
		_selectDatas.Clear();
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			_selectDatas.Add(list.get_Item(num4));
		}
		InitList(_suitShows.Count);
		SetSelectRewards();
	}
}
