using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerStepUIController : UIControllerBase
{
	private int m_stateRandom;

	private const string m_treasurePath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/TreasureImagePrefab.prefab";

	private const string m_unknowPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/LiziYanFx.prefab";

	private const string m_bossPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_XYJ_UI_Boss.prefab";

	private const string m_doorPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_XYJ_UI_Door.prefab";

	private const string m_shopPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_XYJ_UI_Shop.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ColorState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_colorStateCtrl;

	[AutoBind("./ClickBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./DummyGroup/TreasureDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureDummy;

	[AutoBind("./DummyGroup/DoorDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_doorDummy;

	[AutoBind("./DummyGroup/ShopDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shopDummy;

	[AutoBind("./DummyGroup/BossDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossDummy;

	[AutoBind("./DummyGroup/YanDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yanDummy;

	[AutoBind("./BubbleImage/Bubble/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bubbleImage;

	public ClimbTowerWayPointInitInfo m_waypointInfo { get; private set; }

	public void UpdateWaypointInfo(ClimbTowerWayPointInitInfo p1)
	{
		m_waypointInfo = p1;
		m_stateRandom = ((Random.Range(0, 100) >= 50) ? 1 : 0);
		SetSelectState(p1: false);
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ((m_waypointInfo != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p1.InitEventId) : null);
		if (configDataClimbTowerEventInfo != null)
		{
			ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(configDataClimbTowerEventInfo.HardMysteryShow);
			ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo3 = (XuanYuanSwordTowerClimbData.Instance.NeedHideEventDesc(p1.InitEventId) ? configDataClimbTowerEventInfo2 : configDataClimbTowerEventInfo);
			m_doorDummy.SetActiveSafely(p2: false);
			m_shopDummy.SetActiveSafely(p2: false);
			m_bossDummy.SetActiveSafely(p2: false);
			m_yanDummy.SetActiveSafely(p2: false);
			m_treasureDummy.SetActiveSafely(p2: false);
			switch (configDataClimbTowerEventInfo3.WayPointEffect)
			{
			case ClimbTowerEventShow.ClimbTowerEventShow_Boss:
				ShowSubPrefab(m_bossDummy, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_XYJ_UI_Boss.prefab");
				break;
			case ClimbTowerEventShow.ClimbTowerEventShow_Door:
				ShowSubPrefab(m_doorDummy, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_XYJ_UI_Door.prefab");
				break;
			case ClimbTowerEventShow.ClimbTowerEventShow_Shop:
				ShowSubPrefab(m_shopDummy, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UIPrefabFx_ABS/Prefab/FX_XYJ_UI_Shop.prefab");
				break;
			case ClimbTowerEventShow.ClimbTowerEventShow_Unknow:
			case ClimbTowerEventShow.ClimbTowerEventShow_Unkown:
				ShowSubPrefab(m_yanDummy, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/LiziYanFx.prefab");
				break;
			default:
			{
				ShowSubPrefab(m_treasureDummy, "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/TreasureImagePrefab.prefab");
				Image componentInChildren = m_treasureDummy.GetComponentInChildren<Image>();
				componentInChildren.sprite = AssetUtility.GetSprite(configDataClimbTowerEventInfo3.WayPointIcon);
				componentInChildren.SetNativeSize();
				break;
			}
			}
			m_bubbleImage.sprite = AssetUtility.GetSprite(configDataClimbTowerEventInfo3.PopIcon);
		}
	}

	public void SetSelectState(bool p1)
	{
		if (!p1)
		{
			string text = ((m_stateRandom == 0) ? "Normal1" : "Normal2");
			string text2 = ((m_stateCtrl.GetCurrentUIState() == null) ? string.Empty : m_stateCtrl.GetCurrentUIState().StateName);
			if (text != text2)
			{
				m_stateCtrl.SetToUIStateExtra(text);
			}
			return;
		}
		string text3 = ((m_stateRandom == 0) ? "SeceltedAnime1" : "SeceltedAnime2");
		string stateName2 = ((m_stateRandom == 0) ? "SeceltedStay1" : "SeceltedStay2");
		string text4 = ((m_stateCtrl.GetCurrentUIState() == null) ? string.Empty : m_stateCtrl.GetCurrentUIState().StateName);
		if (!(stateName2 != text4) || !(text3 != text4))
		{
			return;
		}
		m_stateCtrl.SetToUIStateExtra(text3, p2: false, p3: false, (bool flag) =>
		{
			if (flag)
			{
				m_stateCtrl.SetToUIStateExtra(stateName2, p2: false, p3: false);
			}
		});
	}

	private void ShowSubPrefab(GameObject p1, string p2)
	{
		if (p1.transform.childCount > 0)
		{
			p1.SetActiveSafely(p2: true);
			return;
		}
		GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(p2), p1.transform);
		p1.SetActiveSafely(p2: true);
	}
}
