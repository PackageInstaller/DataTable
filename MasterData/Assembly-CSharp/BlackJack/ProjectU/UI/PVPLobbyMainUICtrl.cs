using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyMainUICtrl : UIControllerBase
{
	private const string ItemPoolName = "Room";

	public List<PVPLobbyRoomBaseInfo> m_roomInfoList;

	private Vector2 m_roomTagOffset;

	[AutoBind("./PanelList/Prefab/RoomItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roomItemObj;

	[AutoBind("./PanelList/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./PanelList/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./PanelList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roomEmptyState;

	[AutoBind("./PanelList/Top/Notice/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_openTimeText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./DownGroup/ZhanBaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reportBtn;

	[AutoBind("./DownGroup/DuiWuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_teamBtn;

	[AutoBind("./DownGroup/SiMiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_joinMainBtn;

	[AutoBind("./DownGroup/JianLiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_createRoomBtn;

	[AutoBind("./DownGroup/HuanyiPiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_refreshBtn;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	[AutoBind("./DownGroup/ShaiXuanButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_filteRoomBtn;

	[AutoBind("./DownGroup/ShaiXuan", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filteRoomObj;

	[AutoBind("./DownGroup/ShaiXuan/Toggle2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_filteQunXiongTog;

	[AutoBind("./DownGroup/ShaiXuan/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_filteZhuLuTog;

	[AutoBind("./DownGroup/ShaiXuan/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_filteBgBtn;

	[AutoBind("./TagMiaoShu", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_descRect;

	[AutoBind("./TagMiaoShu/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagDescText;

	[AutoBind("./TagMiaoShu/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tagDescBgBtn;

	public event Action EventOnQuitBtnClick;

	public event Action EventOnReportBtnClick;

	public event Action EventOnTeamBtnClick;

	public event Action EventOnJoinPrivateRoomBtnClick;

	public event Action EventOnCreateRoomBtnClick;

	public event Action<RoomFilteType, bool> EventOnFilteRoomBtnClick;

	public event Action EventOnRefreshRoomBtnClick;

	public event Action EventOnExplainBtnClick;

	public event Action<int> EventOnJoinRoomBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_roomItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_roomItemObj);
		GameObjectUtility.AddControllerToGameObject<PVPLobbyRoomItemUICtrl>(m_roomItemObj);
		m_easyObjectPool.GetPoolInfoByName("Room").prefab = m_roomItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_reportBtn.onClick.AddListener(OnReportBtnClick);
		m_teamBtn.onClick.AddListener(OnTeamBtnClick);
		m_joinMainBtn.onClick.AddListener(OnJoinMainBtnClick);
		m_createRoomBtn.onClick.AddListener(OnCreateRoomBtnClick);
		m_filteRoomBtn.onClick.AddListener(OnFilteRoomBtnClick);
		m_filteBgBtn.onClick.AddListener(OnFilteRoomBtnClick);
		m_refreshBtn.onClick.AddListener(OnRefreshRoomBtnClick);
		m_filteQunXiongTog.SetIsOn(p1: true);
		m_filteZhuLuTog.SetIsOn(p1: true);
		m_filteQunXiongTog.onValueChanged.AddListener(OnFilteRoomQunXiongBtnClick);
		m_filteZhuLuTog.onValueChanged.AddListener(OnFilteRoomZhuLuBtnClick);
		m_explainBtn.onClick.AddListener(OnExplainBtnClick);
		m_tagDescBgBtn.onClick.AddListener(OnTagDescBgBtnClick);
		m_descRect.SetActiveSafely(p2: false);
		m_filteRoomObj.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("Room" != p1))
		{
			PVPLobbyRoomItemUICtrl component = p2.GetComponent<PVPLobbyRoomItemUICtrl>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnJoinRoomBtnClick += OnJoinRoomBtnClick;
			component.EventOnTagDecsBtnClick += OnTagBtnClick;
		}
	}

	protected virtual void OnItemNeedFill(UIControllerBase p1)
	{
		PVPLobbyRoomItemUICtrl pVPLobbyRoomItemUICtrl = p1 as PVPLobbyRoomItemUICtrl;
		if (!(pVPLobbyRoomItemUICtrl == null))
		{
			int itemIndex = pVPLobbyRoomItemUICtrl.ItemIndex;
			if (itemIndex < m_roomInfoList.Count)
			{
				pVPLobbyRoomItemUICtrl.UpdateItem(m_roomInfoList.get_Item(itemIndex));
			}
			else
			{
				Debug.LogError("PVPLobbyMainUICtrl m_roomInfoList index error, ind is" + itemIndex);
			}
		}
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<PVPLobbyRoomBaseInfo> p1, HashSet<RoomFilteType> p2)
	{
		if (p1 == null || p2 == null)
		{
			Debug.LogError("PVPLobbyMainUICtrl roomInfoList is Null");
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024wZD(OperationalActivityType.OperationalActivityType_PVPLobby, ActivtyOpenLimitFlag.InOperation).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			Debug.LogError("PVPLobby Conf Error");
			return;
		}
		UpdateRoomFilteToggle(p2);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_openTimeText.SetTextSafely(string.Format(StringTableId.StringTableId_ActivityTime.GetString(), iLBOperationalActivityBase._0024Gke().ToString(text), iLBOperationalActivityBase._0024hke().ToString(text)));
		m_roomInfoList = p1;
		m_scrollView.totalCount = m_roomInfoList.Count;
		m_scrollView.RefillCells();
		if (m_roomInfoList.Count > 0)
		{
			m_roomEmptyState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_roomEmptyState.SetToUIStateExtra("Empty");
		}
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnReportBtnClick()
	{
		if (EventOnReportBtnClick != null)
		{
			EventOnReportBtnClick();
		}
	}

	private void OnTeamBtnClick()
	{
		if (EventOnTeamBtnClick != null)
		{
			EventOnTeamBtnClick();
		}
	}

	private void OnJoinMainBtnClick()
	{
		if (EventOnJoinPrivateRoomBtnClick != null)
		{
			EventOnJoinPrivateRoomBtnClick();
		}
	}

	private void OnCreateRoomBtnClick()
	{
		if (EventOnCreateRoomBtnClick != null)
		{
			EventOnCreateRoomBtnClick();
		}
	}

	private void OnRefreshRoomBtnClick()
	{
		if (EventOnRefreshRoomBtnClick != null)
		{
			EventOnRefreshRoomBtnClick();
		}
	}

	private void OnJoinRoomBtnClick(int p1)
	{
		if (EventOnJoinRoomBtnClick != null)
		{
			EventOnJoinRoomBtnClick(p1);
		}
	}

	private void OnExplainBtnClick()
	{
		if (EventOnExplainBtnClick != null)
		{
			EventOnExplainBtnClick();
		}
	}

	private void OnFilteRoomBtnClick()
	{
		m_filteRoomObj.SetActiveSafely(!m_filteRoomObj.activeSelf);
	}

	private void OnFilteRoomZhuLuBtnClick(bool p1)
	{
		if (EventOnFilteRoomBtnClick != null)
		{
			EventOnFilteRoomBtnClick(RoomFilteType.ZhuLu, p1);
		}
	}

	private void OnFilteRoomQunXiongBtnClick(bool p1)
	{
		if (EventOnFilteRoomBtnClick != null)
		{
			EventOnFilteRoomBtnClick(RoomFilteType.QunXiong, p1);
		}
	}

	private void OnTagBtnClick(Transform p1, string p2)
	{
		m_descRect.SetActiveSafely(p2: true);
		m_tagDescText.SetTextSafely(p2);
		RectTransform rectTransform = p1 as RectTransform;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_descRect.parent as RectTransform, RectTransformUtility.WorldToScreenPoint(null, rectTransform.position), null, out var localPoint);
		Vector2 vector = new Vector2(m_descRect.rect.width, (0f - m_descRect.rect.height) / 2f - 20f);
		Vector2 anchoredPosition = localPoint + vector;
		m_descRect.anchoredPosition = anchoredPosition;
	}

	private void OnTagDescBgBtnClick()
	{
		m_descRect.SetActiveSafely(p2: false);
	}

	private void UpdateRoomFilteToggle(HashSet<RoomFilteType> p1)
	{
		foreach (RoomFilteType item in p1)
		{
			switch (item)
			{
			case RoomFilteType.ZhuLu:
				if (p1.Count == 1)
				{
					m_filteZhuLuTog.interactable = false;
				}
				else
				{
					m_filteZhuLuTog.interactable = true;
				}
				break;
			case RoomFilteType.QunXiong:
				if (p1.Count == 1)
				{
					m_filteQunXiongTog.interactable = false;
				}
				else
				{
					m_filteQunXiongTog.interactable = true;
				}
				break;
			}
		}
	}
}
