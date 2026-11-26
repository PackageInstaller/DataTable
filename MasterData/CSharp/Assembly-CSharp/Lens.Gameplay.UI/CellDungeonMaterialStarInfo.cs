using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellDungeonMaterialStarInfo : UIModule
{
	private const string ACTIVE_STAR = "active_star";

	private const string TEXT_DESC = "text_desc";

	private const string IMG_REWARD = "img_reward";

	private const string TEXT_REWARD_COUNT = "text_reward_count";

	private const string ACTIVE_BG_COMPLETED = "active_bgCompleted";

	private const string ACTIVE_COMPLETED = "active_completed";

	private const string ACTIVE_DOT = "active_dot";

	private GameObjectBinderWrapBool m_activeStar;

	private LTextMeshProUGUIBinderWrap<string> m_textDesc;

	private LImageBinderWrap<string> m_imgReward;

	private LTextMeshProUGUIBinderWrap<string> m_textRewardCount;

	private GameObjectBinderWrapBool m_activeBgCompleted;

	private GameObjectBinderWrapBool m_activeCompleted;

	private GameObjectBinderWrapBool m_activeDot;

	private const string TXT_DESC = "txt_desc";

	private LTextMeshProUGUI m_txtDesc;

	private const string UI_STATE_CONTROLLER = "ui_state_machine";

	private const string NormalStateName = "normal";

	private const string CompleteStateName = "complete";

	private CellDungeonMaterialStarInfoParam m_param;

	private LUIStateController m_stateController;

	private LTextMeshProUGUI m_textDescComp;

	private readonly Color NormalDescColor = new Color(54f / 255f, 89f / 255f, 97f / 255f);

	private readonly Color CompleteDescColor = new Color(98f / 255f, 8f / 15f, 140f / 255f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = bind.GetComponent<LTextMeshProUGUI>("txt_desc");
		m_activeStar = new GameObjectBinderWrapBool("active_star", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("text_desc", bind);
		m_imgReward = new LImageBinderWrap<string>("img_reward", bind);
		m_textRewardCount = new LTextMeshProUGUIBinderWrap<string>("text_reward_count", bind);
		m_activeBgCompleted = new GameObjectBinderWrapBool("active_bgCompleted", bind);
		m_activeCompleted = new GameObjectBinderWrapBool("active_completed", bind);
		m_activeDot = new GameObjectBinderWrapBool("active_dot", bind);
	}

	public override void Created()
	{
		m_stateController = bind.GetComponent<LUIStateController>("ui_state_machine");
		m_textDescComp = m_textDesc.bindData.obj as LTextMeshProUGUI;
	}

	public void Refresh(CellDungeonMaterialStarInfoParam param)
	{
		if (param != null)
		{
			m_param = param;
			Refresh(m_param.desc, m_param.complete, m_param.rewardCountStr, m_param.rewardIcon, m_param.useUIStateController);
		}
	}

	public void Refresh(string desc, bool complete, string rewardCountStr, string rewardIcon, bool useUIStateController)
	{
		m_activeStar.Value = complete;
		m_activeCompleted.Value = complete;
		m_activeBgCompleted.Value = complete;
		m_textDesc.Value = desc;
		m_textRewardCount.Value = rewardCountStr;
		m_imgReward.Value = rewardIcon;
		if (m_txtDesc != null)
		{
			if (complete)
			{
				m_txtDesc.SetFontAsset(ETMPFontType.B00);
			}
			else
			{
				m_txtDesc.SetFontAsset(ETMPFontType.A00);
			}
		}
		if (m_stateController != null)
		{
			string toUIState = "normal";
			if (useUIStateController)
			{
				toUIState = (complete ? "complete" : "normal");
			}
			m_stateController.SetToUIState(toUIState);
		}
		else if (m_textDescComp != null)
		{
			m_textDescComp.color = (complete ? CompleteDescColor : NormalDescColor);
		}
	}

	public void SetLastState(bool isLast)
	{
		m_activeDot.Value = !isLast;
	}
}
