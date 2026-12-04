using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[Serializable]
public class AimColorInfo
{
	[Header("修改颜色的对象")]
	public Image img;

	[Header("平时的颜色")]
	public Color Color_HitNormalEtc = Color.white;

	[Header("瞄准敌人时的颜色")]
	public Color Color_HitEnemyEtc = Color.red;
}
