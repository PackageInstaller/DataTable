using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class TurretBlipElement : IBlipData
{
	private uint _takeDamageFrame;

	private DirectionGuideService _guideService;

	private DirectionGuideData_Turret _guideData;

	public int GuideId;

	public uint GroupId;

	public bool IsTeamMate;

	public int Index;

	public bool IsMainBase;

	public bool CanAttack;

	public bool isDead;

	public bool IsSpotted { get; set; }

	public bool IsActive { get; set; }

	public Vector3 Position { get; set; }

	public Vector3 Angle { get; set; }

	public float DeadTime { get; set; }

	public uint EntityID { get; set; }

	public uint TakeDamageFrame
	{
		get
		{
			return _takeDamageFrame;
		}
		set
		{
			_takeDamageFrame = value;
			if (_guideData != null)
			{
				_guideData.TakeDamageFrame = _takeDamageFrame;
			}
		}
	}

	public bool KeepInView { get; set; }

	public float FieldOfView { get; set; }

	public float Radius { get; set; }

	public void Init()
	{
		DeadTime = RadarDefine.TIMER_INIT;
		Position = Vector3.zero;
		Angle = Vector3.zero;
		FieldOfView = 80f;
		Radius = 10f;
		_guideService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<DirectionGuideService>("DirectionGuideService");
		_guideData = null;
		CanAttack = false;
	}

	public void StartRound()
	{
	}

	public void ClearAll()
	{
		RemoveEntityNavigation();
	}

	public void SetupIconsFromStates(bool OffMap, out int flags, out float alpha)
	{
		if (isDead)
		{
			flags = 0;
			ClearAll();
		}
		else
		{
			flags = ((!IsMainBase) ? 1 : 2);
		}
		if (OffMap)
		{
			alpha = 0f;
		}
		else
		{
			alpha = 1f;
		}
	}

	public void CreateEntityNavigation(World _world)
	{
		if (!isDead && (!IsMainBase || CanAttack) && _guideData == null)
		{
			DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
			{
				NavigationId = GuideId,
				LevelType = EDirectionGuideLevelType.TurretIndicator,
				SourceId = 0u,
				SubSourceId = 0L,
				TargetEntityId = EntityID,
				TargetEventName = "",
				TargetEntityTag = GameTagEnumExtend.TurretTag,
				TargetShift = Vector3.zero
			};
			_guideData = _guideService.AddDirectionGuide(_world, ref _spawnData) as DirectionGuideData_Turret;
			if (_guideData != null)
			{
				Debug.Log($"[Minimap][Turret] CreateEntityNavigation:{EntityID}---{_guideData.Index}");
			}
		}
	}

	public void RemoveEntityNavigation()
	{
		if (_guideData != null)
		{
			_guideService.RemoveDirectionGuideByIndex(null, _guideData.Index);
			_guideData = null;
		}
	}
}
