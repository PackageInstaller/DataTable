using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WorldNewStrange2UITask(string _1) : WorldMapNewStrangeMazeUITask(typeof(WorldNewStrange2UITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WorldNewStrange2UI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/NewYearStrangeTalkUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldNewStrange2UI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeRankUIController"),
			m_ctrlName = "NewBossChallengeRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public new static WorldNewStrange2UITask StartUITask(UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WorldMapNewStrangeMazeUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is WorldNewStrange2UITask result))
		{
			Debug.LogError("start WorldMapNewStrangeMazeUITask error! ");
			return null;
		}
		return result;
	}
}
