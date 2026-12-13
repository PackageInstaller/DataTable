using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class NankeDreamAchievementUITask : AchievementUITask
{
	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NankeDreamAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/NanKeYiMengPrefab_ABS/NanKeYiMengAchievenmentUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NankeDreamAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AchievementUIController"),
			m_ctrlName = "NankeDreamAchievementUIController"
		}
	};

	public NankeDreamAchievementUITask(string _1)
		: base(typeof(NankeDreamAchievementUITask).Name)
	{
	}

	public new static void Show(ConfigDataBattleSceneInfo _1, bool _1 = true, BattleType _1 = BattleType.BattleType_None)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(NankeDreamAchievementUITask).Name);
		uIIntentCustom.SetParam("SceneInfo", _1);
		uIIntentCustom.SetParam("bShowNum", _1);
		uIIntentCustom.SetParam("BattleType", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}
}
