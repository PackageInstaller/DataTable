using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(fileName = "BattlePlayerHudConfig", menuName = "ScriptableObjects/BattlePlayerHudConfig", order = 2)]
public class BattlePlayerHudConfig : ScriptableObject
{
	[Header("生命值单元对应血量")]
	public int HealthUnitValue = 150;

	[Header("生命值最小单元数")]
	[Range(1f, 100f)]
	public int HealthMinUnitNum = 4;

	[Header("生命值最大单元数")]
	[Range(1f, 100f)]
	public int HealthMaxUnitNum = 30;

	[Header("生命值单元阴影偏移")]
	public int HealthShadowOffset = 2;

	[Header("护盾值单元对应护盾量")]
	public int ArmorUnitValue = 100;

	[Header("护盾值最小单元数")]
	[Range(1f, 100f)]
	public int ArmorMinUnitNum = 6;

	[Header("护盾值最大单元数")]
	[Range(1f, 100f)]
	public int ArmorMaxUnitNum = 30;

	[Header("护盾值单元阴影偏移")]
	public int ArmorShadowOffset = 2;

	[Header("过渡时间")]
	public float ColorDurationTime = 1f;

	[Header("健康色值")]
	public Color32 Color_Normal = new Color32(115, byte.MaxValue, 220, byte.MaxValue);

	[Header("黄血警告阈值")]
	[Range(0f, 1f)]
	public float WarnThreshold = 0.7f;

	[Header("黄血色值")]
	public Color32 Color_Warn = new Color32(byte.MaxValue, 164, 115, byte.MaxValue);

	[Header("红血警告阈值")]
	[Range(0f, 1f)]
	public float ErrorThreshold = 0.35f;

	[Header("红血色值")]
	public Color32 Color_Error = new Color32(byte.MaxValue, 115, 115, byte.MaxValue);

	[Header("受伤血条过渡时间")]
	public float HurtHpDurationTime = 1f;
}
