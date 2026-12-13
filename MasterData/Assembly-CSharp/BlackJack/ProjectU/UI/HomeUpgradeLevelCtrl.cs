using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeUpgradeLevelCtrl : UIControllerBase
{
	public bool m_isOriginalLevel;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_uiStateCtrl;

	[AutoBind("./Root/Upgrade/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	public static HomeUpgradeLevelCtrl CreateUpgradeLevelCtrl(Transform _1, UIIntent _1, bool _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_homeCommonUpgradeBtnUIResPath), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		HomeUpgradeLevelCtrl homeUpgradeLevelCtrl = GameObjectUtility.AddControllerToGameObject<HomeUpgradeLevelCtrl>(gameObject);
		homeUpgradeLevelCtrl.Initlize(typeof(HomeUpgradeLevelCtrl).Name, _1: true);
		homeUpgradeLevelCtrl.m_isOriginalLevel = _1;
		return homeUpgradeLevelCtrl;
	}

	public void UpdateStatus(HomeBuildingType _1)
	{
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1);
		m_uiStateCtrl.SetToUIStateExtra("Normal");
		int num = (m_isOriginalLevel ? homeBuilding.Level : (homeBuilding.Level + 1));
		m_levelText.text = UIUtility.GetComplexChineseNumber(num);
	}
}
