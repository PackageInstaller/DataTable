using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
[CreateAssetMenu(fileName = "ai_behaviour_forbid_config", menuName = "ScriptableObject/DarKov_AI行为禁令配置")]
public class DarkovEnemyBehaviourForbidConfig : ScriptableObject
{
	public string assembleTargetType;

	public List<MBKAAMJMAKE> forbids = new List<MBKAAMJMAKE>();

	public List<uint> turnBeforeRelaxMoveEnemyIds = new List<uint>();

	public List<MBKAAMJMAKE> Forbids => forbids;

	public bool DCHECNHPBFK(uint KAADGAMFEPM)
	{
		if (KAADGAMFEPM != 0 && turnBeforeRelaxMoveEnemyIds != null)
		{
			return turnBeforeRelaxMoveEnemyIds.Contains(KAADGAMFEPM);
		}
		return false;
	}

	public bool AOPLGLFGGIA(MBKAAMJMAKE HBNHOEKHIOH)
	{
		if (forbids != null)
		{
			return forbids.Contains(HBNHOEKHIOH);
		}
		return false;
	}
}
