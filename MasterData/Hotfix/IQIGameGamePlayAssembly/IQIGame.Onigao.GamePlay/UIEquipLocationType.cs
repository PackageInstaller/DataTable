using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum UIEquipLocationType
{
	None,
	[Tooltip("输出")]
	Attack,
	[Tooltip("坦克")]
	Defense,
	[Tooltip("治疗")]
	AddBlood,
	MaxLength
}
