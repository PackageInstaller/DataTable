using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneEffectManager : Singleton<BattleSceneEffectManager>
{
	private readonly Vector3 m_chainEffectOffset = new Vector3(0f, 0.1f, 0f);

	private HashSet<long> m_chainEffectInstanceId = new HashSet<long>();

	private bool m_updateChainEffect;

	private Vector3[] m_tempLineVectors = new Vector3[2];

	private Dictionary<int, List<ChainEffectInfo>> m_chainDataDict = new Dictionary<int, List<ChainEffectInfo>>();

	private readonly Dictionary<long, List<EffectInstanceInfo>> m_effectDic = new Dictionary<long, List<EffectInstanceInfo>>();

	private readonly List<long> m_unusedEffectIdList = new List<long>();

	private long m_effectInstanceId = 1000001L;

	private MapType m_currentMapType;

	protected override void Init()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionBegin, ActorMoveBegin);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnMoveSectionEnd, ActorMoveEnd);
		base.Init();
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionBegin, ActorMoveBegin);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnMoveSectionEnd, ActorMoveEnd);
		RemoveAllEffect();
		RemoveAllChinEffectData();
	}

	public void Tick()
	{
		m_unusedEffectIdList.Clear();
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				item2.Tick();
			}
			if (!m_unusedEffectIdList.Contains(item.Key) && !IsSurvival(item.Key))
			{
				m_unusedEffectIdList.Add(item.Key);
			}
		}
		foreach (long unusedEffectId in m_unusedEffectIdList)
		{
			RemoveEffect(unusedEffectId);
		}
		m_unusedEffectIdList.Clear();
		UpdateChainEffect();
	}

	public bool IsSurvival(long p1)
	{
		if (!m_effectDic.ContainsKey(p1))
		{
			return false;
		}
		if (m_effectDic.get_Item(p1) == null || m_effectDic.get_Item(p1).Count == 0)
		{
			return false;
		}
		foreach (EffectInstanceInfo item in m_effectDic.get_Item(p1))
		{
			if (item.IsSurvival())
			{
				return true;
			}
		}
		return false;
	}

	public void ShowOrHideEffect(long p1, bool p2)
	{
		if (!m_effectDic.TryGetValue(p1, out var value))
		{
			Debug.LogError($"找不到effect efxInstanceId:{p1}");
			return;
		}
		MapType currentScene = Singleton<BattleSceneManager>.Instance.GetCurBattleSceneTask().m_currentScene;
		foreach (EffectInstanceInfo item in value)
		{
			if (p2)
			{
				item.ShowOrHideEffectWithMapType(currentScene);
			}
			else
			{
				item.ShowOrHideEffect(p1: false, item.OwnerMap);
			}
		}
	}

	public long PlayEfx(EfxOptions p1)
	{
		bool flag = !string.IsNullOrEmpty(p1.EfxPath);
		bool flag2 = (flag ? Singleton<ParticleManager>.Instance._0024Jpb(p1.EfxPath) : Singleton<ParticleManager>.Instance._0024jpb(p1.EfxId));
		Transform p2 = null;
		if (!p1.OnlyLoop | flag2)
		{
			if (p1.ActorId > 0)
			{
				p2 = ((!flag) ? Singleton<ParticleManager>.Instance._0024epb(p1) : Singleton<ParticleManager>.Instance._0024Epb(p1));
			}
			else
			{
				p2 = ((!flag) ? Singleton<ParticleManager>.Instance._0024Hpb(p1) : Singleton<ParticleManager>.Instance._0024ipb(p1));
			}
		}
		MapType p3 = ((p1.MapType != MapType.E_MAIN) ? p1.MapType : MapType.E_MAIN);
		return AddEffect(p1.EffectInstanceId, p2, p1.ActorId, p3, p1.IsDistortion);
	}

	public long Play4LoopEffect(Transform p1, MapType p2 = MapType.E_MAIN, Transform p3 = null, int p4 = 0, bool p5 = false)
	{
		Transform p6 = Singleton<ParticleManager>.Instance._0024hpb(p1, Vector3.zero, p3);
		return AddEffect(p4, p6, 0, p2, p5);
	}

	public void RemoveEffect(MapType p1)
	{
		m_unusedEffectIdList.Clear();
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			if (item.Value.get_Item(0).OwnerMap == p1 && !m_unusedEffectIdList.Contains(item.Key))
			{
				m_unusedEffectIdList.Add(item.Key);
			}
		}
		foreach (long unusedEffectId in m_unusedEffectIdList)
		{
			RemoveEffect(unusedEffectId);
		}
		m_unusedEffectIdList.Clear();
	}

	public void RemoveEffect(long p1)
	{
		if (m_effectDic.ContainsKey(p1))
		{
			foreach (EffectInstanceInfo item in m_effectDic.get_Item(p1))
			{
				if (item.Effect != null && item.IsDistortion)
				{
					MonoSingleton<BattleSceneCameraManager>.Instance.DelDistortionEffect(item.Effect.gameObject);
				}
				item.Release();
			}
			m_effectDic.Remove(p1);
		}
		if (m_chainEffectInstanceId.Contains(p1))
		{
			m_chainEffectInstanceId.Remove(p1);
		}
	}

	public void RemoveAllEffect()
	{
		m_unusedEffectIdList.Clear();
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			m_unusedEffectIdList.Add(item.Key);
		}
		foreach (long unusedEffectId in m_unusedEffectIdList)
		{
			RemoveEffect(unusedEffectId);
		}
		m_effectDic.Clear();
	}

	public Transform GetEffect(long p1)
	{
		if (m_effectDic.ContainsKey(p1) && m_effectDic.get_Item(p1).Count > 0)
		{
			return m_effectDic.get_Item(p1).get_Item(0).Effect;
		}
		return null;
	}

	public void ToggleSceneEffect(MapType p1)
	{
		m_currentMapType = p1;
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				item2.ShowOrHideEffectWithMapType(p1);
			}
		}
	}

	public void ShowOrHideEffectWithActorId(int p1, bool p2, bool p3 = false)
	{
		foreach (List<EffectInstanceInfo> value in m_effectDic.Values)
		{
			foreach (EffectInstanceInfo item in value)
			{
				if (item.OwnerActorId == p1)
				{
					item.ShowOrHideEffect(p2, p3 ? item.OwnerMap : m_currentMapType);
				}
			}
		}
	}

	private long AddEffect(long p1, Transform p2, int p3, MapType p4, bool p5 = false, BattleLineData? p6 = null)
	{
		if (p1 == 0L)
		{
			p1 = GetEffectInstanceId();
		}
		if (p2 != null)
		{
			if (!m_effectDic.ContainsKey(p1))
			{
				m_effectDic.Add(p1, new List<EffectInstanceInfo>());
			}
			EffectInstanceInfo effectInstanceInfo = Singleton<ClassPoolManager>.Instance.Fetch<EffectInstanceInfo>();
			effectInstanceInfo.Initialize(p1, p2, p3, p4, p5, p6);
			m_effectDic.get_Item(p1).Add(effectInstanceInfo);
			if (p5)
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.AddDistortionEffect(p2.gameObject);
			}
			return p1;
		}
		return -1L;
	}

	private long GetEffectInstanceId()
	{
		return ++m_effectInstanceId;
	}

	public long PlayChainEffect(Transform p1, BattleLineData p2, int p3, MapType p4 = MapType.E_MAIN, Transform p5 = null, int p6 = 0)
	{
		Transform transform = Singleton<ParticleManager>.Instance._0024hpb(p1, m_chainEffectOffset, p5);
		BattleLineRender orAddComponent = transform.gameObject.GetOrAddComponent<BattleLineRender>();
		m_tempLineVectors[0] = p2.m_from;
		m_tempLineVectors[1] = p2.m_to;
		orAddComponent.SetLinePositionDirect(m_tempLineVectors);
		long num = AddEffect(p6, transform, p3, p4, p5: false, p2);
		if (num > 0 && !m_chainEffectInstanceId.Contains(num))
		{
			m_chainEffectInstanceId.Add(num);
		}
		return num;
	}

	public void UpdateChainEffectById(int p1)
	{
		if (m_chainEffectInstanceId.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				if (item2.BattleLineData.HasValue && (item2.BattleLineData.Value.m_fromId == p1 || item2.BattleLineData.Value.m_toId == p1))
				{
					GetChainEffectData(p1, item2, out var p2, out var p3, out var p4);
					if (!(p2 == null) && !(p3 == null) && !(p4 == null))
					{
						m_tempLineVectors[0] = p2.position;
						m_tempLineVectors[1] = p3.position;
						p4.SetLinePositionDirect(m_tempLineVectors);
					}
				}
			}
		}
	}

	private void GetChainEffectData(int p1, EffectInstanceInfo p2, out Transform p3, out Transform p4, out BattleLineRender p5)
	{
		p3 = null;
		p4 = null;
		p5 = null;
		if (p2.BattleLineData.HasValue && (p2.BattleLineData.Value.m_fromId == p1 || p2.BattleLineData.Value.m_toId == p1))
		{
			p5 = p2.Effect.gameObject.GetOrAddComponent<BattleLineRender>();
			if (!(p5 == null))
			{
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2.BattleLineData.Value.m_effectId);
				BattleSceneActor sceneActor = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(p2.BattleLineData.Value.m_fromId);
				p3 = sceneActor.BoneBinder._0024rUb(configDataCharacterEffectInfo.CharacterSocketType);
				SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor<SceneActorBase>(p2.BattleLineData.Value.m_toId);
				Transform transform = ((sceneActor2.BoneBinder == null) ? sceneActor2.transform : sceneActor2.BoneBinder._0024rUb(configDataCharacterEffectInfo.CharacterSocketType));
				p4 = transform;
			}
		}
	}

	private void ActorMoveBegin(int p1)
	{
		if (m_chainEffectInstanceId.Count == 0)
		{
			return;
		}
		m_updateChainEffect = true;
		if (!m_chainDataDict.TryGetValue(p1, out var value))
		{
			value = new List<ChainEffectInfo>();
			m_chainDataDict.Add(p1, value);
		}
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				if (item2.BattleLineData.HasValue && (item2.BattleLineData.Value.m_fromId == p1 || item2.BattleLineData.Value.m_toId == p1))
				{
					GetChainEffectData(p1, item2, out var p2, out var p3, out var p4);
					ChainEffectInfo chainEffectInfo = Singleton<ClassPoolManager>.Instance.Fetch<ChainEffectInfo>();
					chainEffectInfo.Initialize(p1, p2, p3, p4);
					value.Add(chainEffectInfo);
				}
			}
		}
	}

	private void ActorMoveEnd(int p1)
	{
		m_updateChainEffect = false;
		RemoveChainEffectData(p1);
	}

	private void RemoveAllChinEffectData()
	{
		foreach (KeyValuePair<int, List<ChainEffectInfo>> item in m_chainDataDict)
		{
			RemoveChainEffectData(item.Key);
		}
		m_chainEffectInstanceId.Clear();
	}

	private void RemoveChainEffectData(int p1)
	{
		if (!m_chainDataDict.ContainsKey(p1))
		{
			return;
		}
		List<ChainEffectInfo> list = m_chainDataDict.get_Item(p1);
		foreach (ChainEffectInfo item in list)
		{
			item.Release();
		}
		list.Clear();
	}

	private void UpdateChainEffect()
	{
		if (!m_updateChainEffect)
		{
			return;
		}
		foreach (KeyValuePair<int, List<ChainEffectInfo>> item in m_chainDataDict)
		{
			foreach (ChainEffectInfo item2 in item.Value)
			{
				if (item2.IsValid())
				{
					BattleLineRender lineRender = item2.LineRender;
					Vector3 position = item2.FromTrans.position;
					Vector3 position2 = item2.ToTrans.position;
					m_tempLineVectors[0] = position;
					m_tempLineVectors[1] = position2;
					lineRender.SetLinePositionDirect(m_tempLineVectors);
				}
			}
		}
	}
}
