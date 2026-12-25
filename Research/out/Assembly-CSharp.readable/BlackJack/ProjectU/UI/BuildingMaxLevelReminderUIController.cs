using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuildingMaxLevelReminderUIController : UIControllerBase
{
	private GameObjectPool<BuildingDescUIController> m_descPool = new GameObjectPool<BuildingDescUIController>();

	private HomeUpgradeLevelCtrl m_levelIconCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Root/Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_title;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Root/Detail/BuildingGroup1/BuildingImage1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_buildingImage;

	[AutoBind("./Root/Detail/BuildingGroup1/HomeCommonItemUIDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buildingLevelDummy;

	[AutoBind("./Root/Detail/DescriptionPannel1/UnlockConditionScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Root/Detail/DescriptionPannel1/UnlockConditionScrollView/Viewport/Content/UnlockFunctionGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descTemplate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_descPool.Setup(m_descTemplate, m_content);
		m_levelIconCtrl = HomeUpgradeLevelCtrl.CreateUpgradeLevelCtrl(m_buildingLevelDummy.transform, null, p3: true);
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataHomeBuildingInfo p1, ConfigDataHomeBuildingLevelInfo p2)
	{
		m_levelIconCtrl.UpdateStatus(p1.BuildingType);
		m_title.text = ConfigDataUtils._0024Shb(p1.BuildingNameStrKey);
		m_buildingImage.sprite = AssetUtility.GetSprite(p2.BuildingIconPath);
		m_descPool.Deactive();
		foreach (int item in p2.BuildingDescGroupPerLevel)
		{
			ConfigDataHomeBuildingDescInfo configDataHomeBuildingDescInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingDescInfo(item);
			m_descPool.Allocate().Refresh(configDataHomeBuildingDescInfo);
		}
	}
}
