using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildRecommendListUIController : MonoBehaviour
{
	private InputField m_searchInput;

	private ButtonEx m_applyButton;

	private ButtonEx m_inviteButton;

	private Transform m_inviteRedMark;

	private GuildNoGuildUIController m_noGuildCtrl;

	private EasyObjectPool m_objectPool;

	public List<GuildSummaryInfo> guildList { get; private set; }

	public LoopVerticalScrollRect scrollView { get; private set; }

	public GuildSummaryInfo selectInfo { get; private set; }

	private void Awake()
	{
		base.transform.Find("Detail/JoinPanel/ChangeButton").GetComponent<ButtonEx>().onClick.AddListener(OnRecommondChangeBtnClick);
		base.transform.Find("Detail/JoinPanel/InquireButton").GetComponent<ButtonEx>().onClick.AddListener(OnSearchBtnClick);
		m_applyButton = base.transform.Find("Detail/JoinPanel/InviteButton").GetComponent<ButtonEx>();
		m_applyButton.onClick.AddListener(OnApplyBtnClick);
		base.transform.Find("Detail/JoinPanel/LigeButton").GetComponent<ButtonEx>().onClick.AddListener(OnCreateGuildClick);
		base.transform.Find("Detail/JoinPanel/ManifestoButton").GetComponent<ButtonEx>().OnClick.AddListener(OnManifestoClick);
		m_inviteButton = base.transform.Find("Detail/JoinPanel/RecruitUnion/RecruitUnion1").GetComponent<ButtonEx>();
		m_inviteButton.OnClick.AddListener(OnInviteBtnClick);
		m_inviteRedMark = m_inviteButton.transform.Find("RedMark");
		m_searchInput = base.transform.Find("Detail/JoinPanel/InputField").GetComponent<InputField>();
		m_searchInput.onValueChanged.AddListener(OnSearchInputValueChange);
		m_noGuildCtrl = base.transform.GetComponent<GuildNoGuildUIController>();
		Transform transform = base.transform.Find("Detail/JoinPanel/ScrollView");
		scrollView = transform.GetComponent<LoopVerticalScrollRect>();
		m_objectPool = transform.GetComponent<EasyObjectPool>();
		GameObjectUtility.AddControllerToGameObject<GuildListItemController>(m_objectPool.poolInfo[0].prefab);
		m_objectPool.poolInfo[0].prefab.gameObject.SetActiveSafely(_1: false);
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.CreatePools();
	}

	public void ShowList(List<GuildSummaryInfo> _1)
	{
		guildList = _1;
		selectInfo = null;
		scrollView.totalCount = ((guildList != null) ? guildList.Count : 0);
		scrollView.RefillCells();
		int num = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024HtD().Count() : 0);
		m_inviteButton.transform.parent.SetActiveSafely(num > 0);
	}

	public void SelectGuild(GuildSummaryInfo _1)
	{
		selectInfo = _1;
		m_applyButton.interactable = ((selectInfo == null || !selectInfo.HaveSendJoinReq) ? true : false);
		if (null == scrollView || null == scrollView.content)
		{
			return;
		}
		RectTransform content = scrollView.content;
		for (int i = 0; i < content.childCount; i++)
		{
			GuildListItemController component = content.GetChild(i).GetComponent<GuildListItemController>();
			if (component != null)
			{
				component.UpdateSelect(_1);
			}
		}
	}

	protected void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildListItemController component = _1.GetComponent<GuildListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnUIItemClick));
	}

	protected void OnUIItemNeedFill(UIControllerBase _1)
	{
		GuildListItemController guildListItemController = _1 as GuildListItemController;
		GuildSummaryInfo guildSummaryInfo = ((guildList != null && guildList.Count > guildListItemController.ItemIndex) ? guildList.get_Item(guildListItemController.ItemIndex) : null);
		guildListItemController.ShowInfo(guildSummaryInfo);
		guildListItemController.UpdateSelect(selectInfo);
	}

	protected void OnUIItemClick(UIControllerBase _1)
	{
		GuildListItemController guildListItemController = _1 as GuildListItemController;
		AudioPlayUtility.PlaySoundIndependently("UI_BangHui_ButtonClick");
		SelectGuild(guildListItemController.guildSummaryInfo);
	}

	private void OnRecommondChangeBtnClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnRecommondChangeBtnClick();
		}
		m_searchInput.text = "";
	}

	private void OnSearchBtnClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnSearchBtnClick(m_searchInput.text);
		}
	}

	private void OnApplyBtnClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnRecommondApplyBtnClick(selectInfo);
		}
	}

	private void OnCreateGuildClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnShowCreateBtnClick();
		}
	}

	private void OnSearchInputValueChange(string _1)
	{
		if (string.IsNullOrEmpty(m_searchInput.text))
		{
			m_noGuildCtrl.OnSearchBtnClick(string.Empty);
		}
	}

	private void OnSubmitSearchText(string _1)
	{
		string text = m_searchInput.text;
		text = (string.IsNullOrEmpty(text) ? text : CommonUtility.FilterEmoji(text));
		m_searchInput.text = (string.IsNullOrEmpty(text) ? text : Singleton<SensitiveWordManager>.Default._0024kdb("", text));
	}

	private void OnManifestoClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnGuildManifestoBtnClick(selectInfo);
		}
	}

	private void OnInviteBtnClick()
	{
		if (null != m_noGuildCtrl)
		{
			m_noGuildCtrl.OnShowInviteListBtcClick();
		}
	}
}
