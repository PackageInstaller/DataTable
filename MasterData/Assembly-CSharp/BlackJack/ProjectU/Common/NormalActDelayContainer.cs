using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[CreateAssetMenu(menuName = "BattleAsset/NormalActDelayContainer")]
public class NormalActDelayContainer : ScriptableObject
{
	public enum ActType
	{
		ProcessType_NormalAttackFast,
		ProcessType_NormalAttack,
		ProcessType_NormalChasingStrikeFast,
		ProcessType_NormalDoubleHit,
		ProcessType_NormalFightBack,
		ProcessType_NormalChasingStrike
	}

	[Serializable]
	public class ActUnit
	{
		public ActType m_actType;

		public float m_delayTime;
	}

	[Serializable]
	public class ActGroup
	{
		public string m_name;

		public List<ActUnit> m_actsList = new List<ActUnit>();
	}

	[Header("远程普攻反击需要的近处距离 对应3")]
	public float m_nearRangeDistance;

	[Header("远程普攻反击需要的远处距离 对应5")]
	public float m_farRangeDistance;

	[Space(20f)]
	public List<ActGroup> m_actGroups = new List<ActGroup>();

	private const string _0024JBb = "Assets/GameProject/RuntimeAssets/Setting_ABS/ActDelayConfigSetting.asset";

	private static NormalActDelayContainer _0024kBb;

	public static NormalActDelayContainer Instance
	{
		get
		{
			if (_0024kBb == null)
			{
				_0024kBb = ResourceManager.Instance.LoadAssetSync<NormalActDelayContainer>("Assets/GameProject/RuntimeAssets/Setting_ABS/ActDelayConfigSetting.asset");
			}
			return _0024kBb;
		}
	}

	protected NormalActDelayContainer()
	{
	}
}
