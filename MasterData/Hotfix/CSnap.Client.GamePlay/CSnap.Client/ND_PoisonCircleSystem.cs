using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ND_PoisonCircleSystem : SystemBase, IMonoUpdateSystem, ISystem, IInitializeSystem, IEnterStateSystem, IExecuteSystem
{
	private World _World;

	private NukeDefuseGameModeComponent _nukeDefuseGameModeComp;

	private readonly string RedZoneAsset = "RedZoneVFX";

	private readonly string YellowZoneAsset = "YellowZoneVFX";

	private readonly string BlueZoneAsset = "BlueZoneVFX";

	private GameObject _transformRedZone;

	private GameObject _transformYellowZone;

	private GameObject _transformBlueZone;

	private Vector3 _redScale = Vector3.zero;

	private Vector3 _yellowScale = Vector3.zero;

	private Vector3 _blueScale = Vector3.zero;

	public void Initialize()
	{
		_World = GetWorld();
		_nukeDefuseGameModeComp = GetWorld().GetSingletonComponent<NukeDefuseGameModeComponent>();
	}

	public void EnterState()
	{
		InitProcessZone();
		SpawnArea();
	}

	public void MonoUpdate(float deltaTime)
	{
		NukeAreaZoneExpansion();
	}

	public void Execute()
	{
		if (_nukeDefuseGameModeComp.FinishFrame == 0)
		{
			_nukeDefuseGameModeComp.redZoneResultRadius += _World.CurrentFrameCommandFrameInterval * _nukeDefuseGameModeComp.redZoneExpansionRate;
			_nukeDefuseGameModeComp.yellowZoneResultRadius += _World.CurrentFrameCommandFrameInterval * _nukeDefuseGameModeComp.yellowZoneExpansionRate;
			_nukeDefuseGameModeComp.blueZoneResultRadius += _World.CurrentFrameCommandFrameInterval * _nukeDefuseGameModeComp.blueZoneExpansionRate;
		}
	}

	private void InitProcessZone()
	{
		float num = (float)(_World.CommandFrame - _nukeDefuseGameModeComp.StartFrame) * _World.ConstantCommandFrameInterval;
		_nukeDefuseGameModeComp.redZoneResultRadius = _nukeDefuseGameModeComp.redZoneRadius + _nukeDefuseGameModeComp.redZoneExpansionRate * num;
		_nukeDefuseGameModeComp.yellowZoneResultRadius = _nukeDefuseGameModeComp.yellowZoneRadius + _nukeDefuseGameModeComp.yellowZoneExpansionRate * num;
		_nukeDefuseGameModeComp.blueZoneResultRadius = _nukeDefuseGameModeComp.blueZoneRadius + _nukeDefuseGameModeComp.blueZoneExpansionRate * num;
	}

	private void SpawnArea()
	{
		Vector3 position = _nukeDefuseGameModeComp.RedCenterPos.ToVector3();
		_transformRedZone = AssetFacade4Battle.InstantiateGameObject(RedZoneAsset);
		_transformRedZone.transform.position = position;
		Vector3 position2 = _nukeDefuseGameModeComp.YellowCenterPos.ToVector3();
		_transformYellowZone = AssetFacade4Battle.InstantiateGameObject(YellowZoneAsset);
		_transformYellowZone.transform.position = position2;
		Vector3 position3 = _nukeDefuseGameModeComp.BlueCenterPos.ToVector3();
		_transformBlueZone = AssetFacade4Battle.InstantiateGameObject(BlueZoneAsset);
		_transformBlueZone.transform.position = position3;
		NukeAreaZoneExpansion();
	}

	private void NukeAreaZoneExpansion()
	{
		_redScale.x = _nukeDefuseGameModeComp.redZoneResultRadius * 2f;
		_redScale.y = 20f;
		_redScale.z = _nukeDefuseGameModeComp.redZoneResultRadius * 2f;
		_transformRedZone.transform.localScale = _redScale;
		_yellowScale.x = _nukeDefuseGameModeComp.yellowZoneResultRadius * 2f;
		_yellowScale.y = 20f;
		_yellowScale.z = _nukeDefuseGameModeComp.yellowZoneResultRadius * 2f;
		_transformYellowZone.transform.localScale = _yellowScale;
		_blueScale.x = _nukeDefuseGameModeComp.blueZoneResultRadius * 2f;
		_blueScale.y = 20f;
		_blueScale.z = _nukeDefuseGameModeComp.blueZoneResultRadius * 2f;
		_transformBlueZone.transform.localScale = _blueScale;
	}
}
