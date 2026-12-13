using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenPvpSelectCardGroupItemUIController : UIControllerBase
{
	private int m_param;

	private string m_groupName;

	private int m_monsterRefinerId;

	private int m_cardCount;

	private SouShenPvpSelectCardGroupItemInfoUIController m_normalItemCtrl;

	public Action<int> EventOnCardGroupItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./StateCtrl", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_popStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./CardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalRoot;

	public int GroupId => m_param;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_normalItemCtrl = GameObjectUtility.AddControllerToGameObject<SouShenPvpSelectCardGroupItemInfoUIController>(m_normalRoot);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
		m_button.onClick.RemoveListener(OnClick);
		m_button.onClick.AddListener(OnClick);
		m_normalItemCtrl = GameObjectUtility.AddControllerToGameObject<SouShenPvpSelectCardGroupItemInfoUIController>(m_normalRoot);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(SouShenPVPCardGroupSelectType _1, int _1, int _1)
	{
		m_param = _1;
		bool flag = _1 == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ServerSelectPreCardGroup;
		UpdateItemData(_1, _1);
		UpdateItemInfo(m_param == _1);
		m_selectStateCtrl.SetToUIStateExtra((m_param == _1 && !flag) ? "Selected" : "Normal");
	}

	public void UpdateItemData(SouShenPVPCardGroupSelectType _1, int _1)
	{
		if (_1 == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = GameStaticVar.gamePlayer._0024aEe(_1);
			m_groupName = SouShenCardGroupEditUtil.GetGroupName(souShenCardGroupInfo);
			m_monsterRefinerId = souShenCardGroupInfo.MonsterRefinerId;
			m_cardCount = SouShenCardGroupEditUtil.GetGroupCardCount(souShenCardGroupInfo);
			return;
		}
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(_1);
		m_groupName = configDataSouShenMonsterRefinerNPCInfo.Name;
		m_monsterRefinerId = configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner;
		m_cardCount = 0;
		ConfigDataSouShenNPCCardGroupInfo configDataSouShenNPCCardGroupInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
		foreach (int item in configDataSouShenNPCCardGroupInfo.CharCardsInfo)
		{
			_ = item;
			m_cardCount++;
		}
		foreach (NPCOriginalCardInfo item2 in configDataSouShenNPCCardGroupInfo.OriginalCardsInfo)
		{
			m_cardCount += item2.CardNum;
		}
	}

	public void UpdateItemInfo(bool _1)
	{
		m_normalItemCtrl.UpdateItemInfo(m_monsterRefinerId, m_groupName, m_cardCount);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void OnClick()
	{
		if (EventOnCardGroupItemClick != null)
		{
			EventOnCardGroupItemClick(m_param);
		}
	}
}
