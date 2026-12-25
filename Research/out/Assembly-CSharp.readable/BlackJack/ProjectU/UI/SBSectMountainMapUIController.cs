using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectMountainMapUIController : UIControllerBase
{
	public Action<int> ActionOnMountainGateClick;

	private static Dictionary<int, GameObject> m_gates;

	private Dictionary<int, SBSectSingleMountainGateUICtrl> m_gateUICtrls = new Dictionary<int, SBSectSingleMountainGateUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/MainHall", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sectGateRoot;

	[AutoBind("./Root/MainHall/MainHallDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sectGateDummy;

	[AutoBind("./Root/MainHall/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sectPlaqueDummy;

	[AutoBind("./Root/MountainGate", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontGate;

	[AutoBind("./Root/MiddleMountain", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_midGate;

	[AutoBind("./Root/BackMountain", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_backGate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gates = new Dictionary<int, GameObject>
		{
			{ 1, m_sectGateRoot },
			{ 2, m_frontGate },
			{ 3, m_midGate },
			{ 4, m_backGate }
		};
		foreach (KeyValuePair<int, GameObject> gate in m_gates)
		{
			SBSectSingleMountainGateUICtrl sBSectSingleMountainGateUICtrl = GameObjectUtility.AddControllerToGameObject<SBSectSingleMountainGateUICtrl>(gate.Value);
			sBSectSingleMountainGateUICtrl.InitGate(gate.Key);
			sBSectSingleMountainGateUICtrl.ActionOnGateClick = OnGateClick;
			m_gateUICtrls.Add(gate.Key, sBSectSingleMountainGateUICtrl);
			if (gate.Key != 1)
			{
				sBSectSingleMountainGateUICtrl.HideMountainGate();
			}
		}
	}

	private void UpdateMaiMountainGate(int p1, bool p2 = true, SBSectMatchUserSummary p3 = null)
	{
		if (!p2)
		{
			m_sectGateRoot.SetActiveSafely(p2: false);
			return;
		}
		m_sectGateRoot.SetActiveSafely(p2: true);
		if (m_sectGateDummy.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_sectGateDummy.transform.GetChild(0).gameObject);
		}
		int p4 = p3?.DefencePlayerInfo.HomeStyleId ?? GameStaticVar.gamePlayer._0024PEe();
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(p4);
		if (configDataSelfBuildSectHomeStyleInfo != null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataSelfBuildSectHomeStyleInfo.HomePath);
			if (asset != null)
			{
				GameObjectUtility.CreateObject(asset, m_sectGateDummy.transform);
			}
		}
		if (m_sectPlaqueDummy.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_sectPlaqueDummy.transform.GetChild(0).gameObject);
		}
		int p5 = p3?.DefencePlayerInfo.PlaqueStyleId ?? GameStaticVar.gamePlayer._0024QEe();
		ConfigDataSelfBuildSectPlaqueStyleInfo configDataSelfBuildSectPlaqueStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(p5);
		if (configDataSelfBuildSectPlaqueStyleInfo != null)
		{
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(configDataSelfBuildSectPlaqueStyleInfo.PlaquePath);
			if (asset2 != null)
			{
				GameObjectUtility.CreateObject(asset2, m_sectPlaqueDummy.transform);
			}
		}
	}

	public void UpdateMountainGateInfos4DefenseMode(Dictionary<int, SBSectCityDefenceInfo> p1, int p2, bool p3 = false)
	{
		if (p1 == null)
		{
			Debug.LogError("defenseGateInfos == null");
			return;
		}
		if (p1.ContainsKey(1))
		{
			UpdateMaiMountainGate(p1.get_Item(1).Level);
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> item in p1)
		{
			if (m_gateUICtrls.ContainsKey(item.Key))
			{
				m_gateUICtrls.get_Item(item.Key).SetActiveSafely(p2: true);
				m_gateUICtrls.get_Item(item.Key).ShowDefenseViewMountainGate(item.Value, p2 == item.Key);
			}
		}
		m_mainState.SetToUIStateExtra("Show", p3);
	}

	public void UpdateMountainGateInfos4AttackMode(Dictionary<int, SBSectCityDefenceInfo> p1, Dictionary<int, SBSectCityChallengeInfo> p2, int p3, SBSectMatchUserSummary p4, bool p5 = false)
	{
		foreach (KeyValuePair<int, SBSectSingleMountainGateUICtrl> gateUICtrl in m_gateUICtrls)
		{
			gateUICtrl.Value.SetActiveSafely(p2: false);
		}
		if (p1.ContainsKey(1))
		{
			UpdateMaiMountainGate(p1.get_Item(1).Level, p2: true, p4);
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> item in p1)
		{
			SBSectCityChallengeStatus p6 = SBSectCityChallengeStatus.Init;
			if (p2.TryGetValue(item.Key, out var value))
			{
				p6 = value.Status;
			}
			if (m_gateUICtrls.ContainsKey(item.Key))
			{
				if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(item.Key) == null)
				{
					Debug.LogError("cityCfg == null: " + item.Key);
					continue;
				}
				m_gateUICtrls.get_Item(item.Key).SetActiveSafely(p2: true);
				m_gateUICtrls.get_Item(item.Key).ShowAttackViewMountainGate(item.Value, p6, p3 == item.Key);
			}
		}
		m_mainState.SetToUIStateExtra("Show", p5);
	}

	private void OnGateClick(int p1)
	{
		if (!m_gateUICtrls.ContainsKey(p1))
		{
			Debug.LogError("!m_gateUICtrls.ContainsKey(sectGateId):" + p1);
		}
		else if (ActionOnMountainGateClick != null)
		{
			ActionOnMountainGateClick(p1);
		}
	}
}
