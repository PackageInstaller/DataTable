using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class ExSignalEmitterData
{
	public EExSignalType type;

	[HideInInspector]
	public bool[] paramBool;

	[HideInInspector]
	public int[] paramInt;

	[HideInInspector]
	public string[] paramStr;

	[HideInInspector]
	[SerializeField]
	public CatapultSignalConfig catapultSignalConfig;
}
