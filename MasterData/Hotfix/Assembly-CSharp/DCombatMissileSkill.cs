using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class DCombatMissileSkill : DCombatBulletSkill
{
	public int count;

	public int randomCount;

	public AssetPath[] bulletPath;

	public float[] delay;

	public int[] IDs;

	public float[] flySpeed;

	public string[] bulletAlias;

	public bool makeOnTerm;

	public bool makeOnLifeTimeDestroy;

	public bool MakeRotationUp;

	public bool TimeSpawn_enable;

	public float TimeSpawn_interval;

	public int TimeSpawn_bulletType;

	public bool TimeSpawn_Immi;

	public AssetPath[] TimeSpawn_bullet;

	public int[] TimeSpawn_bulletId;

	public bool TimeSpawn_random;

	public bool randomBulletSpawn;

	public bool notRandomMarker;

	private List<WorldMarker> _markers;

	private List<WorldOffsetMarker> _offsetMarkers;

	private bool[] _subBullets;

	private bool _terminated;

	private float[] initDelay;

	private float _timeSpawnLastTime;

	private int _timeSpawnCounter;

	private SubBulletShareInfo _shareInfo;

	private List<int> _usedRandomInex = new List<int>();

	private List<int> _usedRandomBulletInex = new List<int>();

	private int _offsetMarkersCounter;

	private List<int> _curIndexes = new List<int>();

	public override void Init()
	{
		base.Init();
		_markers = new List<WorldMarker>(GetComponentsInChildren<WorldMarker>(includeInactive: true));
		_offsetMarkers = new List<WorldOffsetMarker>(GetComponentsInChildren<WorldOffsetMarker>(includeInactive: true));
		_subBullets = new bool[delay.Length];
		_terminated = false;
		_curIndexes.Clear();
		_usedRandomInex.Clear();
		_usedRandomBulletInex.Clear();
		if (randomCount > 0 && randomCount < count)
		{
			for (int i = 0; i < randomCount; i++)
			{
				int item;
				do
				{
					item = Singleton<DCombatManager>.Get().Random(count);
				}
				while (_curIndexes.Contains(item));
				_curIndexes.Add(item);
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				_curIndexes.Add(j);
			}
		}
		for (int k = 0; k < delay.Length; k++)
		{
			if (delay[k] == 0f)
			{
				_subBullets[k] = MakeBullet(k, _time);
			}
			else if (delay[k] < 0f)
			{
				delay[k] = float.PositiveInfinity;
			}
		}
		if (TimeSpawn_Immi)
		{
			_timeSpawnLastTime = 0f;
		}
		else
		{
			_timeSpawnLastTime = TimeSpawn_interval;
		}
		_timeSpawnCounter = 0;
	}

	public override void Term(bool in_timeEnd)
	{
		float time = _time;
		base.Term(in_timeEnd);
		if (_terminated)
		{
			return;
		}
		_terminated = true;
		for (int i = 0; i < delay.Length; i++)
		{
			if (((in_timeEnd && makeOnLifeTimeDestroy) || (!in_timeEnd && makeOnTerm)) && !_subBullets[i])
			{
				MakeBullet(i, time);
			}
			delay[i] = initDelay[i];
			_subBullets[i] = false;
		}
	}

	public override void Hit(Character defender, Collider attackBody, Collider hitBody)
	{
		tryAlignMissileBulletY();
		base.Hit(defender, attackBody, hitBody);
	}

	public override void Hit(Collider attackBody, Collider hitBody)
	{
		if (hitBody != null && hitBody.gameObject.layer == 23)
		{
			tryAlignMissileBulletY();
		}
		base.Hit(attackBody, hitBody);
	}

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (gameObject.activeSelf && !_terminated)
		{
			for (int i = 0; i < delay.Length; i++)
			{
				if (delay[i] > 0f)
				{
					delay[i] -= deltaTime;
				}
				else if (!_subBullets[i])
				{
					_subBullets[i] = MakeBullet(i, _time);
				}
			}
		}
		if (!TimeSpawn_enable || TimeSpawn_bullet.Length == 0 || _instigator == null || _instigator.combater == null || !(TimeSpawn_interval > 0f))
		{
			return;
		}
		_timeSpawnLastTime -= deltaTime;
		if (!(_timeSpawnLastTime <= 0f))
		{
			return;
		}
		_timeSpawnLastTime = TimeSpawn_interval;
		int num = _timeSpawnCounter % TimeSpawn_bullet.Length;
		if (randomBulletSpawn)
		{
			int num2 = RandomBulletIndex(TimeSpawn_bullet.Length);
			if (num2 >= 0)
			{
				num = num2;
			}
		}
		string bulletName = ((TimeSpawn_bullet[num] == null) ? string.Empty : ((string)TimeSpawn_bullet[num]));
		int num3 = TimeSpawn_bulletId[num];
		if (num3 == 0)
		{
			num3 = bulletID;
		}
		Transform cachedTrans = transform;
		if (_markers.Count > 0)
		{
			if (TimeSpawn_random)
			{
				WorldMarker worldMarker = RandomMarker();
				if (worldMarker != null)
				{
					cachedTrans = worldMarker.CachedTrans;
				}
			}
			else
			{
				int index = _timeSpawnCounter % _markers.Count;
				cachedTrans = _markers.get_Item(index).CachedTrans;
			}
		}
		DCombatBulletSkill dCombatBulletSkill = _instigator.combater?.CreateBullet(bulletName, string.Empty, cachedTrans, followPos: false, followRot: false, DCombatDefine.EffectSource.Scene, num3, _skill, 0f, SkillActionId);
		if (dCombatBulletSkill != null)
		{
			_shareInfo = new SubBulletShareInfo();
			dCombatBulletSkill.BulletShaerInfo = _shareInfo;
			dCombatBulletSkill.FollowPosOffset = getOffsetMarkerOffset();
		}
		_timeSpawnCounter++;
	}

	private void Awake()
	{
		initDelay = new float[delay.Length];
		for (int i = 0; i < delay.Length; i++)
		{
			initDelay[i] = delay[i];
		}
		HitCounter = 0;
	}

	protected bool MakeBullet(int index, float time)
	{
		DCombatBulletSkill dCombatBulletSkill = null;
		WorldMarker worldMarker = RandomMarker();
		if (worldMarker != null)
		{
			if (randomBulletSpawn)
			{
				int num = RandomBulletIndex(_curIndexes.Count);
				if (num >= 0)
				{
					index = _curIndexes.get_Item(num);
				}
			}
			if (!_curIndexes.Contains(index))
			{
				return false;
			}
			AssetPath assetPath = bulletPath[index];
			int num2 = IDs[index];
			float speed = 0f;
			if (flySpeed != null && index < flySpeed.Length)
			{
				speed = flySpeed[index];
			}
			if (num2 == 0)
			{
				num2 = bulletID;
			}
			string alias = Alias;
			if (bulletAlias != null && bulletAlias.Length > index && !bulletAlias[index].IsNullOrEmpty())
			{
				alias = bulletAlias[index];
			}
			if (_instigator != null && _instigator.combater != null && _instigator.combater.Alive)
			{
				dCombatBulletSkill = _instigator.combater?.CreateBullet(assetPath, alias, worldMarker.CachedTrans, followPos: false, followRot: false, DCombatDefine.EffectSource.Scene, num2, _skill, speed, SkillActionId);
				if (dCombatBulletSkill != null)
				{
					dCombatBulletSkill.TotalTime = time;
					dCombatBulletSkill.FollowPosOffset = getOffsetMarkerOffset();
				}
			}
		}
		return dCombatBulletSkill != null;
	}

	protected WorldMarker RandomMarker()
	{
		if (_markers.Count == 0)
		{
			return null;
		}
		int num = Singleton<DCombatManager>.Get().Random(_markers.Count);
		if (notRandomMarker)
		{
			num = 0;
		}
		for (int i = 0; i < _markers.Count; i++)
		{
			int num2 = (num + i) % _markers.Count;
			if (_usedRandomInex.Count == _markers.Count)
			{
				_usedRandomInex.Clear();
			}
			if (!_usedRandomInex.Contains(num2))
			{
				_usedRandomInex.Add(num2);
				return _markers.get_Item(num2);
			}
		}
		return null;
	}

	protected int RandomBulletIndex(int in_total)
	{
		if (in_total == 0)
		{
			return -1;
		}
		int num = Singleton<DCombatManager>.Get().Random(in_total);
		for (int i = 0; i < in_total; i++)
		{
			int num2 = (num + i) % in_total;
			if (_usedRandomBulletInex.Count == in_total)
			{
				_usedRandomBulletInex.Clear();
			}
			if (!_usedRandomBulletInex.Contains(num2))
			{
				_usedRandomBulletInex.Add(num2);
				return num2;
			}
		}
		return -1;
	}

	protected Vector3 getOffsetMarkerOffset()
	{
		if (_offsetMarkers.Count == 0)
		{
			return Vector3.zero;
		}
		int index = _offsetMarkersCounter++ % _offsetMarkers.Count;
		return new Vector3(_offsetMarkers.get_Item(index).transform.localPosition.x, 0f, _offsetMarkers.get_Item(index).transform.localPosition.z);
	}

	private void tryAlignMissileBulletY()
	{
		if (MakeRotationUp)
		{
			transform.localEulerAngles = new Vector3(0f, transform.localEulerAngles.y, 0f);
			GLMisc.GetTerrainHeight(transform.position, out var height);
			transform.position = new Vector3(transform.position.x, height, transform.position.z);
		}
	}
}
