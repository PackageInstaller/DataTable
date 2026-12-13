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

	private void UpdateMaiMountainGate(int _1, bool _1 = true, SBSectMatchUserSummary _1 = null)
	{
		if (!_1)
		{
			m_sectGateRoot.SetActiveSafely(_1: false);
			return;
		}
		m_sectGateRoot.SetActiveSafely(_1: true);
		if (m_sectGateDummy.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_sectGateDummy.transform.GetChild(0).gameObject);
		}
		int num = _1?.DefencePlayerInfo.HomeStyleId ?? GameStaticVar.gamePlayer._0024hDe();
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(num);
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
		int num2 = _1?.DefencePlayerInfo.PlaqueStyleId ?? GameStaticVar.gamePlayer._0024iDe();
		ConfigDataSelfBuildSectPlaqueStyleInfo configDataSelfBuildSectPlaqueStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(num2);
		if (configDataSelfBuildSectPlaqueStyleInfo != null)
		{
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(configDataSelfBuildSectPlaqueStyleInfo.PlaquePath);
			if (asset2 != null)
			{
				GameObjectUtility.CreateObject(asset2, m_sectPlaqueDummy.transform);
			}
		}
	}

	public void UpdateMountainGateInfos4DefenseMode(Dictionary<int, SBSectCityDefenceInfo> _1, int _1, bool _1 = false)
	{
		if (_1 == null)
		{
			Debug.LogError("defenseGateInfos == null");
			return;
		}
		if (_1.ContainsKey(1))
		{
			UpdateMaiMountainGate(_1.get_Item(1).Level);
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> item in _1)
		{
			if (m_gateUICtrls.ContainsKey(item.Key))
			{
				m_gateUICtrls.get_Item(item.Key).SetActiveSafely(_1: true);
				m_gateUICtrls.get_Item(item.Key).ShowDefenseViewMountainGate(item.Value, _1 == item.Key);
			}
		}
		m_mainState.SetToUIStateExtra("Show", _1);
	}

	public void UpdateMountainGateInfos4AttackMode(Dictionary<int, SBSectCityDefenceInfo> _1, Dictionary<int, SBSectCityChallengeInfo> _1, int _1, SBSectMatchUserSummary _1, bool _1 = false)
	{
		foreach (KeyValuePair<int, SBSectSingleMountainGateUICtrl> gateUICtrl in m_gateUICtrls)
		{
			gateUICtrl.Value.SetActiveSafely(_1: false);
		}
		if (_1.ContainsKey(1))
		{
			UpdateMaiMountainGate(_1.get_Item(1).Level, _1: true, _1);
		}
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> item in _1)
		{
			SBSectCityChallengeStatus sBSectCityChallengeStatus = SBSectCityChallengeStatus.Init;
			if (_1.TryGetValue(item.Key, out var value))
			{
				sBSectCityChallengeStatus = value.Status;
			}
			if (m_gateUICtrls.ContainsKey(item.Key))
			{
				if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(item.Key) == null)
				{
					Debug.LogError("cityCfg == null: " + item.Key);
					continue;
				}
				m_gateUICtrls.get_Item(item.Key).SetActiveSafely(_1: true);
				m_gateUICtrls.get_Item(item.Key).ShowAttackViewMountainGate(item.Value, sBSectCityChallengeStatus, _1 == item.Key);
			}
		}
		m_mainState.SetToUIStateExtra("Show", _1);
	}

	private void OnGateClick(int _1)
	{
		if (!m_gateUICtrls.ContainsKey(_1))
		{
			Debug.LogError("!m_gateUICtrls.ContainsKey(sectGateId):" + _1);
		}
		else if (ActionOnMountainGateClick != null)
		{
			ActionOnMountainGateClick(_1);
		}
	}
}
