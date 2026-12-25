using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSpawnProjectile : DramaBase, IBattleResourceProvider
{
	[HideInInspector]
	public Grid2D m_centerGridForSeveralAoeSkill;

	private Dictionary<int, List<DramaOnHit>> m_targetPlayerTrmToDramaOnHitDic = new Dictionary<int, List<DramaOnHit>>();

	private Transform m_castPlayerTrm;

	private List<ProjectileBase> m_projectileList = new List<ProjectileBase>();

	private int m_projectileId;

	public CharacterSocketType m_hitSocketType;

	public Vector3 m_spawnOffset;

	public DramaOnHitType m_readyMadeOnHitType;

	public int m_flyObjId;

	public bool m_disableEffect;

	public bool m_disableDamage;

	public bool m_disableAnim;

	public bool m_disableDamageZero;

	public bool m_disableDamageZeroFriend;

	public bool skipHitPerformance;

	private bool m_isInitialized;

	public void SetData(Transform p1, int p2, int p3, DramaOnHit p4, BattleDir? p5 = null)
	{
		if (m_isInitialized && (m_castPlayerTrm != p1 || m_projectileId != p3))
		{
			Debug.LogError("DramaSpawnProjectile SetData 投掷物参数 与原有参数不一致");
		}
		m_centerGridForSeveralAoeSkill = Grid2D.Null;
		m_isInitialized = true;
		m_castPlayerTrm = GetCasterPlayerTrm(p1, p5);
		m_projectileId = GetProjectileId(p5, p3);
		if (!m_targetPlayerTrmToDramaOnHitDic.ContainsKey(p2))
		{
			m_targetPlayerTrmToDramaOnHitDic.set_Item(p2, new List<DramaOnHit>());
		}
		if (p4 != null)
		{
			m_targetPlayerTrmToDramaOnHitDic.get_Item(p2).Add(p4);
		}
	}

	public override bool TryGet(string p1, ref bool p2)
	{
		switch (p1)
		{
		case "DisableAnim":
			p2 = m_disableAnim;
			return true;
		case "DisableDamage":
			p2 = m_disableDamage;
			return true;
		case "DisableEffect":
			p2 = m_disableEffect;
			return true;
		case "DisableDamageZero":
			p2 = m_disableDamageZero;
			return true;
		case "DisableDamageZeroFriend":
			p2 = m_disableDamageZeroFriend;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override bool TryGet(string p1, ref int p2)
	{
		switch (p1)
		{
		case "FlyObjId":
			p2 = m_flyObjId;
			return true;
		case "HitSocketType":
			p2 = (int)m_hitSocketType;
			return true;
		case "ReadyMadeOnHitType":
			p2 = (int)m_readyMadeOnHitType;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, bool p2)
	{
		switch (p1)
		{
		case "DisableAnim":
			m_disableAnim = p2;
			break;
		case "DisableDamage":
			m_disableDamage = p2;
			break;
		case "DisableEffect":
			m_disableEffect = p2;
			break;
		case "DisableDamageZero":
			m_disableDamageZero = p2;
			break;
		case "DisableDamageZeroFriend":
			m_disableDamageZeroFriend = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, int p2)
	{
		switch (p1)
		{
		case "FlyObjId":
			m_flyObjId = p2;
			break;
		case "HitSocketType":
			m_hitSocketType = (CharacterSocketType)p2;
			break;
		case "ReadyMadeOnHitType":
			m_readyMadeOnHitType = (DramaOnHitType)p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("HitSocketType", ref m_hitSocketType);
		TryGet("SpawnOffset", ref m_spawnOffset);
		TryGet("ReadyMadeOnHitType", ref m_readyMadeOnHitType);
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		if (m_isInitialized)
		{
			m_projectileList.Clear();
			foreach (KeyValuePair<int, List<DramaOnHit>> item in m_targetPlayerTrmToDramaOnHitDic)
			{
				ConfigDataFlyObjetInfo configDataFlyObjetInfo = ConfigDataLoader.Instance.GetConfigDataFlyObjetInfo((m_flyObjId > 0) ? m_flyObjId : m_projectileId);
				ProjectileBase projectileBase = ProjectileBase.SpawnProjectile(configDataFlyObjetInfo?.TrajectoryType ?? TrajectoryType.TrajectoryType_Unknow);
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item.Key);
				Transform p = ((sceneActor != null) ? sceneActor.transform : null);
				if (Grid2D._0024HFb(m_centerGridForSeveralAoeSkill, Grid2D.Null))
				{
					p = Singleton<BattleSceneGridManager>.Instance.GetGridItem(m_centerGridForSeveralAoeSkill).BattleGridDecal.GoTransform;
				}
				projectileBase.Init(configDataFlyObjetInfo, m_castPlayerTrm, p, m_spawnOffset, m_hitSocketType, m_targetPlayerTrmToDramaOnHitDic.get_Item(item.Key), skipHitPerformance);
				bool flag = true;
				if (item.Value.Count > 0)
				{
					flag = item.Value.GetValueSafely(0).m_disableEffect;
				}
				projectileBase.Start(!flag);
				m_projectileList.Add(projectileBase);
			}
		}
		else
		{
			mbCheckEnd = true;
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		if (mbCheckEnd)
		{
			return;
		}
		bool flag = true;
		foreach (ProjectileBase projectile in m_projectileList)
		{
			projectile.Tick(p1);
			if (!projectile.IsEnd)
			{
				flag = false;
			}
		}
		if (flag)
		{
			mbCheckEnd = true;
		}
	}

	private Transform GetCasterPlayerTrm(Transform p1, BattleDir? p2)
	{
		if (p1 == null || !p2.HasValue)
		{
			return p1;
		}
		SceneActorBase component = p1.GetComponent<SceneActorBase>();
		CharacterBoneBinder characterBoneBinder = ((component != null) ? component.BoneBinder : p1.GetComponent<CharacterBoneBinder>());
		if (characterBoneBinder == null)
		{
			return p1;
		}
		CharacterSocketType socketTypeByBufDir = GetSocketTypeByBufDir(p2.Value);
		Transform transform = characterBoneBinder._0024rUb(socketTypeByBufDir);
		if (!(transform != null))
		{
			return p1;
		}
		return transform;
	}

	private CharacterSocketType GetSocketTypeByBufDir(BattleDir p1)
	{
		return p1 switch
		{
			BattleDir.BattleDir_Right => CharacterSocketType.CharacterSocketType_Special01, 
			BattleDir.BattleDir_Left => CharacterSocketType.CharacterSocketType_Special02, 
			BattleDir.BattleDir_Down => CharacterSocketType.CharacterSocketType_Special03, 
			BattleDir.BattleDir_Up => CharacterSocketType.CharacterSocketType_Special04, 
			_ => CharacterSocketType.CharacterSocketType_None, 
		};
	}

	private int GetProjectileId(BattleDir? p1, int p2)
	{
		if (!p1.HasValue)
		{
			return p2;
		}
		ConfigDataFlyObjetInfo configDataFlyObjetInfo = ConfigDataLoader.Instance.GetConfigDataFlyObjetInfo(p2);
		if (configDataFlyObjetInfo == null || configDataFlyObjetInfo.ReplaceFlyId <= 0)
		{
			return p2;
		}
		switch (p1)
		{
		case BattleDir.BattleDir_Up:
		case BattleDir.BattleDir_Left:
			return configDataFlyObjetInfo.ReplaceFlyId;
		default:
			return p2;
		}
	}

	public void CollectBattleResources(BattleResourceCollectContext p1, BattleResourcePlan p2)
	{
		if (p1 != null)
		{
			int p3 = ((m_flyObjId > 0) ? m_flyObjId : m_projectileId);
			p1.AddProjectile(p2, p3, BattleResourcePriority.Blocking, "DramaSpawnProjectile");
		}
	}
}
