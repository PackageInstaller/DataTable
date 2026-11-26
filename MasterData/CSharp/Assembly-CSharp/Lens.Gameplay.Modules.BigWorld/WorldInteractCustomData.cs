using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldInteractCustomData : IClass, ITransmitArgs
{
	public int sId;

	public int interactId;

	public int actionType;

	public string btnIcon;

	public string btnName;

	public float range;

	public float playerAngle;

	public bool isLeaveAction;

	public string actionParam;

	public bool playAnimation;

	public bool allowBattleInteract;

	public Action actionCb;

	internal bool isOwnershipTaken;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		sId = 0;
		interactId = 0;
		actionType = 0;
		btnIcon = string.Empty;
		btnName = string.Empty;
		range = 0f;
		playerAngle = 0f;
		isLeaveAction = false;
		actionParam = string.Empty;
		allowBattleInteract = false;
		actionCb = null;
		isOwnershipTaken = false;
	}
}
