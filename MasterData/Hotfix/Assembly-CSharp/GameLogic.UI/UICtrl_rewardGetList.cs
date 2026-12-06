using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_rewardGetList : MonoBehaviour
{
	private static readonly float DELAY_TIME = 0.15f;

	private static readonly float START_TIME = 0.3f;

	public Transform uiTrans_inst;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_RewardListItem> _listComponent = new List<UIComponent_RewardListItem>();

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			Object.Destroy(_listComponent.get_Item(i).gameObject);
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem)
	{
		ClearComponent();
		UpdateUI(listCommonItem, listFirstItem, listExtraItem);
		PlayShowAnim();
		CheckPlayFragmentEffect(listCommonItem);
	}

	private void UpdateUI(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem)
	{
		int num = 0;
		if (listCommonItem != null)
		{
			for (int i = 0; i < listCommonItem.Count; i++)
			{
				if (listCommonItem.get_Item(i) != null)
				{
					CompItemData compData = new CompItemData(listCommonItem.get_Item(i));
					CreateComponent(compData, EnumRewarType.Common);
					num++;
				}
			}
		}
		if (listFirstItem != null)
		{
			for (int j = 0; j < listFirstItem.Count; j++)
			{
				if (listFirstItem.get_Item(j) != null)
				{
					CompItemData compData2 = new CompItemData(listFirstItem.get_Item(j));
					CreateComponent(compData2, EnumRewarType.First);
					num++;
				}
			}
		}
		if (listExtraItem == null)
		{
			return;
		}
		for (int k = 0; k < listExtraItem.Count; k++)
		{
			if (listExtraItem.get_Item(k) != null)
			{
				CompItemData compData3 = new CompItemData(listExtraItem.get_Item(k));
				CreateComponent(compData3, EnumRewarType.Extra);
				num++;
			}
		}
	}

	private void CreateComponent(CompItemData compData, EnumRewarType type)
	{
		if (!compData.Valid())
		{
			return;
		}
		Transform transform = GLMisc.Clone(uiTrans_inst, uiTrans_addTo, _listComponent.Count + "(" + compData.Item.ID + ")");
		if (!(transform == null))
		{
			UIComponent_RewardListItem component = transform.GetComponent<UIComponent_RewardListItem>();
			if (!(component == null))
			{
				component.RefreshData(compData, (int)type);
				_listComponent.Add(component);
				uiGrid.Reposition();
			}
		}
	}

	private void CheckPlayFragmentEffect(List<ProtoData_Item> listCommonItem)
	{
		if (listCommonItem == null)
		{
			return;
		}
		for (int i = 0; i < listCommonItem.Count; i++)
		{
			if (listCommonItem.get_Item(i) == null)
			{
				continue;
			}
			int cItemId = listCommonItem.get_Item(i).cItemId;
			if (listCommonItem.get_Item(i).Csv.itemType != 33)
			{
				continue;
			}
			int shardBuddyConvertNum = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetShardBuddyConvertNum(cItemId);
			if (shardBuddyConvertNum > 0)
			{
				if (shardBuddyConvertNum == listCommonItem.get_Item(i).itemNum)
				{
					PlayShardBuddyConvertEffect(cItemId);
				}
				else
				{
					PlayShardBuddyAppearEffect(cItemId, shardBuddyConvertNum, listCommonItem.get_Item(i).itemNum - shardBuddyConvertNum);
				}
			}
		}
	}

	private void PlayShardBuddyConvertEffect(int cItemId)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i) != null && _listComponent.get_Item(i).cItemId == cItemId)
			{
				_listComponent.get_Item(i).PlayFragmentConvertEffect(uiPanel);
				break;
			}
		}
	}

	private void PlayShardBuddyAppearEffect(int cItemId, int num, int remainCount)
	{
		List<ItemData> itemUseRewardShow = DataMisc.GetItemUseRewardShow(cItemId);
		if (itemUseRewardShow.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i) != null && _listComponent.get_Item(i).cItemId == cItemId)
			{
				_listComponent.get_Item(i).RefreshCount(remainCount);
				break;
			}
		}
		int itemId = itemUseRewardShow.get_Item(0).itemId;
		int in_num = itemUseRewardShow.get_Item(0).itemNum * num;
		CompItemData compData = new CompItemData(new ProtoData_Item(itemId, in_num));
		CreateComponent(compData, EnumRewarType.Common);
		_listComponent.get_Item(_listComponent.Count - 1).PlayFragmentAppearEffect(uiPanel);
	}

	private void PlayShowAnim()
	{
		if (_listComponent == null)
		{
			return;
		}
		for (int i = 0; i < _listComponent.Count; i++)
		{
			int index = i;
			GameTimer.Create(START_TIME + (float)index * DELAY_TIME, null, () =>
			{
				if (index < _listComponent.Count && _listComponent.get_Item(index) != null)
				{
					_listComponent.get_Item(index).PlayShowAnim();
					CUWwiseEvent component = _listComponent.get_Item(index).GetComponent<CUWwiseEvent>();
					if (component != null)
					{
						component.Play();
					}
				}
			});
		}
	}
}
