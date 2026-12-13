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

	public void SetData(Transform _1, int _1, int _1, DramaOnHit _1, BattleDir? _1 = null)
	{
		if (m_isInitialized && (m_castPlayerTrm != _1 || m_projectileId != _1))
		{
			Debug.LogError("DramaSpawnProjectile SetData 投掷物参数 与原有参数不一致");
		}
		m_centerGridForSeveralAoeSkill = Grid2D.Null;
		m_isInitialized = true;
		m_castPlayerTrm = GetCasterPlayerTrm(_1, _1);
		m_projectileId = GetProjectileId(_1, _1);
		if (!m_targetPlayerTrmToDramaOnHitDic.ContainsKey(_1))
		{
			m_targetPlayerTrmToDramaOnHitDic.set_Item(_1, new List<DramaOnHit>());
		}
		if (_1 != null)
		{
			m_targetPlayerTrmToDramaOnHitDic.get_Item(_1).Add(_1);
		}
	}

	public override bool TryGet(string _1, ref bool _1)
	{
		switch (_1)
		{
		case "DisableAnim":
			_1 = m_disableAnim;
			return true;
		case "DisableDamage":
			_1 = m_disableDamage;
			return true;
		case "DisableEffect":
			_1 = m_disableEffect;
			return true;
		case "DisableDamageZero":
			_1 = m_disableDamageZero;
			return true;
		case "DisableDamageZeroFriend":
			_1 = m_disableDamageZeroFriend;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "FlyObjId":
			_1 = m_flyObjId;
			return true;
		case "HitSocketType":
			_1 = (int)m_hitSocketType;
			return true;
		case "ReadyMadeOnHitType":
			_1 = (int)m_readyMadeOnHitType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, bool _1)
	{
		switch (_1)
		{
		case "DisableAnim":
			m_disableAnim = _1;
			break;
		case "DisableDamage":
			m_disableDamage = _1;
			break;
		case "DisableEffect":
			m_disableEffect = _1;
			break;
		case "DisableDamageZero":
			m_disableDamageZero = _1;
			break;
		case "DisableDamageZeroFriend":
			m_disableDamageZeroFriend = _1;
			break;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		switch (_1)
		{
		case "FlyObjId":
			m_flyObjId = _1;
			break;
		case "HitSocketType":
			m_hitSocketType = (CharacterSocketType)_1;
			break;
		case "ReadyMadeOnHitType":
			m_readyMadeOnHitType = (DramaOnHitType)_1;
			break;
		}
		base.Set(_1, _1);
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
				Transform transform = ((sceneActor != null) ? sceneActor.transform : null);
				if (Grid2D._0024Bfb(m_centerGridForSeveralAoeSkill, Grid2D.Null))
				{
					transform = Singleton<BattleSceneGridManager>.Instance.GetGridItem(m_centerGridForSeveralAoeSkill).BattleGridDecal.GoTransform;
				}
				projectileBase.Init(configDataFlyObjetInfo, m_castPlayerTrm, transform, m_spawnOffset, m_hitSocketType, m_targetPlayerTrmToDramaOnHitDic.get_Item(item.Key), skipHitPerformance);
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

	protected override void OnTick(float _1)
	{
		if (mbCheckEnd)
		{
			return;
		}
		bool flag = true;
		foreach (ProjectileBase projectile in m_projectileList)
		{
			projectile.Tick(_1);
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

	private Transform GetCasterPlayerTrm(Transform _1, BattleDir? _1)
	{
		if (_1 == null || !_1.HasValue)
		{
			return _1;
		}
		SceneActorBase component = _1.GetComponent<SceneActorBase>();
		CharacterBoneBinder characterBoneBinder = ((component != null) ? component.BoneBinder : _1.GetComponent<CharacterBoneBinder>());
		if (characterBoneBinder == null)
		{
			return _1;
		}
		CharacterSocketType socketTypeByBufDir = GetSocketTypeByBufDir(_1.Value);
		Transform transform = characterBoneBinder._0024Jub(socketTypeByBufDir);
		if (!(transform != null))
		{
			return _1;
		}
		return transform;
	}

	private CharacterSocketType GetSocketTypeByBufDir(BattleDir _1)
	{
		return _1 switch
		{
			BattleDir.BattleDir_Right => CharacterSocketType.CharacterSocketType_Special01, 
			BattleDir.BattleDir_Left => CharacterSocketType.CharacterSocketType_Special02, 
			BattleDir.BattleDir_Down => CharacterSocketType.CharacterSocketType_Special03, 
			BattleDir.BattleDir_Up => CharacterSocketType.CharacterSocketType_Special04, 
			_ => CharacterSocketType.CharacterSocketType_None, 
		};
	}

	private int GetProjectileId(BattleDir? _1, int _1)
	{
		if (!_1.HasValue)
		{
			return _1;
		}
		ConfigDataFlyObjetInfo configDataFlyObjetInfo = ConfigDataLoader.Instance.GetConfigDataFlyObjetInfo(_1);
		if (configDataFlyObjetInfo == null || configDataFlyObjetInfo.ReplaceFlyId <= 0)
		{
			return _1;
		}
		switch (_1)
		{
		case BattleDir.BattleDir_Up:
		case BattleDir.BattleDir_Left:
			return configDataFlyObjetInfo.ReplaceFlyId;
		default:
			return _1;
		}
	}

	public void CollectBattleResources(BattleResourceCollectContext _1, BattleResourcePlan _1)
	{
		if (_1 != null)
		{
			int num = ((m_flyObjId > 0) ? m_flyObjId : m_projectileId);
			_1.AddProjectile(_1, num, BattleResourcePriority.Blocking, "DramaSpawnProjectile");
		}
	}
}
