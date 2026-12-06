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

public class UI_CatalogCharList : UIBase
{
	private class CharacterFilterData : FilterData
	{
		public CharacterFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
			: base(arrType, arrFilter, actionSort, actionFilt)
		{
			SetStarCount(2);
		}

		protected override void ResetData()
		{
			foreach (List<int> value in _dictFilter.Values)
			{
				value?.Clear();
			}
		}
	}

	public NewCommonLoopScrollList loopScrollList;

	public UILabel label_collect;

	private List<GameData_CharacterPlayer> charPlayerDataList;

	private List<GameData_CharacterPlayer> showList;

	public string TexturePath = "Archive/Title";

	private CharacterFilterData _filterData;

	public override void Init()
	{
		base.Init();
		_filterData = new CharacterFilterData(null, new FiltType[3]
		{
			FiltType.Trait,
			FiltType.Star,
			FiltType.Element
		}, null, RefreshList);
		charPlayerDataList = new List<GameData_CharacterPlayer>();
		showList = new List<GameData_CharacterPlayer>();
		loopScrollList.refreshFunc = ScrollRenderer;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterPlayer> dataList);
		int num = 0;
		foreach (GameData_CharacterPlayer item in dataList)
		{
			if (GlobalConfig.OpendBuddyId.Contains(item.ID))
			{
				charPlayerDataList.Add(item);
				if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(item.ID) != null)
				{
					num++;
				}
			}
		}
		GLMisc.SetText(label_collect, Localization.Format("UI_CatalogCharList_2", num, charPlayerDataList.Count));
		RefreshList();
	}

	private void ScrollRenderer(int index, Transform trans)
	{
		GameData_CharacterPlayer charPlayerData = showList.get_Item(index);
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(charPlayerData.ID);
		GLMisc.SetUITexture(GLMisc.GetUITexture(trans, "Content/Texture"), GLMisc.LoadUITexture(data.icon, TexturePath));
		GLMisc.SetText(trans, "Content/label_name", data.name);
		GLMisc.SetUI2DSprite(trans, "Content/sprite_prop", MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_TRAIT + data.attackType));
		GLMisc.SetText(trans, "Content/label_prop", Localization.Get("UI_TraitDesc" + data.attackType));
		int num = GLMisc.ParseStringToInt(data.element_type);
		GLMisc.SetText(trans, "Content/label_element", data.nameSub);
		GLMisc.SetUI2DSprite(trans, "Content/sprite_element", MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + num));
		GLMisc.SetActive(trans, "Content/Lock", Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(charPlayerData.ID) == null);
		GLMisc.AddButtonListener(trans, () =>
		{
			CommonUI.ShowCatalogCharacterView(charPlayerData.ID);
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
		for (int num = charPlayerDataList.Count - 1; num >= 0; num--)
		{
			GameData_CharacterPlayer gameData_CharacterPlayer = charPlayerDataList.get_Item(num);
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(gameData_CharacterPlayer.ID);
			if ((!_filterData.Filters.TryGetValue(FiltType.Trait, out var value) || value.Count == 0 || value.Contains(data.attackType)) && (!_filterData.Filters.TryGetValue(FiltType.Star, out value) || value.Count == 0 || value.Contains(gameData_CharacterPlayer.buddyStar)) && (!_filterData.Filters.TryGetValue(FiltType.Element, out value) || value.Count == 0 || value.Contains(int.Parse(data.element_type))))
			{
				showList.Add(gameData_CharacterPlayer);
			}
		}
		BuddySystem buddySubSystem = Singleton<PlayerManager>.Get().Master.BuddySubSystem;
		showList.Sort((GameData_CharacterPlayer a, GameData_CharacterPlayer b) =>
		{
			int num2 = ((buddySubSystem.GetBuddy(a.ID) == null) ? 1 : 0);
			int num3 = ((buddySubSystem.GetBuddy(b.ID) == null) ? 1 : 0);
			if (num2 != num3)
			{
				return num2.CompareTo(num3);
			}
			return (a.buddyStar != b.buddyStar) ? b.buddyStar.CompareTo(a.buddyStar) : a.ID.CompareTo(b.ID);
		});
		loopScrollList.RefreshList(showList.Count);
		loopScrollList.GetComponent<UIScrollView>().disableDragIfFits = false;
	}

	public override void Term()
	{
		base.Term();
		UI_CatalogMenu.ViewTime_char = Time.realtimeSinceStartup - _showBeginTime;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogCharListTitle", PrefabName);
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
