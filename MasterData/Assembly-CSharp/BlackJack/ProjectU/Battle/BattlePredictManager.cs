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

		public void Show(bool p1)
		{
			foreach (Transform item in m_predictShow)
			{
				item.SetActiveSafely(p1);
			}
		}

		public void Clear()
		{
			for (int i = 0; i < m_predictShow.Count; i++)
			{
				Singleton<ParticleManager>.Instance._0024Ipb(m_predictShow.get_Item(i));
			}
			m_predictShow.Clear();
		}

		public PredictNode(List<Transform> p1, SkillPredictInfo p2, long p3)
		{
			m_predictShow = p1;
			m_skillPredictInfo = p2;
			m_effectInstanceId = p3;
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

	public bool CheckIsPredictSkill(int p1, int p2, ref Grid2D p3)
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (item.Value.m_skillPredictInfo.m_srcActorId != p1 || item.Value.m_skillPredictInfo.m_predictedSkillId != p2)
			{
				continue;
			}
			if (item.Value.m_skillPredictInfo.m_lockedLocation.HasValue)
			{
				p3 = item.Value.m_skillPredictInfo.m_lockedLocation.Value;
				return true;
			}
			if (item.Value.m_skillPredictInfo.m_lockedActorId.HasValue)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item.Value.m_skillPredictInfo.m_lockedActorId.Value);
				if (actor == null)
				{
					return false;
				}
				p3 = actor.RawLocation;
				return true;
			}
		}
		return false;
	}

	public void AddPredictEffect(SkillPredictInfo p1, int p2, int p3)
	{
		if (IsValid(p1.m_id))
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1.m_predictedSkillId);
			int efxId = ((configDataSkillInfo == null || configDataSkillInfo.SkillFlag != 4256) ? ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SkillPredictLockActorEffect) : ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SkillPredictLockActorRangeEffect));
			List<Transform> list = new List<Transform>();
			long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = efxId,
				ActorId = p2,
				Offset = Vector3.zero,
				AddActorContainer = true
			});
			Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(num);
			list.Add(effect);
			if (p3 > 0)
			{
				long p4 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = efxId,
					ActorId = p3,
					Offset = Vector3.zero,
					AddActorContainer = true
				});
				Transform effect2 = Singleton<BattleSceneEffectManager>.Instance.GetEffect(p4);
				list.Add(effect2);
			}
			PredictNode value = new PredictNode(list, p1, num);
			m_predictInfoMap.set_Item(p1.m_id, value);
		}
	}

	public void AddPredictEffect(SkillPredictInfo p1, List<Grid2D> p2)
	{
		if (!Singleton<BattleSceneManager>.HasInstance || Singleton<BattleSceneManager>.Instance.BattleMapInfo == null)
		{
			Debug.LogError("[Error] 添加技能预警锁定格子时，游戏场景尚未加载！！");
		}
		else
		{
			if (!IsValid(p1.m_id))
			{
				return;
			}
			List<Transform> list = new List<Transform>();
			int efxId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SkillPredictGridEffect);
			Vector3 vector = new Vector3(0f, 0.1f, 0f);
			foreach (Grid2D item2 in p2)
			{
				Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(item2);
				Transform item = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
				{
					EfxId = efxId,
					Offset = posFollowGrid2D + vector,
					Parent = m_effectParent
				});
				list.Add(item);
			}
			PredictNode value = new PredictNode(list, p1, -1L);
			m_predictInfoMap.set_Item(p1.m_id, value);
		}
	}

	public void RemovePredictEffectByActor(int p1)
	{
		m_tempRemovePredictIDs.Clear();
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (item.Value.m_skillPredictInfo.m_srcActorId == p1 || item.Value.m_skillPredictInfo.m_lockedActorId == p1 || item.Value.m_skillPredictInfo.m_lockedActorId2 == p1)
			{
				m_tempRemovePredictIDs.Add(item.Key);
			}
		}
		foreach (long tempRemovePredictID in m_tempRemovePredictIDs)
		{
			RemovePredictEffect(tempRemovePredictID);
		}
	}

	public void RemovePredictEffect(long p1)
	{
		if (m_predictInfoMap.ContainsKey(p1))
		{
			PredictNode predictNode = m_predictInfoMap.get_Item(p1);
			predictNode.Clear();
			m_predictInfoMap.Remove(p1);
			if (predictNode.m_effectInstanceId >= 0 && Singleton<BattleSceneEffectManager>.HasInstance)
			{
				Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(predictNode.m_effectInstanceId);
			}
		}
	}

	public void ShowOrHidePredictGridEffect(bool p1)
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (!item.Value.m_skillPredictInfo.m_lockedActorId.HasValue)
			{
				item.Value.Show(p1);
			}
		}
		ShowOrHideSceneActorGuardRangeEffect1(p1);
	}

	public void ShowOrHidePredictLockActorEffect(bool p1)
	{
		foreach (KeyValuePair<long, PredictNode> item in m_predictInfoMap)
		{
			if (item.Value.m_skillPredictInfo.m_lockedActorId.HasValue)
			{
				item.Value.Show(p1);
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
			item2.Value.ForEach((Transform p1) =>
			{
				Singleton<ParticleManager>.Instance._0024Ipb(p1);
			});
			item2.Value.Clear();
		}
		m_sceneActorGuardInfoMap.Clear();
	}

	private void ShowOrHideSceneActorGuardRangeEffect(bool p1)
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
				m_sceneActorGuardInfoMap.get_Item(actorId).ForEach((Transform p2) =>
				{
					Singleton<ParticleManager>.Instance._0024Ipb(p2);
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
				int efxId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SkillPredictGridEffect);
				foreach (BattleGrid item4 in list2)
				{
					Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(item4._0024DH());
					Transform item = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
					{
						EfxId = efxId,
						Offset = posFollowGrid2D,
						Parent = m_effectParent
					});
					m_sceneActorGuardInfoMap.get_Item(item3).Add(item);
				}
			}
			m_sceneActorGuardInfoMap.get_Item(item3).ForEach((Transform p2) =>
			{
				p2.SetActiveSafely(p1);
			});
		}
	}

	private void ShowOrHideSceneActorGuardRangeEffect1(bool p1)
	{
		foreach (KeyValuePair<int, List<Transform>> item2 in m_sceneActorGuardInfoMap)
		{
			item2.Value.ForEach((Transform p2) =>
			{
				Singleton<ParticleManager>.Instance._0024Ipb(p2);
			});
			item2.Value.Clear();
		}
		m_sceneActorGuardInfoMap.Clear();
		if (!p1)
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
				num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CardSkillPredictGridEffectFriend);
			}
			int num2 = configDataCharacterShowInfo.SkillPredictGridEffectEnemy;
			if (num2 <= 0)
			{
				num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CardSkillPredictGridEffectEnemy);
			}
			int efxId = (flag ? num : num2);
			foreach (BattleGrid item4 in list)
			{
				Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(item4._0024DH());
				Transform item = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
				{
					EfxId = efxId,
					Offset = posFollowGrid2D,
					Parent = m_effectParent
				});
				m_sceneActorGuardInfoMap.get_Item(actorId).Add(item);
			}
			m_sceneActorGuardInfoMap.get_Item(actorId).ForEach((Transform p2) =>
			{
				p2.SetActiveSafely(p2: true);
			});
		}
	}

	private bool IsValid(long p1)
	{
		if (m_predictInfoMap.ContainsKey(p1))
		{
			Debug.LogError($"[Error] skill predict id {p1} has exist");
			return false;
		}
		return true;
	}
}
