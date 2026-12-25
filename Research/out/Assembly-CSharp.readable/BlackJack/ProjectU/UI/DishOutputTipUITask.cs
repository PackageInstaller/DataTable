using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class DishOutputTipUITask : UITask
{
	private DishOutputTipUIController m_mainUICtrl;

	private int m_currPlantLevel;

	private int m_maxPlantLevel;

	private int m_currCookingLevel;

	private const string TaskName = "DishOutputTipUITask";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DishOutputTipUILayer",
			m_isUILayer = true,
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuaJingXianLing_ABS/HuaJingXianLingDishOutPutUIPrefab.prefab"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "DishOutputTipUIController",
			m_attachLayerName = "DishOutputTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DishOutputTipUIController")
		}
	};

	public DishOutputTipUITask(string p1)
		: base("DishOutputTipUITask")
	{
	}

	public static DishOutputTipUITask StartUITask()
	{
		UIIntent p = new UIIntent("DishOutputTipUITask");
		if (!(UIManager.Instance.StartUITask(p, p2: true) is DishOutputTipUITask result))
		{
			Debug.LogError("start DishOutputTipUITask failure");
			return null;
		}
		return result;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as DishOutputTipUIController;
			m_mainUICtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		PlantHomeBuilding plantHomeBuilding = m_playerContext.GamePlayer._0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		m_currPlantLevel = plantHomeBuilding.GetLevel();
		m_maxPlantLevel = plantHomeBuilding.GetMaxLevel();
		m_currCookingLevel = m_playerContext.GamePlayer._0024bce<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetLevel();
		if (ConfigDataLoader.Instance.GetConfigDataHomeAutoProductFoodRate(m_currPlantLevel).CookLevel > m_currCookingLevel)
		{
			m_currPlantLevel--;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_currPlantLevel, m_currCookingLevel, m_maxPlantLevel);
		if (m_currPlantLevel > 1)
		{
			m_corutineHelper.StartCorutine(m_mainUICtrl.ScrollToCurrentLevel());
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}
}
