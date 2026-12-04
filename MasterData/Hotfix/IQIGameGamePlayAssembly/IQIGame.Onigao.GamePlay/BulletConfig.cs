using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class BulletConfig
{
	public EBulletMoveType moveType;

	public AnimationCurve x;

	public AnimationCurve y;

	public AnimationCurve z;
}
