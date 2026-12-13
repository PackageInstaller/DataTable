using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class RiftReviewLimitedHeroDisplayUITask : LimitedHeroDisplayUITaskBase
{
	public const string TaskName = "RiftReviewLimitedHeroDisplayUITask";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "RiftReviewLimitedHeroDisplayUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TheShadowPrefab_ABS/TheShadowDefiningHeroUIPrefab.prefab"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "RiftReviewLimitedHeroDisplayUIController",
			m_attachLayerName = "RiftReviewLimitedHeroDisplayUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LimitedHeroDisplayUIControllerBase")
		}
	};

	public RiftReviewLimitedHeroDisplayUITask(string _1)
		: base("RiftReviewLimitedHeroDisplayUITask")
	{
	}

	public static RiftReviewLimitedHeroDisplayUITask StartUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("RiftReviewLimitedHeroDisplayUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is RiftReviewLimitedHeroDisplayUITask result))
		{
			Debug.LogError("start RiftReviewLimitedHeroDisplayUITask failure");
			return null;
		}
		return result;
	}

	protected override void InitializeLimitedHeroInfo()
	{
		ConfigDataRiftReviewInfo reviewInfo = RiftReviewUtils.GetReviewInfo();
		foreach (int limitHeroId in reviewInfo.LimitHeroIds)
		{
			m_limitedActors.Add(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(limitHeroId));
		}
		foreach (int youChengHeroId in reviewInfo.YouChengHeroIds)
		{
			m_youChengActors.Add(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(youChengHeroId));
		}
	}
}
