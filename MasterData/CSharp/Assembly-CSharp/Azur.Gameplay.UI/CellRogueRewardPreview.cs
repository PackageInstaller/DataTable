using Azur.Gameplay.Rogue;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRogueRewardPreview : UIModule
{
	private const string GO_FIRST_PASS = "go_firstPass";

	private GameObjectBinderWrapBool m_goFirstPass;

	private const string CELL_ICON_CIRCLE = "cellIconCircle";

	private RectTransform m_cellIconCircle;

	private CellIconCircle iconCircle;

	private RogueReviewRewardData m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconCircle = bind.GetComponent<RectTransform>("cellIconCircle");
		m_goFirstPass = new GameObjectBinderWrapBool("go_firstPass", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		iconCircle = AddModule<CellIconCircle, GameObject>(this, m_cellIconCircle.gameObject);
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellRogueRewardPreviewOptions cellRogueRewardPreviewOptions)
		{
			m_rewardData = cellRogueRewardPreviewOptions.rewardData;
		}
	}

	public void RefreshUI()
	{
		if (m_rewardData != null)
		{
			m_goFirstPass.Value = m_rewardData.isFirstPass;
			iconCircle.SetGeneralContent(m_rewardData.reward.itemType, m_rewardData.reward.itemId, new CellIconCircle.CellIconCircleParams());
		}
	}
}
