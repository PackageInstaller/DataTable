using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.CoolRunning;

public struct CoolRunningInitData
{
	public bool debugMode;

	public int railConfigID;

	public int fakeMountId;

	public string startPointTag;

	public string abandonPointTag;

	public string breakableItemTag;

	public string thornsItemTag;

	public string rockItemTag;

	public string accelerateSeedTag;

	public Action OnStartPlay;

	public Action OnRestart;

	public Action OnSuccess;

	public float bossHp;

	public float heroHp;

	public List<int> damageCDElementID;

	public float damageCD;

	public List<int> stumpElementID;

	public List<int> thornsElementID;

	public List<int> rockElementID;

	public List<int> accelerateSeedElementID;

	public string btUnitTag;

	public List<int> btUnitElementID;

	public List<int> attackBtUnitElementID;

	public float btUnitDamageHeroHp;

	public string playAudioEvent;

	public string stopAudioEvent;

	public Vector3 excludeCenterLocalPosition;

	public float excludeRadius;

	public float excludeHeight;
}
