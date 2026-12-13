using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattlePredictManager : Singleton<BattlePredictManager>
{
	internal class PredictNode
	{
		public SkillPredictInfo m_skillPredictInfo;

		public List<Transform> m_predictShow;

		public long m_effectInstanceId;

		public void Show(bool _1)
		{
			foreach (Transform item in m_predictShow)
			{
				item.SetActiveSafely(_1);
			}
		}

		public void Clear()
		{
			for (int i = 0; i < m_predictShow.Count; i++)
			{
				Singleton<ParticleManager>.Instance._0024zob(m_predictShow.get_Item(i));
			}
			m_predictShow.Clear();
		}

		public PredictNode(List<Transform> _1, SkillPredictInfo _1, long _1)
		{
			m_predictShow = _1;
			m_skillPredictInfo = _1;
			m_effectInstanceId = _1;
		}
	}

	private readonly List<long> m_tempRemovePredictIDs = new List<long>();

	private readonly Dictionary<long, PredictNode> m_predictInfoMap = new Dictionary<long, PredictNode>();

	private readonly Dictionary<int, List<Transform>> m_sceneActorGuardInfoMap = new Dictionary<int, List<Transform>>();

	private Transform m_effectParent;

	protected override void Init()
	{
		m_effectParent = Singleton<BattleSceneManager>.Instance.SceneEffectRoot.transform;
	}

	protected override void UnInit()
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			item.Value.Clear();
		}
		m_predictInfoMap.Clear();
		m_effectParent = null;
	}

	public bool CheckIsPredictSkill(int _1, int _1, ref Grid2D _1)
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (item.Value.m_skillPredictInfo.m_srcActorId != _1 || item.Value.m_skillPredictInfo.m_predictedSkillId != _1)
			{
				continue;
			}
			if (item.Value.m_skillPredictInfo.m_lockedLocation.HasValue)
			{
				_1 = item.Value.m_skillPredictInfo.m_lockedLocation.Value;
				return true;
			}
			if (item.Value.m_skillPredictInfo.m_lockedActorId.HasValue)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item.Value.m_skillPredictInfo.m_lockedActorId.Value);
				if (actor == null)
				{
					return false;
				}
				_1 = actor.RawLocation;
				return true;
			}
		}
		return false;
	}

	public void AddPredictEffect(SkillPredictInfo _1, int _1, int _1)
	{
		if (IsValid(_1.m_id))
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1.m_predictedSkillId);
			int efxId = ((configDataSkillInfo == null || configDataSkillInfo.SkillFlag != 4256) ? ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SkillPredictLockActorEffect) : ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SkillPredictLockActorRangeEffect));
			List<Transform> list = new List<Transform>();
			long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = efxId,
				ActorId = _1,
				Offset = Vector3.zero,
				AddActorContainer = true
			});
			Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(num);
			list.Add(effect);
			if (_1 > 0)
			{
				long num2 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = efxId,
					ActorId = _1,
					Offset = Vector3.zero,
					AddActorContainer = true
				});
				Transform effect2 = Singleton<BattleSceneEffectManager>.Instance.GetEffect(num2);
				list.Add(effect2);
			}
			PredictNode value = new PredictNode(list, _1, num);
			m_predictInfoMap.set_Item(_1.m_id, value);
		}
	}

	public void AddPredictEffect(SkillPredictInfo _1, List<Grid2D> _1)
	{
		if (!Singleton<BattleSceneManager>.HasInstance || Singleton<BattleSceneManager>.Instance.BattleMapInfo == null)
		{
			Debug.LogError("[Error] 添加技能预警锁定格子时，游戏场景尚未加载！！");
		}
		else
		{
			if (!IsValid(_1.m_id))
			{
				return;
			}
			List<Transform> list = new List<Transform>();
			int efxId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SkillPredictGridEffect);
			Vector3 vector = new Vector3(0f, 0.1f, 0f);
			foreach (Grid2D item2 in _1)
			{
				Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(item2);
				Transform item = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
				{
					EfxId = efxId,
					Offset = posFollowGrid2D + vector,
					Parent = m_effectParent
				});
				list.Add(item);
			}
			PredictNode value = new PredictNode(list, _1, -1L);
			m_predictInfoMap.set_Item(_1.m_id, value);
		}
	}

	public void RemovePredictEffectByActor(int _1)
	{
		m_tempRemovePredictIDs.Clear();
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (item.Value.m_skillPredictInfo.m_srcActorId == _1 || item.Value.m_skillPredictInfo.m_lockedActorId == _1 || item.Value.m_skillPredictInfo.m_lockedActorId2 == _1)
			{
				m_tempRemovePredictIDs.Add(item.Key);
			}
		}
		foreach (long tempRemovePredictID in m_tempRemovePredictIDs)
		{
			RemovePredictEffect(tempRemovePredictID);
		}
	}

	public void RemovePredictEffect(long _1)
	{
		if (m_predictInfoMap.ContainsKey(_1))
		{
			PredictNode predictNode = m_predictInfoMap.get_Item(_1);
			predictNode.Clear();
			m_predictInfoMap.Remove(_1);
			if (predictNode.m_effectInstanceId >= 0 && Singleton<BattleSceneEffectManager>.HasInstance)
			{
				Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(predictNode.m_effectInstanceId);
			}
		}
	}

	public void ShowOrHidePredictGridEffect(bool _1)
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (!item.Value.m_skillPredictInfo.m_lockedActorId.HasValue)
			{
				item.Value.Show(_1);
			}
		}
		ShowOrHideSceneActorGuardRangeEffect1(_1);
	}

	public void ShowOrHidePredictLockActorEffect(bool _1)
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (item.Value.m_skillPredictInfo.m_lockedActorId.HasValue)
			{
				item.Value.Show(_1);
			}
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			RemovePredictEffect(item.Key);
		}
		m_predictInfoMap.Clear();
		foreach (KeyValuePair<int, List<Transform>> item2 in m_sceneActorGuardInfoMap)
		{
			item2.Value.ForEach((Transform transform) =>
			{
				Singleton<ParticleManager>.Instance._0024zob(transform);
			});
			item2.Value.Clear();
		}
		m_sceneActorGuardInfoMap.Clear();
	}

	private void ShowOrHideSceneActorGuardRangeEffect(bool _1)
	{
		List<int> list = new List<int>();
		foreach (BattleActorInfo item2 in BattleActorInfoManager.Instance.GetAllActor())
		{
			int actorId = item2.ActorId;
			if (item2.BattleActor._0024xi().HasValue)
			{
				list.Add(actorId);
			}
			else if (m_sceneActorGuardInfoMap.ContainsKey(actorId))
			{
				m_sceneActorGuardInfoMap.get_Item(actorId).ForEach((Transform transform) =>
				{
					Singleton<ParticleManager>.Instance._0024zob(transform);
				});
				m_sceneActorGuardInfoMap.get_Item(actorId).Clear();
				m_sceneActorGuardInfoMap.Remove(actorId);
			}
		}
		foreach (int item3 in list)
		{
			if (!m_sceneActorGuardInfoMap.ContainsKey(item3))
			{
				m_sceneActorGuardInfoMap.set_Item(item3, new List<Transform>());
				List<BattleGrid> list2 = BattleActorInfoManager.Instance.GetActor(item3).BattleActor._0024Xi();
				int efxId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SkillPredictGridEffect);
				foreach (BattleGrid item4 in list2)
				{
					Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(item4._0024dH());
					Transform item = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
					{
						EfxId = efxId,
						Offset = posFollowGrid2D,
						Parent = m_effectParent
					});
					m_sceneActorGuardInfoMap.get_Item(item3).Add(item);
				}
			}
			m_sceneActorGuardInfoMap.get_Item(item3).ForEach((Transform transform) =>
			{
				transform.SetActiveSafely(_1);
			});
		}
	}

	private void ShowOrHideSceneActorGuardRangeEffect1(bool _1)
	{
		foreach (KeyValuePair<int, List<Transform>> item2 in m_sceneActorGuardInfoMap)
		{
			item2.Value.ForEach((Transform transform) =>
			{
				Singleton<ParticleManager>.Instance._0024zob(transform);
			});
			item2.Value.Clear();
		}
		m_sceneActorGuardInfoMap.Clear();
		if (!_1)
		{
			return;
		}
		foreach (BattleActorInfo item3 in BattleActorInfoManager.Instance.GetAllActor())
		{
			int actorId = item3.ActorId;
			if (!item3.BattleActor._0024xi().HasValue)
			{
				continue;
			}
			m_sceneActorGuardInfoMap.set_Item(actorId, new List<Transform>());
			List<BattleGrid> list = item3.BattleActor._0024Xi();
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterShowInfo(item3.CharacterShowId);
			bool flag = TeamUtility.IsFriendTeamActorId(actorId);
			int num = configDataCharacterShowInfo.SkillPredictGridEffectFriend;
			if (num <= 0)
			{
				num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CardSkillPredictGridEffectFriend);
			}
			int num2 = configDataCharacterShowInfo.SkillPredictGridEffectEnemy;
			if (num2 <= 0)
			{
				num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CardSkillPredictGridEffectEnemy);
			}
			int efxId = (flag ? num : num2);
			foreach (BattleGrid item4 in list)
			{
				Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(item4._0024dH());
				Transform item = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
				{
					EfxId = efxId,
					Offset = posFollowGrid2D,
					Parent = m_effectParent
				});
				m_sceneActorGuardInfoMap.get_Item(actorId).Add(item);
			}
			m_sceneActorGuardInfoMap.get_Item(actorId).ForEach((Transform transform) =>
			{
				transform.SetActiveSafely(_1: true);
			});
		}
	}

	private bool IsValid(long _1)
	{
		if (m_predictInfoMap.ContainsKey(_1))
		{
			Debug.LogError($"[Error] skill predict id {_1} has exist");
			return false;
		}
		return true;
	}
}
