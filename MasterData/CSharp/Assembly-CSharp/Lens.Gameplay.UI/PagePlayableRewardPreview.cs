using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.UI.RewardPreview;
using Gameplay.Manager.UIManager;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pagePlayableRewardPreview")]
public class PagePlayableRewardPreview : Page
{
	private const string TXT_TITLE = "txt_title";

	private const string TXT_DESC = "txt_desc";

	private const string LIST_REWARD = "list_reward";

	private const string SUBMIT_BTN = "submitBtn";

	private const string CLOSE_BTN = "closeBtn";

	private const string REWARD_CONDITION = "rewardCondition";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LButtonBinderWrap<UnityAction> m_submitBtn;

	private LButtonBinderWrap<UnityAction> m_closeBtn;

	private GameObjectBinderWrapBool m_rewardCondition;

	private LList m_cellReward;

	private TableComponent<CellPlayableReward> m_rewardList;

	private PagePlayableRewardPreviewOptions m_Options;

	private bool m_IsTriggerButtonEvent;

	private string m_RewardDescTemplate;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_submitBtn = new LButtonBinderWrap<UnityAction>("submitBtn", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_rewardCondition = new GameObjectBinderWrapBool("rewardCondition", bind);
	}

	public override void Created()
	{
		m_rewardList = AddComponent<TableComponent<CellPlayableReward>>();
		m_cellReward = bind.Get<LList>("list_reward");
		m_cellReward.onAddHandler = OnList_AddRewardCell;
		m_cellReward.onDeleteHandler = OnList_DeleteRewardCell;
	}

	public override void OnPreOpen()
	{
		if (options is PagePlayableRewardPreviewOptions pagePlayableRewardPreviewOptions)
		{
			m_Options = pagePlayableRewardPreviewOptions;
		}
	}

	public override void OnOpen()
	{
		m_submitBtn.Add = OnClickSubmitBtn;
		m_closeBtn.Add = OnClickCloseBtn;
		RefreshContent();
	}

	private void RefreshContent()
	{
		if (m_Options != null)
		{
			m_txtTitle.Value = TDWordsTable.GetValue(m_Options.titleWordsKey);
			m_txtDesc.Value = TDWordsTable.GetValue(m_Options.descWordsKey);
			if (m_Options.rewardDescWordsKeyTemplate != null)
			{
				m_RewardDescTemplate = TDWordsTable.GetValue(m_Options.rewardDescWordsKeyTemplate);
			}
			if (m_cellReward != null && m_cellReward.gameObject != null)
			{
				m_cellReward.gameObject.SetActive(m_Options.showRewardBox);
			}
			m_rewardCondition.Value = m_Options.showRewardBox;
			if (m_Options.showRewardBox)
			{
				m_cellReward.totalCount = ((m_Options.rewardCount > 0) ? m_Options.rewardCount : 3);
				m_cellReward.ReloadData();
			}
		}
	}

	private void OnClickSubmitBtn()
	{
		m_IsTriggerButtonEvent = true;
		m_Options?.onSubmitCallback?.Invoke();
		UIManager.Close(UIPageName.pagePlayableRewardPreview);
	}

	private void OnClickCloseBtn()
	{
		OnCancel();
		UIManager.Close(UIPageName.pagePlayableRewardPreview);
	}

	private void OnCancel()
	{
		m_IsTriggerButtonEvent = true;
		m_Options?.onCloseCallback?.Invoke();
	}

	public override void OnClose()
	{
		if (!m_IsTriggerButtonEvent)
		{
			OnCancel();
		}
		m_IsTriggerButtonEvent = false;
		base.OnClose();
	}

	private void OnList_AddRewardCell(GameObject go, int index, bool isAnim)
	{
		CellPlayableReward cellPlayableReward = m_rewardList.Spawn(go, index);
		if (m_Options == null)
		{
			return;
		}
		string iconPath = null;
		string descWordsKey = null;
		if (m_Options.rewardIconPaths != null && index < m_Options.rewardIconPaths.Count)
		{
			iconPath = m_Options.rewardIconPaths.get_Item(index);
		}
		if (!string.IsNullOrEmpty(m_RewardDescTemplate) && m_RewardDescTemplate.Contains("{0}"))
		{
			int num = m_Options.rewardCount - 1 - index;
			int num2 = 0;
			if (m_Options.scoreThresholds != null && num >= 0 && num < m_Options.scoreThresholds.Count)
			{
				num2 = m_Options.scoreThresholds.get_Item(num);
			}
			descWordsKey = string.Format(m_RewardDescTemplate, num2);
		}
		else if (m_Options.rewardDescWordsKeys != null && index < m_Options.rewardDescWordsKeys.Count)
		{
			descWordsKey = TDWordsTable.GetValue(m_Options.rewardDescWordsKeys.get_Item(index));
		}
		cellPlayableReward.ShowReward(iconPath, descWordsKey, CheckRewardIsDone(index));
	}

	private bool CheckRewardIsDone(int index)
	{
		int num = m_Options.rewardCount - index;
		if (m_Options.useRewardTierForDoneCheck)
		{
			return m_Options.completedRewardTier >= num;
		}
		if (m_Options.scoreThresholds == null)
		{
			return false;
		}
		int num2 = num - 1;
		if (num2 >= 0 && num2 < m_Options.scoreThresholds.Count)
		{
			return m_Options.lastScore >= (uint)m_Options.scoreThresholds.get_Item(num2);
		}
		return false;
	}

	private void OnList_DeleteRewardCell(GameObject go, int index, bool isAnim)
	{
		m_rewardList.Despawn(index);
	}
}
