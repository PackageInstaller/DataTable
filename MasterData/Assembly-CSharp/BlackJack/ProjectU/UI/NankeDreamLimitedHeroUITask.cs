using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class NankeDreamLimitedHeroUITask : LimitedHeroDisplayUITaskBase
{
	public const string TaskName = "NankeDreamLimitedHeroUITask";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "NankeDreamLimitedHeroUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/NanKeYiMengPrefab_ABS/NanKeYiMengDefiningHeroUIPrefab.prefab"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "NankeDreamLimitedHeroUIController",
			m_attachLayerName = "NankeDreamLimitedHeroUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LimitedHeroDisplayUIControllerBase")
		}
	};

	public NankeDreamLimitedHeroUITask(string _1)
		: base("NankeDreamLimitedHeroUITask")
	{
	}

	public static NankeDreamLimitedHeroUITask StartUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("NankeDreamLimitedHeroUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is NankeDreamLimitedHeroUITask result))
		{
			Debug.LogError("start NankeDreamLimitedHeroUITask failure");
			return null;
		}
		return result;
	}

	protected override void InitializeLimitedHeroInfo()
	{
		ConfigDataRiftReviewInfo nankeDreamConfigDataInfo = NankeDreamUtils.GetNankeDreamConfigDataInfo();
		foreach (int limitHeroId in nankeDreamConfigDataInfo.LimitHeroIds)
		{
			m_limitedActors.Add(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(limitHeroId));
		}
		foreach (int youChengHeroId in nankeDreamConfigDataInfo.YouChengHeroIds)
		{
			m_youChengActors.Add(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(youChengHeroId));
		}
	}
}
