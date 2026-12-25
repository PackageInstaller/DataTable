using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomItemUICtrl : UIControllerBase
{
	private Dictionary<int, ConfigDataPVPLobbyRoomTagInfo> m_roomTagInfoDict;

	private List<int> m_roomTagIdList;

	public int m_roomId;

	public PVPLobbyRoomBaseInfo m_roomInfo;

	private GameObjectPool<PVPLobbyRoomTagItemUICtrl> m_roomTagPool = new GameObjectPool<PVPLobbyRoomTagItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./ModeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roomTypeState;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankPrefabDummy;

	[AutoBind("./RankName/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankNameText;

	[AutoBind("./RoomName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roomNameText;

	[AutoBind("./MapNameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapNameText;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_joinRoomBtn;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_joinRoomBtnState;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roomTagContent;

	[AutoBind("./TagGroup/TagItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roomTagPrefab;

	public int ItemIndex => m_scrollCtrl.m_itemIndex;

	public event Action<int> EventOnJoinRoomBtnClick;

	public event Action<Transform, string> EventOnTagDecsBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public virtual void Init()
	{
		m_scrollCtrl.Init(this, p2: false);
		m_roomTagInfoDict = ConfigDataLoader.Instance.GetAllConfigDataPVPLobbyRoomTagInfo();
		m_roomTagIdList = m_roomTagInfoDict.Keys.ToList();
		m_roomTagIdList.Sort();
		m_joinRoomBtn.onClick.AddListener(OnJoinRoomBtnClick);
		m_roomTagPrefab.SetActiveSafely(p2: false);
		m_roomTagPool.Setup(m_roomTagPrefab, m_roomTagContent);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateItem(PVPLobbyRoomBaseInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("PVPLobbyRoomItemUICtrl RoomInfo Is Null");
			return;
		}
		m_roomInfo = p1;
		m_roomId = m_roomInfo.RoomId;
		int num = m_roomInfo.PlayerInfos.get_Item(m_roomInfo.HostUserId).Grade;
		if (num == 0)
		{
			num = 1;
		}
		PeakArenaUtils.AttachGradeIcon(num, m_rankPrefabDummy.transform, p3: true);
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(num);
		ConfigDataPVPLobbyBattleSceneInfo configDataPVPLobbyBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleSceneInfo(m_roomInfo.InitInfo.BattleSceneId);
		if (configDataPeakArenaDanInfo == null || configDataPVPLobbyBattleSceneInfo == null)
		{
			Debug.LogError("PVPLobbyRoomItemUICtrl UpdateItem RoomInfo Error");
			return;
		}
		m_rankNameText.SetTextSafely(configDataPeakArenaDanInfo.Name);
		m_roomNameText.SetTextSafely(p1.InitInfo.RoomName);
		m_mapNameText.SetTextSafely(configDataPVPLobbyBattleSceneInfo.MapName);
		if (p1.InitInfo._0024oKb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
		{
			m_roomTypeState.SetToUIStateExtra("QunXiong");
		}
		else
		{
			m_roomTypeState.SetToUIStateExtra("ZhuLu");
		}
		if (m_roomInfo.InitInfo.RoomType == PVPLobbyRoomType.Private)
		{
			m_joinRoomBtnState.SetToUIStateExtra("Grey");
		}
		else
		{
			m_joinRoomBtnState.SetToUIStateExtra("Normal");
		}
		UpdateRoomTagInfo();
	}

	private void UpdateRoomTagInfo()
	{
		if (m_roomInfo == null || m_roomInfo.InitInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int roomTagId in m_roomTagIdList)
		{
			ConfigDataPVPLobbyRoomTagInfo configDataPVPLobbyRoomTagInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyRoomTagInfo(roomTagId);
			if (configDataPVPLobbyRoomTagInfo == null)
			{
				continue;
			}
			bool flag = false;
			if (configDataPVPLobbyRoomTagInfo.BattleModes != null && configDataPVPLobbyRoomTagInfo.BattleModes.Count > 0)
			{
				foreach (PVPLobbyBattleModeType battleMode in configDataPVPLobbyRoomTagInfo.BattleModes)
				{
					if (battleMode == m_roomInfo._0024UKb())
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				flag = true;
			}
			bool flag2 = true;
			if (configDataPVPLobbyRoomTagInfo.RoomTagCondition != null && configDataPVPLobbyRoomTagInfo.RoomTagCondition.Count > 0)
			{
				foreach (TagCondition item in configDataPVPLobbyRoomTagInfo.RoomTagCondition)
				{
					if (!flag2)
					{
						break;
					}
					switch (item.CondType)
					{
					case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_RoundNumMax:
						if (m_roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_RoundNumMax) != item.CondValue)
						{
							flag2 = false;
						}
						break;
					case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_RoundTime:
						if (m_roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_RoundTime) != item.CondValue)
						{
							flag2 = false;
						}
						break;
					case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_BackupTime:
						if (m_roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BackupTime) != item.CondValue)
						{
							flag2 = false;
						}
						break;
					case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_FormationCharNum:
						if (m_roomInfo.InitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum) != item.CondValue)
						{
							flag2 = false;
						}
						break;
					case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_BanPoolOpen:
						if (item.CondValue == 0 && m_roomInfo.InitInfo.IgnoreCharIds.Count > 0)
						{
							flag2 = false;
						}
						if (item.CondValue >= 1 && m_roomInfo.InitInfo.IgnoreCharIds.Count == 0)
						{
							flag2 = false;
						}
						break;
					}
				}
			}
			if (!(flag & flag2))
			{
				continue;
			}
			list.Add(roomTagId);
			if (configDataPVPLobbyRoomTagInfo.GroupId != 0)
			{
				if (dictionary.ContainsKey(configDataPVPLobbyRoomTagInfo.GroupId))
				{
					list.Remove(dictionary.get_Item(configDataPVPLobbyRoomTagInfo.GroupId));
				}
				dictionary.set_Item(configDataPVPLobbyRoomTagInfo.GroupId, roomTagId);
			}
		}
		m_roomTagPool.Deactive();
		foreach (int item2 in list)
		{
			bool p = false;
			PVPLobbyRoomTagItemUICtrl pVPLobbyRoomTagItemUICtrl = m_roomTagPool.Allocate(out p);
			pVPLobbyRoomTagItemUICtrl.EventOnTagDecsBtnClick -= OnTagBtnClick;
			pVPLobbyRoomTagItemUICtrl.EventOnTagDecsBtnClick += OnTagBtnClick;
			pVPLobbyRoomTagItemUICtrl.UpdateItem(item2);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_roomTagContent.GetComponent<RectTransform>());
	}

	private void OnJoinRoomBtnClick()
	{
		if (EventOnJoinRoomBtnClick != null)
		{
			EventOnJoinRoomBtnClick(m_roomId);
		}
	}

	private void OnTagBtnClick(Transform p1, string p2)
	{
		if (EventOnTagDecsBtnClick != null)
		{
			EventOnTagDecsBtnClick(p1, p2);
		}
	}
}
