using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageDieDieLeJoin")]
public class PageDieDieLeJoin : Page
{
	private const string TXT_TITLE = "txt_title";

	private const string TXT_DESC = "txt_desc";

	private const string LIST_REWARD = "list_reward";

	private const string SUBMIT_BTN = "submitBtn";

	private const string CLOSE_BTN = "closeBtn";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LButtonBinderWrap<UnityAction> m_submitBtn;

	private LButtonBinderWrap<UnityAction> m_closeBtn;

	private LList m_cellReward;

	private TableComponent<CellDieDieLeReward> m_rewardList;

	private uint m_LastPlayableScore;

	private List<int> m_PlayScoreList;

	private bool IsTrggerButtonEvent;

	private bool m_IsActiveJenga;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_submitBtn = new LButtonBinderWrap<UnityAction>("submitBtn", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
	}

	public override void Destroy()
	{
		base.Destroy();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaUpdateData, OnPuzzleJengaUpdateData);
	}

	public override void Created()
	{
		m_rewardList = AddComponent<TableComponent<CellDieDieLeReward>>();
		m_cellReward = bind.Get<LList>("list_reward");
		m_cellReward.onAddHandler = OnList_AddRewardCell;
		m_cellReward.onDeleteHandler = OnList_DeleteRewardCell;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPuzzleJengaUpdateData, OnPuzzleJengaUpdateData);
	}

	public override void OnOpen()
	{
		m_submitBtn.Add = OnClickSubmitBtn;
		m_closeBtn.Add = OnClickCloseBtn;
	}

	private void OnClickSubmitBtn()
	{
		IsTrggerButtonEvent = true;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaTriggerButton, VarList.Get() < 3);
		UIManager.Close(UIPageName.pageDieDieLeJoin);
	}

	private void OnClickCloseBtn()
	{
		OnEscButtonShortCut();
		UIManager.Close(UIPageName.pageDieDieLeJoin);
	}

	private void OnEscButtonShortCut()
	{
		IsTrggerButtonEvent = true;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaTriggerButton, VarList.Get() < 4);
	}

	public override void OnClose()
	{
		if (!IsTrggerButtonEvent)
		{
			OnEscButtonShortCut();
		}
		base.OnClose();
		OnCloseCallback();
	}

	private void OnPuzzleJengaUpdateData(EWorldEvent id, VarList args)
	{
		m_LastPlayableScore = args.GetUint(0);
		int id2 = args.GetInt(1);
		m_IsActiveJenga = args.GetBool(2);
		PlayableUnit playableUnit = AzurWorld.PlayableUnitMgr?.GetUnit(id2);
		m_PlayScoreList = ((playableUnit != null) ? playableUnit.Config.playScore : new List<int> { 60, 80, 100 });
		m_cellReward.totalCount = 3;
		m_cellReward.ReloadData();
		m_txtTitle.Value = TDWordsTable.GetValue(string.Format("puzzle_jenga_{0}_releasetotem", m_IsActiveJenga ? "active" : "common"));
		m_txtDesc.Value = TDWordsTable.GetValue(string.Format("puzzle_jenga_{0}_Introduction", m_IsActiveJenga ? "active" : "common"));
	}

	private void OnList_AddRewardCell(GameObject go, int index, bool isAnim)
	{
		CellDieDieLeReward cellDieDieLeReward = m_rewardList.Spawn(go, index);
		int num = 3 - index;
		cellDieDieLeReward.ShowReward(num, CheckRewardIsDone(num, m_LastPlayableScore), m_IsActiveJenga);
	}

	private void OnList_DeleteRewardCell(GameObject go, int index, bool isAnim)
	{
		m_rewardList.Despawn(index);
	}

	private bool CheckRewardIsDone(int id, uint score)
	{
		if (score >= m_PlayScoreList.get_Item(2))
		{
			return true;
		}
		if (score >= m_PlayScoreList.get_Item(1) && id <= 2)
		{
			return true;
		}
		if (score >= m_PlayScoreList.get_Item(0) && id <= 1)
		{
			return true;
		}
		return false;
	}
}
