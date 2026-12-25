using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuildingDescPanelController : UIControllerBase
{
	private GameObjectPool<BuildingDescUIController> m_descPool = new GameObjectPool<BuildingDescUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./DescriptionScrollView/Viewport/Content/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tipsText;

	[AutoBind("./UnlockConditionScrollView/Viewport/Content/UnlockFunctionGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descTemplate;

	[AutoBind("./UnlockConditionScrollView/Viewport/Content/UnlockFunctionGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_descTemplate1;

	[AutoBind("./UnlockConditionScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_descTemplate.SetActiveSafely(p2: false);
		m_descTemplate1.SetActiveSafely(p2: false);
		m_descPool.Setup(m_descTemplate, m_content);
	}

	public void Refresh(ConfigDataHomeBuildingInfo p1, ConfigDataHomeBuildingLevelInfo p2)
	{
		if (p2 == null)
		{
			return;
		}
		GameStaticVar.gamePlayer._0024Bce<HomeBuilding>(p1.ID);
		m_state.SetToUIStateExtra("UnlockCondition");
		m_tipsText.text = ConfigDataUtils._0024Shb(p2.BuildingLevelFuncDescStrKey);
		m_descPool.Deactive();
		foreach (int item in p2.BuildingDescGroupPerLevel)
		{
			m_descPool.Allocate().Refresh(ConfigDataLoader.Instance.GetConfigDataHomeBuildingDescInfo(item));
		}
	}
}
