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
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnMoveSectionBegin, ActorMoveBegin);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnMoveSectionEnd, ActorMoveEnd);
		base.Init();
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnMoveSectionBegin, ActorMoveBegin);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnMoveSectionEnd, ActorMoveEnd);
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

	public bool IsSurvival(long _1)
	{
		if (!m_effectDic.ContainsKey(_1))
		{
			return false;
		}
		if (m_effectDic.get_Item(_1) == null || m_effectDic.get_Item(_1).Count == 0)
		{
			return false;
		}
		foreach (EffectInstanceInfo item in m_effectDic.get_Item(_1))
		{
			if (item.IsSurvival())
			{
				return true;
			}
		}
		return false;
	}

	public void ShowOrHideEffect(long _1, bool _1)
	{
		if (!m_effectDic.TryGetValue(_1, out var value))
		{
			Debug.LogError($"找不到effect efxInstanceId:{_1}");
			return;
		}
		MapType currentScene = Singleton<BattleSceneManager>.Instance.GetCurBattleSceneTask().m_currentScene;
		foreach (EffectInstanceInfo item in value)
		{
			if (_1)
			{
				item.ShowOrHideEffectWithMapType(currentScene);
			}
			else
			{
				item.ShowOrHideEffect(_1: false, item.OwnerMap);
			}
		}
	}

	public long PlayEfx(EfxOptions _1)
	{
		bool flag = !string.IsNullOrEmpty(_1.EfxPath);
		bool flag2 = (flag ? Singleton<ParticleManager>.Instance._0024DOb(_1.EfxPath) : Singleton<ParticleManager>.Instance._0024dOb(_1.EfxId));
		Transform transform = null;
		if (!_1.OnlyLoop | flag2)
		{
			if (_1.ActorId > 0)
			{
				transform = ((!flag) ? Singleton<ParticleManager>.Instance._0024yob(_1) : Singleton<ParticleManager>.Instance._0024Yob(_1));
			}
			else
			{
				transform = ((!flag) ? Singleton<ParticleManager>.Instance._0024BOb(_1) : Singleton<ParticleManager>.Instance._0024cOb(_1));
			}
		}
		MapType mapType = ((_1.MapType != MapType.E_MAIN) ? _1.MapType : MapType.E_MAIN);
		return AddEffect(_1.EffectInstanceId, transform, _1.ActorId, mapType, _1.IsDistortion);
	}

	public long Play4LoopEffect(Transform _1, MapType _1 = MapType.E_MAIN, Transform _1 = null, int _1 = 0, bool _1 = false)
	{
		Transform transform = Singleton<ParticleManager>.Instance._0024bOb(_1, Vector3.zero, _1);
		return AddEffect(_1, transform, 0, _1, _1);
	}

	public void RemoveEffect(MapType _1)
	{
		m_unusedEffectIdList.Clear();
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			if (item.Value.get_Item(0).OwnerMap == _1 && !m_unusedEffectIdList.Contains(item.Key))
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

	public void RemoveEffect(long _1)
	{
		if (m_effectDic.ContainsKey(_1))
		{
			foreach (EffectInstanceInfo item in m_effectDic.get_Item(_1))
			{
				if (item.Effect != null && item.IsDistortion)
				{
					MonoSingleton<BattleSceneCameraManager>.Instance.DelDistortionEffect(item.Effect.gameObject);
				}
				item.Release();
			}
			m_effectDic.Remove(_1);
		}
		if (m_chainEffectInstanceId.Contains(_1))
		{
			m_chainEffectInstanceId.Remove(_1);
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

	public Transform GetEffect(long _1)
	{
		if (m_effectDic.ContainsKey(_1) && m_effectDic.get_Item(_1).Count > 0)
		{
			return m_effectDic.get_Item(_1).get_Item(0).Effect;
		}
		return null;
	}

	public void ToggleSceneEffect(MapType _1)
	{
		m_currentMapType = _1;
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				item2.ShowOrHideEffectWithMapType(_1);
			}
		}
	}

	public void ShowOrHideEffectWithActorId(int _1, bool _1, bool _1 = false)
	{
		foreach (List<EffectInstanceInfo> value in m_effectDic.Values)
		{
			foreach (EffectInstanceInfo item in value)
			{
				if (item.OwnerActorId == _1)
				{
					item.ShowOrHideEffect(_1, _1 ? item.OwnerMap : m_currentMapType);
				}
			}
		}
	}

	private long AddEffect(long _1, Transform _1, int _1, MapType _1, bool _1 = false, BattleLineData? _1 = null)
	{
		if (_1 == 0L)
		{
			_1 = GetEffectInstanceId();
		}
		if (_1 != null)
		{
			if (!m_effectDic.ContainsKey(_1))
			{
				m_effectDic.Add(_1, new List<EffectInstanceInfo>());
			}
			EffectInstanceInfo effectInstanceInfo = Singleton<ClassPoolManager>.Instance.Fetch<EffectInstanceInfo>();
			effectInstanceInfo.Initialize(_1, _1, _1, _1, _1, _1);
			m_effectDic.get_Item(_1).Add(effectInstanceInfo);
			if (_1)
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.AddDistortionEffect(_1.gameObject);
			}
			return _1;
		}
		return -1L;
	}

	private long GetEffectInstanceId()
	{
		return ++m_effectInstanceId;
	}

	public long PlayChainEffect(Transform _1, BattleLineData _1, int _1, MapType _1 = MapType.E_MAIN, Transform _1 = null, int _1 = 0)
	{
		Transform transform = Singleton<ParticleManager>.Instance._0024bOb(_1, m_chainEffectOffset, _1);
		BattleLineRender orAddComponent = transform.gameObject.GetOrAddComponent<BattleLineRender>();
		m_tempLineVectors[0] = _1.m_from;
		m_tempLineVectors[1] = _1.m_to;
		orAddComponent.SetLinePositionDirect(m_tempLineVectors);
		long num = AddEffect(_1, transform, _1, _1, _1: false, _1);
		if (num > 0 && !m_chainEffectInstanceId.Contains(num))
		{
			m_chainEffectInstanceId.Add(num);
		}
		return num;
	}

	public void UpdateChainEffectById(int _1)
	{
		if (m_chainEffectInstanceId.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				if (item2.BattleLineData.HasValue && (item2.BattleLineData.Value.m_fromId == _1 || item2.BattleLineData.Value.m_toId == _1))
				{
					GetChainEffectData(_1, item2, out var _2, out var _3, out var _4);
					if (!(_2 == null) && !(_3 == null) && !(_4 == null))
					{
						m_tempLineVectors[0] = _2.position;
						m_tempLineVectors[1] = _3.position;
						_4.SetLinePositionDirect(m_tempLineVectors);
					}
				}
			}
		}
	}

	private void GetChainEffectData(int _1, EffectInstanceInfo _1, out Transform _1, out Transform _1, out BattleLineRender _1)
	{
		_1 = null;
		_1 = null;
		_1 = null;
		if (_1.BattleLineData.HasValue && (_1.BattleLineData.Value.m_fromId == _1 || _1.BattleLineData.Value.m_toId == _1))
		{
			_1 = _1.Effect.gameObject.GetOrAddComponent<BattleLineRender>();
			if (!(_1 == null))
			{
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1.BattleLineData.Value.m_effectId);
				BattleSceneActor sceneActor = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(_1.BattleLineData.Value.m_fromId);
				_1 = sceneActor.BoneBinder._0024Jub(configDataCharacterEffectInfo.CharacterSocketType);
				SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor<SceneActorBase>(_1.BattleLineData.Value.m_toId);
				Transform transform = ((sceneActor2.BoneBinder == null) ? sceneActor2.transform : sceneActor2.BoneBinder._0024Jub(configDataCharacterEffectInfo.CharacterSocketType));
				_1 = transform;
			}
		}
	}

	private void ActorMoveBegin(int _1)
	{
		if (m_chainEffectInstanceId.Count == 0)
		{
			return;
		}
		m_updateChainEffect = true;
		if (!m_chainDataDict.TryGetValue(_1, out var value))
		{
			value = new List<ChainEffectInfo>();
			m_chainDataDict.Add(_1, value);
		}
		foreach (KeyValuePair<long, List<EffectInstanceInfo>> item in m_effectDic)
		{
			foreach (EffectInstanceInfo item2 in item.Value)
			{
				if (item2.BattleLineData.HasValue && (item2.BattleLineData.Value.m_fromId == _1 || item2.BattleLineData.Value.m_toId == _1))
				{
					GetChainEffectData(_1, item2, out var _2, out var _3, out var _4);
					ChainEffectInfo chainEffectInfo = Singleton<ClassPoolManager>.Instance.Fetch<ChainEffectInfo>();
					chainEffectInfo.Initialize(_1, _2, _3, _4);
					value.Add(chainEffectInfo);
				}
			}
		}
	}

	private void ActorMoveEnd(int _1)
	{
		m_updateChainEffect = false;
		RemoveChainEffectData(_1);
	}

	private void RemoveAllChinEffectData()
	{
		foreach (KeyValuePair<int, List<ChainEffectInfo>> item in m_chainDataDict)
		{
			RemoveChainEffectData(item.Key);
		}
		m_chainEffectInstanceId.Clear();
	}

	private void RemoveChainEffectData(int _1)
	{
		if (!m_chainDataDict.ContainsKey(_1))
		{
			return;
		}
		List<ChainEffectInfo> list = m_chainDataDict.get_Item(_1);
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
