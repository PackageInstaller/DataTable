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
using UnityEngine;

public class UI_CatalogSuitList : UIBase
{
	private class SuitFilterData : FilterData
	{
		public SuitFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
			: base(arrType, arrFilter, actionSort, actionFilt)
		{
		}

		protected override void ResetData()
		{
			_order = SortOrder.Descend;
			foreach (List<int> value in _dictFilter.Values)
			{
				value?.Clear();
			}
		}
	}

	public NewCommonLoopScrollList loopScrollList;

	private List<GameData_EquipSuitGroup> suitGroupDataList;

	private List<GameData_EquipSuitGroup> showList;

	private FilterData _filterData;

	private List<int> unlockList = new List<int>();

	public override void Init()
	{
		base.Init();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuit> _);
		_filterData = new SuitFilterData(null, new FiltType[1] { FiltType.SuitGroupType }, null, RefreshList);
		suitGroupDataList = new List<GameData_EquipSuitGroup>();
		showList = new List<GameData_EquipSuitGroup>();
		loopScrollList.refreshFunc = ScrollRenderer;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitGroup> dataList2);
		for (int i = 0; i < dataList2.Count; i++)
		{
			suitGroupDataList.Add(dataList2.get_Item(i));
		}
		MonoSingleton<UIMgr>.Get().RetainProhibit();
		Singleton<CatalogMgr>.Get().RequestEquipUnlockList((int[] unlocks) =>
		{
			unlockList.Clear();
			foreach (int id in unlocks)
			{
				if (Singleton<DataHub>.Get().GetData<GameData_Item>(id).itemType == 103)
				{
					GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(id);
					if (data != null && !unlockList.Contains(data.groupId))
					{
						unlockList.Add(data.groupId);
					}
				}
			}
			RefreshList();
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		});
	}

	private void ScrollRenderer(int index, Transform trans)
	{
		GameData_EquipSuitGroup suitGroupData = showList.get_Item(index);
		GLMisc.SetUI2DSprite(trans, "Content/sprite_icon", MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(suitGroupData.icon));
		GLMisc.SetActive(trans, "Content/Lock", !unlockList.Contains(suitGroupData.ID));
		GLMisc.SetText(trans, "Content/label_name", suitGroupData.name);
		GLMisc.AddButtonListener(trans, () =>
		{
			CommonUI.ShowCatalogSuitView(suitGroupData.ID);
		});
	}

	public void CB_Filter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()(_filterData);
	}

	public void RefreshList()
	{
		showList.Clear();
		for (int num = suitGroupDataList.Count - 1; num >= 0; num--)
		{
			GameData_EquipSuitGroup gameData_EquipSuitGroup = suitGroupDataList.get_Item(num);
			if (!_filterData.Filters.TryGetValue(FiltType.SuitGroupType, out var value) || value.Count == 0 || value.Contains(gameData_EquipSuitGroup.type))
			{
				showList.Add(gameData_EquipSuitGroup);
			}
		}
		showList.Sort((GameData_EquipSuitGroup a, GameData_EquipSuitGroup b) =>
		{
			int num2 = ((!unlockList.Contains(a.ID)) ? 1 : 0);
			int num3 = ((!unlockList.Contains(b.ID)) ? 1 : 0);
			if (num2 != num3)
			{
				return num2.CompareTo(num3);
			}
			return (a.type != b.type) ? a.type.CompareTo(b.type) : a.ID.CompareTo(b.ID);
		});
		loopScrollList.RefreshList(showList.Count);
		loopScrollList.GetComponent<UIScrollView>().disableDragIfFits = false;
	}

	public override void Term()
	{
		base.Term();
		UI_CatalogMenu.ViewTime_suit = Time.realtimeSinceStartup - _showBeginTime;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogSuitListTitle", PrefabName);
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
