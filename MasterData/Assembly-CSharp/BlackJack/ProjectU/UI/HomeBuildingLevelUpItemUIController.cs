using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingLevelUpItemUIController : UIControllerBase
{
	private HomeUpgradeBtnUIController m_ctrl;

	[AutoBind("./LevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelIcon;

	[AutoBind("./EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyGroup;

	[AutoBind("./HomeCommonUpgradeDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_homeCommonUpgradeDummy;

	public void ShowItem(int _1, ConfigDataHomeBuildingInfo _1)
	{
		m_ctrl.ShowLevel(_1);
		m_emptyGroup.SetActiveSafely(_1: false);
		if (_1 == 0)
		{
			m_ctrl.SetActiveSafely(_1: false);
			m_levelIcon.SetActiveSafely(_1: false);
			m_emptyGroup.SetActiveSafely(_1: true);
		}
		else
		{
			m_ctrl.SetActiveSafely(_1: true);
			m_levelIcon.SetActiveSafely(_1: true);
			m_levelIcon.sprite = AssetUtility.GetSprite(_1.GetLevelConfInfo(_1).BuildingIconPath);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		m_ctrl = HomeUpgradeBtnUIController.CreateItemIcon(m_homeCommonUpgradeDummy.transform);
		base.OnBindFiledsCompleted();
	}
}
