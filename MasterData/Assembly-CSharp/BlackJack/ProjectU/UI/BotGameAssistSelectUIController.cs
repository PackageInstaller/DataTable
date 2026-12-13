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
		m_helperItem.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		m_charList = null;
		m_userDic = null;
	}

	public void UpdateHelperSelectPanel(int _1, List<BotGameAssistCharInfo> _1, Dictionary<string, BotGameAssistUserInfo> _1, List<BotGameAidBattleInfo> _1, bool _1)
	{
		m_charList = _1;
		m_userDic = _1;
		if (_1)
		{
			m_itemPool.Deactive();
			foreach (BotGameAssistCharInfo charInfo in m_charList)
			{
				bool _2 = false;
				BotGameAssistSelectItemUIController botGameAssistSelectItemUIController = m_itemPool.Allocate(out _2);
				if (_2)
				{
					botGameAssistSelectItemUIController.Init();
					botGameAssistSelectItemUIController.EventOnHelperSelect += OnHelperSelect;
					botGameAssistSelectItemUIController.EventOnInspectBtnClick += OnActorDetailShow;
				}
				botGameAssistSelectItemUIController.UpdateHelperSelectItem(_1, charInfo, _1.get_Item(charInfo.UserId));
				bool selectState = _1.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024bFb() == charInfo._0024Zfb() && botGameAidBattleInfo.UserId == charInfo.UserId) != null;
				botGameAssistSelectItemUIController.SetSelectState(selectState);
			}
			m_scrollRect.ScrollToTop();
			ILBOperationalActivityBase activityInfo = BotGameAssistUIUtil.GetActivityInfo();
			m_activityTimeText.SetTextSafely((activityInfo == null || !activityInfo._0024vIe(GameStaticVar.playerContext.GetCurrServerTime())) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityEnded) : OperateActivityUIUtil.GetTimeEndStr(activityInfo));
			m_confirmBtnStateCtrl.SetToUIStateExtra("close", true);
		}
		else
		{
			foreach (BotGameAssistSelectItemUIController ctrl in m_itemPool.GetList())
			{
				if (ctrl.gameObject.activeSelf)
				{
					bool selectState2 = _1.Find((BotGameAidBattleInfo botGameAidBattleInfo) => botGameAidBattleInfo._0024bFb() == ctrl.CharId && botGameAidBattleInfo.UserId == ctrl.UserId) != null;
					ctrl.SetSelectState(selectState2);
				}
			}
		}
		m_confirmBtnStateCtrl.SetToUIStateExtra((_1 != null && _1.Count >= 2) ? "show" : "close", false, false);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close"));
	}

	private void OnActorDetailShow(BotGameAssistCharInfo _1)
	{
		if (EventOnActorDetailShow != null)
		{
			EventOnActorDetailShow(_1);
		}
	}

	private void OnHelperSelect(string _1, string _1, int _1)
	{
		if (EventOnHelperSelect != null)
		{
			EventOnHelperSelect(_1, _1, _1);
		}
	}
}
