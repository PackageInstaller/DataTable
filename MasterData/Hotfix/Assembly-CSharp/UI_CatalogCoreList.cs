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

public class UI_CatalogCoreList : UIBase
{
	private class CoreFilterData : FilterData
	{
		public CoreFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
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

	private List<GameData_Equip> equipDataList;

	private List<GameData_Equip> showList;

	private CoreFilterData _filterData;

	private List<int> unlockList = new List<int>();

	public override void Init()
	{
		base.Init();
		_filterData = new CoreFilterData(null, new FiltType[2]
		{
			FiltType.Trait,
			FiltType.Star
		}, null, RefreshList);
		equipDataList = new List<GameData_Equip>();
		showList = new List<GameData_Equip>();
		loopScrollList.refreshFunc = ScrollRenderer;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Equip> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).open == 1)
			{
				equipDataList.Add(dataList.get_Item(i));
			}
		}
		MonoSingleton<UIMgr>.Get().RetainProhibit();
		Singleton<CatalogMgr>.Get().RequestEquipUnlockList((int[] unlocks) =>
		{
			unlockList.Clear();
			unlockList.AddRange(unlocks);
			RefreshList();
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		});
	}

	private void ScrollRenderer(int index, Transform trans)
	{
		GameData_Equip equipData = showList.get_Item(index);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(equipData.ID);
		GLMisc.SetUI2DSprite(trans, "Content/sprite_icon", MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon));
		GLMisc.SetUI2DSprite(trans, "Content/sprite_element", MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_TRAIT + equipData.charType));
		GLMisc.SetActive(trans, "Content/Lock", !unlockList.Contains(equipData.ID));
		GLMisc.SetText(trans, "Content/label_name", data.name);
		UIController component = GLMisc.GetChild(trans, "Content/stars").GetComponent<UIController>();
		if (component != null)
		{
			component.Switch(data.rare);
		}
		GLMisc.AddButtonListener(trans, () =>
		{
			CommonUI.ShowCatalogEquipView(equipData.ID);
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
		for (int num = equipDataList.Count - 1; num >= 0; num--)
		{
			GameData_Equip gameData_Equip = equipDataList.get_Item(num);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(gameData_Equip.ID);
			if ((!_filterData.Filters.TryGetValue(FiltType.Trait, out var value) || value.Count == 0 || value.Contains(gameData_Equip.charType)) && (!_filterData.Filters.TryGetValue(FiltType.Star, out value) || value.Count == 0 || value.Contains(data.rare)) && Singleton<DataHub>.Get().GetData<GameData_Item>(gameData_Equip.ID) != null)
			{
				showList.Add(gameData_Equip);
			}
		}
		showList.Sort((GameData_Equip a, GameData_Equip b) =>
		{
			int num2 = (unlockList.Contains(a.ID) ? 1 : 0);
			int num3 = (unlockList.Contains(b.ID) ? 1 : 0);
			if (num2 != num3)
			{
				return num3.CompareTo(num2);
			}
			int rare = Singleton<DataHub>.Get().GetData<GameData_Item>(a.ID).rare;
			int rare2 = Singleton<DataHub>.Get().GetData<GameData_Item>(b.ID).rare;
			return (rare != rare2) ? rare2.CompareTo(rare) : a.ID.CompareTo(b.ID);
		});
		loopScrollList.RefreshList(showList.Count);
		loopScrollList.GetComponent<UIScrollView>().disableDragIfFits = false;
	}

	public override void Term()
	{
		base.Term();
		UI_CatalogMenu.ViewTime_core = Time.realtimeSinceStartup - _showBeginTime;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogCoreListTitle", PrefabName);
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
