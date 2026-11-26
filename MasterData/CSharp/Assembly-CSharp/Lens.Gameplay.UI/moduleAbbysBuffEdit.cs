using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class moduleAbbysBuffEdit : UIModule
{
	private const string LLIST_BUFF_BOX = "llist_buffBox";

	private const string BTN_CLOSE = "btn_close";

	private const string TEXT_TITLE = "txt_title";

	private const string ACTIVE_BLURBACKGROUND_SETTING = "activeBlurBackgroundSetting";

	private LListBinderModuleWrap<cellAbbysTeamBuff> m_listbuffBox;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_activeBlurBackgroundSetting;

	private AbbysStore m_abbysStore;

	private List<cellAbbysTeamBuff> m_buffList;

	private Action m_closeCallback;

	private TDAbbysBuffGroup m_buffGroup;

	private int m_curlevel;

	private int m_editTeamIndex;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_listbuffBox = new LListBinderModuleWrap<cellAbbysTeamBuff>("llist_buffBox", bind, this);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_activeBlurBackgroundSetting = new GameObjectBinderWrapBool("activeBlurBackgroundSetting", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listbuffBox.Dispose();
	}

	public override void Created()
	{
		m_listbuffBox.SetOnAddAction(OnAddBuffItem);
		m_buffList = new List<cellAbbysTeamBuff>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_timer = AddComponent<TimerComponent>();
	}

	public void InitData(moduleAbbysBuffEditParams data)
	{
		m_btnClose.Add = OnCloseModule;
		m_curlevel = data.m_abbysLevel;
		m_editTeamIndex = data.m_abbysTeam;
		m_closeCallback = data.m_closeAction;
		RefreshBuffShow();
		m_timer.AddTimerOnce("RefreshBuffEditNav", (float _) =>
		{
			navigationBinding?.ResetCurrentArea();
		}, 0.2f);
	}

	private void RefreshBuffShow()
	{
		m_txtTitle.Value = TDWordsTable.Get("module_abbys_buff_edit_team", m_editTeamIndex + 1);
		m_buffGroup = TDBaseTable<TDAbbysBuffGroupTable, TDAbbysBuffGroup, int>.GetData(m_abbysStore.GetRotateLevelCfg(m_abbysStore.GetModeLevelList(AbyssModeType.AbyssModeRotation).get_Item(m_curlevel - 1).id).buffGroupid.get_Item(0));
		m_buffList.Clear();
		m_listbuffBox.Count = m_buffGroup.buffList.Count;
	}

	private void OnAddBuffItem(GameObject go, int index, bool isStart, cellAbbysTeamBuff cellBuffGameObject)
	{
		cellBuffGameObject.RefreshUI(TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(m_buffGroup.buffList.get_Item(index)), m_curlevel, m_editTeamIndex);
		m_buffList.Add(cellBuffGameObject);
	}

	public void OnRefreshBuffSelectState(int buffId)
	{
		foreach (cellAbbysTeamBuff buff in m_buffList)
		{
			if (buff.GetBuffId() != buffId)
			{
				buff.RefreshSelectState(show: false);
			}
			else
			{
				buff.RefreshSelectState(show: true);
			}
		}
	}

	public void ClearDirty()
	{
		m_btnClose.Remove = OnCloseModule;
	}

	private void OnCloseModule()
	{
		ClearDirty();
		m_closeCallback?.Invoke();
	}

	public void ResetBlurBackgroundSettingState(bool state)
	{
		m_activeBlurBackgroundSetting.Value = state;
	}
}
