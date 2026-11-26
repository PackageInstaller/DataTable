using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FlightChase;

public struct FightChaseInitData
{
	public bool debugMode;

	public string railConfigPath;

	public int fakeMountId;

	public int specificHeroId;

	public string monsterTag;

	public string boostCircleTag;

	public float bossHp;

	public float heroHp;

	public float qteSuccessDamage;

	public Vector3 excludeCenterLocalPosition;

	public float excludeRadius;

	public float excludeHeight;

	public List<int> specificRemoveWorldmapIds;

	public int autoFinishChaseQteId;

	public Action OnStartPlay;

	public Action OnRestart;

	public Action OnSuccess;

	public Action OnCancel;
}
