using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageAutoBattleTip")]
public class PageAutoBattleTip : Page
{
	public class SetInfo
	{
		public SettingUIOption Data;

		public bool IsSelect;

		public ChallengeAutoBattleCellReward Item;
	}

	protected const string LIST_REWARD = "list_reward";

	protected const string BTN_CLOSE = "btn_close";

	protected LListBinderModuleWrap<ChallengeAutoBattleCellReward> m_listReward;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected UINavigationBinding m_navigationBinding;

	private List<SetInfo> list = new List<SetInfo>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_listReward = new LListBinderModuleWrap<ChallengeAutoBattleCellReward>("list_reward", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		gameObject.GetComponent<LBlurBackground>().enabled = CanShowBlur();
		m_listReward.SetOnAddAction(OnCellAdd);
		List<SettingUIOption> list = SettingItemOptionInt.GetOptions(TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)ModuleChallengeAutoBattle.SettingType));
		int num = ModuleChallengeAutoBattle.LoadSaveData();
		foreach (SettingUIOption item in list)
		{
			this.list.Add(new SetInfo
			{
				Data = item,
				IsSelect = (item.index == num)
			});
		}
		m_listReward.Count = this.list.Count;
		m_btnClose.Add = OnCloseSelf;
		int index = this.list.FindIndex((SetInfo item) => item.IsSelect);
		m_navigationBinding.SetOneShotSelectedIndex("Default", index);
	}

	private bool CanShowBlur()
	{
		int dungeonId = ModuleChallengeAutoBattle.DungeonId;
		foreach (KeyValuePair<int, TDDungeonCrisiscrusade> item in TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetInstance())
		{
			if (item.Value.dungeonId == dungeonId)
			{
				return false;
			}
		}
		return true;
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnCloseSelf()
	{
		UIManager.Close<PageAutoBattleTip>();
	}

	private void OnCellAdd(GameObject go, int index, bool isNew, ChallengeAutoBattleCellReward cell)
	{
		cell.SetData(list.get_Item(index), OnItemClick);
	}

	private void OnItemClick(SetInfo info)
	{
		if (info.IsSelect)
		{
			return;
		}
		foreach (SetInfo item in list)
		{
			item.IsSelect = info == item;
			item.Item?.UpdateSelect();
		}
		ModuleChallengeAutoBattle.SaveToLocal(info.Data.index);
	}
}
