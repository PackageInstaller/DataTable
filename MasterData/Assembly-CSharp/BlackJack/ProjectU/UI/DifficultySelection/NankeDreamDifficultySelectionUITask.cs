using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI.DifficultySelection;

public class NankeDreamDifficultySelectionUITask : RiftReviewDifficultySelectionUITaskBase
{
	public const string TaskName = "NankeDreamDifficultySelectionUITask";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NankeDreamDifficultySelectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/NanKeYiMengPrefab_ABS/NanKeYiMengDifficultySelectionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "NankeDreamDifficultySelectionUIController",
			m_attachLayerName = "NankeDreamDifficultySelectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftReviewDifficultySelectionUIController")
		}
	};

	public NankeDreamDifficultySelectionUITask(string _1)
		: base("NankeDreamDifficultySelectionUITask")
	{
	}

	public static NankeDreamDifficultySelectionUITask StartUITask(RiftChapterDifficult _1 = RiftChapterDifficult.RiftChapterDifficult_Hard, RiftChapterDifficult _1 = RiftChapterDifficult.RiftChapterDifficult_Normal, Action<RiftChapterDifficult> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("NankeDreamDifficultySelectionUITask");
		uIIntentCustom.SetParam("CurrentDifficulty", _1);
		uIIntentCustom.SetParam("SelectedDifficulty", _1);
		uIIntentCustom.SetParam("EventOnDifficultyChange", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is NankeDreamDifficultySelectionUITask result))
		{
			Debug.LogError("start NankeDreamDifficultySelectionUITask failure");
			return null;
		}
		return result;
	}
}
