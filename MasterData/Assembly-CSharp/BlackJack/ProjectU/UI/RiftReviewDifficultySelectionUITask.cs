using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class RiftReviewDifficultySelectionUITask : RiftReviewDifficultySelectionUITaskBase
{
	public const string TaskName = "RiftReviewDifficultySelectionUITask";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftReviewDifficultySelectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TheShadowPrefab_ABS/TheShadowDifficultySelectionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "RiftReviewDifficultySelectionUIController",
			m_attachLayerName = "RiftReviewDifficultySelectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftReviewDifficultySelectionUIController")
		}
	};

	public RiftReviewDifficultySelectionUITask(string p1)
		: base("RiftReviewDifficultySelectionUITask")
	{
	}

	public static RiftReviewDifficultySelectionUITask StartUITask(RiftChapterDifficult p1 = RiftChapterDifficult.RiftChapterDifficult_Hard, RiftChapterDifficult p2 = RiftChapterDifficult.RiftChapterDifficult_Normal, Action<RiftChapterDifficult> p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("RiftReviewDifficultySelectionUITask");
		uIIntentCustom.SetParam("CurrentDifficulty", p1);
		uIIntentCustom.SetParam("SelectedDifficulty", p2);
		uIIntentCustom.SetParam("EventOnDifficultyChange", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is RiftReviewDifficultySelectionUITask result))
		{
			Debug.LogError("start RiftReviewDifficultySelectionUITask failure");
			return null;
		}
		return result;
	}
}
