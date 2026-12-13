using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuildingGroupController : UIControllerBase
{
	public HomeUpgradeLevelCtrl m_btnCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./BuildingImage1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_buildingImage;

	[AutoBind("./HomeCommonItemUIDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeCommonItemUIDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Refresh(ConfigDataHomeBuildingLevelInfo _1, HomeBuildingType _1, UIIntent _1)
	{
		if (_1 != null)
		{
			Debug.Log("BuildingGroupController Started");
			m_state.SetToUIStateExtra((_1.Level == 0) ? "Empty" : "Normal");
			Debug.Log(_1.BuildingIconPath);
			m_buildingImage.sprite = AssetUtility.GetSprite(_1.BuildingIconPath);
			m_btnCtrl.UpdateStatus(_1);
			Debug.Log("BuildingGroupController Ended");
		}
	}
}
