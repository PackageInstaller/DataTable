using System;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletAdGroundParameter
{
	public enum EAdhereGroundType
	{
		None,
		ForwardFollowGround,
		ForwardHor,
		ForceAdGround
	}

	public EAdhereGroundType adhereGroundType;

	public float groundHeight;

	public float groundHeightUpRange = 0.1f;

	public float groundHeightDownRange = 0.1f;

	public float allowGroundHeightDifference = 2f;

	public float adhereToTheGroundVecSpeed = 0.3f;

	public bool forceAdGroundIgnoreRot;
}
