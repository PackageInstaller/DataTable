using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistSelectUIController : UIControllerBase
{
	private List<BotGameAssistCharInfo> m_charList;

	private Dictionary<string, BotGameAssistUserInfo> m_userDic;

	private GameObjectPool<BotGameAssistSelectItemUIController> m_itemPool = new GameObjectPool<BotGameAssistSelectItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	[AutoBind("./Detail/ItemGroup/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemGroup/ScrollRect/ViewPort/AssistGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_helperRoot;

	[AutoBind("./Detail/ItemGroup/ScrollRect/ViewPort/AssistGroup/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_helperItem;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_batchChangeBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	[AutoBind("./Detail/ConfirmButon", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_confirmBtnStateCtrl;

	[AutoBind("./Detail/ConfirmButon", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirmBtn;

	[AutoBind("./Detail/TitleGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./Detail/TitleGroup/ButtonImageBG", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_changeToFriendBtn;

	public event Action<BotGameAssistCharInfo> EventOnActorDetailShow;

	public event Action<string, string, int> EventOnHelperSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<BotGameAssistSelectItemUIController>(m_helperItem);
		m_itemPool.Setup(m_helperItem, m_helperRoot.gameObject);
		m_helperItem.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_charList = null;
		m_userDic = null;
	}

	public void UpdateHelperSelectPanel(int p1, List<BotGameAssistCharInfo> p2, Dictionary<string, BotGameAssistUserInfo> p3, List<BotGameAidBattleInfo> p4, bool p5)
	{
		m_charList = p2;
		m_userDic = p3;
		if (p5)
		{
			m_itemPool.Deactive();
			foreach (BotGameAssistCharInfo charInfo in m_charList)
			{
				bool p6 = false;
				BotGameAssistSelectItemUIController botGameAssistSelectItemUIController = m_itemPool.Allocate(out p6);
				if (p6)
				{
					botGameAssistSelectItemUIController.Init();
					botGameAssistSelectItemUIController.EventOnHelperSelect += OnHelperSelect;
					botGameAssistSelectItemUIController.EventOnInspectBtnClick += OnActorDetailShow;
				}
				botGameAssistSelectItemUIController.UpdateHelperSelectItem(p1, charInfo, p3.get_Item(charInfo.UserId));
				bool selectState = p4.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024hgb() == charInfo._0024Fgb() && botGameAidBattleInfo.UserId == charInfo.UserId) != null;
				botGameAssistSelectItemUIController.SetSelectState(selectState);
			}
			m_scrollRect.ScrollToTop();
			ILBOperationalActivityBase activityInfo = BotGameAssistUIUtil.GetActivityInfo();
			m_activityTimeText.SetTextSafely((activityInfo == null || !activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime())) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded) : OperateActivityUIUtil.GetTimeEndStr(activityInfo));
			m_confirmBtnStateCtrl.SetToUIStateExtra("close", p2: true);
		}
		else
		{
			foreach (BotGameAssistSelectItemUIController ctrl in m_itemPool.GetList())
			{
				if (ctrl.gameObject.activeSelf)
				{
					bool selectState2 = p4.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024hgb() == ctrl.CharId && botGameAidBattleInfo.UserId == ctrl.UserId) != null;
					ctrl.SetSelectState(selectState2);
				}
			}
		}
		m_confirmBtnStateCtrl.SetToUIStateExtra((p4 != null && p4.Count >= 2) ? "show" : "close", p2: false, p3: false);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close"));
	}

	private void OnActorDetailShow(BotGameAssistCharInfo p1)
	{
		if (EventOnActorDetailShow != null)
		{
			EventOnActorDetailShow(p1);
		}
	}

	private void OnHelperSelect(string p1, string p2, int p3)
	{
		if (EventOnHelperSelect != null)
		{
			EventOnHelperSelect(p1, p2, p3);
		}
	}
}
