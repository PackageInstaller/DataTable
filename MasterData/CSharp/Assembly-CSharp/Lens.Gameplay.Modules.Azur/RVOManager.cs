using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding.RVO;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RVOManager : BasePlay
{
	private bool isStop;

	private RVOSimulator m_Simulator;

	private Dictionary<EColliderDefinitionType, RVOLayer> m_ColliderLayer2RVOLayerDict = new Dictionary<EColliderDefinitionType, RVOLayer>();

	private Dictionary<EColliderDefinitionType, RVOLayer> m_ColliderLayer2RVOCollideWithDict = new Dictionary<EColliderDefinitionType, RVOLayer>();

	public const float TOKEN_INTERVAL = 3f;

	public const int TOKEN_NUM = 2;

	private int m_TokenID;

	private List<int> m_TokenIDList = new List<int>();

	private float m_PassTime;

	private HashSet<int> m_CanUsedToken = new HashSet<int>();

	public RVOSimulator Simulator => m_Simulator;

	protected override void OnCreate()
	{
		InitRVOSimulator();
		InitRVOColliderInfo();
	}

	protected override void OnDispose()
	{
		ClearRVOColliderInfo();
		RemoveRVOSimulator();
		ClearToken();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!isStop)
		{
			UpdateTokenList(deltaTime);
		}
	}

	public void InitRVOColliderInfo()
	{
		if (m_ColliderLayer2RVOLayerDict.Count > 0)
		{
			return;
		}
		CharacterCommonControlSO characterCommonControlConfig = BattleConfigManager.GetCharacterCommonControlConfig();
		if (!characterCommonControlConfig)
		{
			return;
		}
		foreach (CollisionDefinitionData initiative in characterCommonControlConfig.initiativeList)
		{
			RVOLayer value = (RVOLayer)initiative.colliderDefinitionType;
			if (initiative.colliderDefinitionType == EColliderDefinitionType.Default)
			{
				value = RVOLayer.DefaultAgent;
			}
			RVOLayer value2 = (RVOLayer)(initiative.FullyBlocked | EColliderDefinitionType.Default);
			m_ColliderLayer2RVOLayerDict.Add(initiative.colliderDefinitionType, value);
			m_ColliderLayer2RVOCollideWithDict.Add(initiative.colliderDefinitionType, value2);
		}
	}

	public void ClearRVOColliderInfo()
	{
		m_ColliderLayer2RVOLayerDict.Clear();
		m_ColliderLayer2RVOCollideWithDict.Clear();
	}

	public void RefreshRVOCtrl(RVOController rvoCtrl, EColliderDefinitionType colliderDefinitionType)
	{
		if ((bool)(UnityEngine.Object)(object)rvoCtrl)
		{
			InitRVOColliderInfo();
			if (m_ColliderLayer2RVOLayerDict.TryGetValue(colliderDefinitionType, out var value))
			{
				rvoCtrl.layer = value;
				rvoCtrl.collidesWith = m_ColliderLayer2RVOCollideWithDict.get_Item(colliderDefinitionType);
			}
			else
			{
				rvoCtrl.layer = RVOLayer.DefaultAgent;
				rvoCtrl.collidesWith = RVOLayer.DefaultAgent;
			}
		}
	}

	public void StopRVOSimulator()
	{
		isStop = true;
		if ((UnityEngine.Object)(object)m_Simulator != null)
		{
			m_Simulator.IsStop = true;
		}
	}

	public void StartRVOSimulator()
	{
		isStop = false;
		if ((UnityEngine.Object)(object)m_Simulator != null)
		{
			m_Simulator.IsStop = false;
		}
	}

	private void InitRVOSimulator()
	{
		if (!(UnityEngine.Object)(object)m_Simulator)
		{
			GameObject gameObject = new GameObject("[RVOSimulator]");
			m_Simulator = gameObject.AddComponent<RVOSimulator>();
			m_Simulator.useNavmeshAsObstacle = true;
			isStop = false;
		}
		if (((Component)(object)m_Simulator).GetComponent<RVOSimulatorManualUpdateAdapter>() == null)
		{
			((Component)(object)m_Simulator).gameObject.AddComponent<RVOSimulatorManualUpdateAdapter>();
		}
		((Component)(object)m_Simulator).gameObject.SetActive(value: true);
	}

	private void RemoveRVOSimulator()
	{
		if ((bool)(UnityEngine.Object)(object)m_Simulator)
		{
			UnityEngine.Object.Destroy(((Component)(object)m_Simulator).gameObject);
			m_Simulator = null;
		}
	}

	public void ChangeUpdateInterval(int interval)
	{
		m_Simulator.ChangeUpdateInterval(interval);
	}

	public int RegisterToken()
	{
		int num = m_TokenID++;
		m_TokenIDList.Add(num);
		return num;
	}

	public void UnRegisterToken(int tokenID)
	{
		m_TokenIDList.Remove(tokenID);
	}

	public void ClearToken()
	{
		m_CanUsedToken.Clear();
		m_TokenIDList.Clear();
		m_TokenID = 0;
		m_PassTime = 0f;
	}

	public bool TryUseToken(int tokenID)
	{
		return m_CanUsedToken.Remove(tokenID);
	}

	private void UpdateTokenList(float deltaTime)
	{
		m_PassTime += deltaTime;
		if (m_TokenIDList.Count != 0 && !(m_PassTime < 3f))
		{
			m_PassTime = 0f;
			m_CanUsedToken.Clear();
			int num = Math.Min(2, m_TokenIDList.Count);
			for (int i = 0; i < num; i++)
			{
				int index = UnityEngine.Random.Range(i, m_TokenIDList.Count);
				int num2 = m_TokenIDList.get_Item(index);
				m_TokenIDList.set_Item(index, m_TokenIDList.get_Item(i));
				m_TokenIDList.set_Item(i, num2);
				m_CanUsedToken.Add(num2);
			}
		}
	}
}
