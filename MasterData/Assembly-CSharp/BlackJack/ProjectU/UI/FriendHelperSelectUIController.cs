using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendHelperSelectUIController : UIControllerBase
{
	private readonly List<FriendAidCharSimpleInfo> m_aidCharList = new List<FriendAidCharSimpleInfo>();

	private readonly List<FriendHelperSelectItemUIController> m_aidItemList = new List<FriendHelperSelectItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	[AutoBind("./Detail/ItemGroup/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemGroup/ScrollRect/ViewPort/AssistGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_friendHelperRoot;

	[AutoBind("./Detail/ItemGroup/ScrollRect/ViewPort/AssistGroup/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_friendHelperItem;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_batchChangeBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	[AutoBind("./Detail/TitleGroup/ButtonImageBG", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_changeToFriendBtn;

	public event Action<FriendAidCharSimpleInfo> EventOnActorDetailShow;

	public event Action<string, string, bool, int> EventOnFriendHelperSelect;

	public override void Clear()
	{
		base.Clear();
		m_aidCharList.Clear();
		m_aidItemList.ForEach((FriendHelperSelectItemUIController friendHelperSelectItemUIController) =>
		{
			friendHelperSelectItemUIController.Clear();
		});
		m_aidItemList.Clear();
	}

	public void UpdateFriendHelperSelectPanel(List<FriendAidCharSimpleInfo> _1)
	{
		m_aidCharList.Clear();
		m_aidCharList.AddRange(_1);
		for (int i = 0; i < m_aidCharList.Count; i++)
		{
			if (m_aidItemList.Count <= i)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_friendHelperItem, m_friendHelperRoot);
				gameObject.SetActiveSafely(_1: true);
				FriendHelperSelectItemUIController friendHelperSelectItemUIController = GameObjectUtility.AddControllerToGameObject<FriendHelperSelectItemUIController>(gameObject);
				friendHelperSelectItemUIController.EventOnInspectBtnClick += OnActorDetailShow;
				friendHelperSelectItemUIController.EventOnFriendHelperSelect += OnFriendHelperSelect;
				m_aidItemList.Add(friendHelperSelectItemUIController);
			}
			m_aidItemList.get_Item(i).UpdateFriendHelperSelectItem(m_aidCharList.get_Item(i));
		}
		m_scrollRect.ScrollToTop();
		m_changeToFriendBtn.SetActiveSafely(BotGameAssistUIUtil.IsFuncOpen());
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close"));
	}

	private void OnActorDetailShow(FriendAidCharSimpleInfo _1)
	{
		if (EventOnActorDetailShow != null)
		{
			EventOnActorDetailShow(_1);
		}
	}

	private void OnFriendHelperSelect(string _1, string _1, bool _1, int _1)
	{
		if (EventOnFriendHelperSelect != null)
		{
			EventOnFriendHelperSelect(_1, _1, _1, _1);
		}
	}
}
