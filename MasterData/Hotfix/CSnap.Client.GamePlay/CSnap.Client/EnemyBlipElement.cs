using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class EnemyBlipElement : IBlipData
{
	public uint GroupId;

	public bool IsDead;

	public bool IsOver;

	private int _showLv;

	private bool ShowTakeDamage;

	private uint _takeDamageFrame;

	private bool _damageGrp;

	private DirectionGuideService _guideService;

	private uint _directionIndex;

	public bool IsSpotted { get; set; }

	public bool IsActive { get; set; }

	public Vector3 Position { get; set; }

	public Vector3 Angle { get; set; }

	public float BirthTime { get; set; }

	public float DeadTime { get; set; }

	public uint EntityID { get; set; }

	public int DisaplayOrder { get; private set; }

	public bool KeepInView { get; set; }

	public float FieldOfView { get; set; }

	public float Radius { get; set; }

	public eMapMonsterType MonsterType { get; set; }

	public int IndicatorId { get; set; }

	public int IconId { get; set; }

	public int ShowLv
	{
		get
		{
			return _showLv;
		}
		set
		{
			_showLv = value;
			ShowTakeDamage = (_showLv & 4) > 0;
		}
	}

	public uint TakeDamageFrame => _takeDamageFrame;

	public bool DamageGrp => _damageGrp;

	public void SetTakeDamageInfo(uint takeDamageFrame, bool isTeamate)
	{
		if (ShowTakeDamage)
		{
			_takeDamageFrame = takeDamageFrame;
			_damageGrp = isTeamate;
		}
	}

	public void Init()
	{
		Position = Vector3.zero;
		Angle = Vector3.zero;
		BirthTime = Time.time;
		IsOver = false;
		_guideService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<DirectionGuideService>("DirectionGuideService");
		_directionIndex = 0u;
	}

	public void SetCommonConfig(float lifeTime, float fieldOfView, float radius)
	{
		if (lifeTime < 0f)
		{
			DeadTime = -1f;
		}
		else
		{
			DeadTime = BirthTime + lifeTime;
		}
		FieldOfView = fieldOfView;
		Radius = radius;
	}

	public void StartRound()
	{
	}

	public void ClearAll()
	{
		RemoveEntityNavigation();
		_guideService = null;
	}

	public void SetIsSpotted(bool value)
	{
		if (value != IsSpotted)
		{
			IsSpotted = value;
		}
	}

	public bool CheckIsOver()
	{
		if (MonsterType == eMapMonsterType.Normal && DeadTime > 0f && !IsOver && Time.time > DeadTime)
		{
			IsOver = true;
		}
		return IsOver;
	}

	public void SetupIconsFromStates(bool OffMap, out int flags, out float alpha)
	{
		flags = -1;
		alpha = 0f;
		if (OffMap)
		{
			return;
		}
		flags = 0;
		switch (MonsterType)
		{
		case eMapMonsterType.Normal:
			if (IsOver)
			{
				flags = -1;
			}
			break;
		case eMapMonsterType.ARAM_Friend:
			flags = 1;
			alpha = 1f;
			break;
		case eMapMonsterType.ARAM_Enemy:
			if (IsSpotted)
			{
				flags = 1;
				alpha = 1f;
			}
			break;
		case eMapMonsterType.ARAM_Neutral:
			flags = -1;
			break;
		case eMapMonsterType.WildMonster:
			flags = 1;
			alpha = 1f;
			break;
		}
	}

	public void SetData(int subtype, int showState, int cfgId, int renderOrder)
	{
		DisaplayOrder = renderOrder;
	}

	public void SetIsDead(bool value)
	{
		if (value != IsDead)
		{
			IsDead = value;
		}
	}

	public void CreateEntityNavigation(World _world)
	{
		if (_directionIndex == 0 && IndicatorId != 0)
		{
			DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
			{
				NavigationId = IndicatorId,
				LevelType = EDirectionGuideLevelType.EnemyIndicator,
				SourceId = EntityID,
				SubSourceId = -1L,
				TargetEntityId = EntityID,
				TargetEventName = "",
				TargetEntityTag = GameTagEnumExtend.MonsterTag,
				TargetShift = Vector3.zero
			};
			DirectionGuideDataBase directionGuideDataBase = _guideService.AddDirectionGuide(_world, ref _spawnData);
			if (directionGuideDataBase != null)
			{
				_directionIndex = directionGuideDataBase.Index;
			}
		}
	}

	public void RemoveEntityNavigation()
	{
		if (_directionIndex != 0)
		{
			_guideService.RemoveDirectionGuideByIndex(null, _directionIndex);
			_directionIndex = 0u;
		}
	}
}
