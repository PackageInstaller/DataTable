using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_obj_property
{
	public int id { get; private set; }

	public string name { get; private set; }

	public string note { get; private set; }

	public string walkAnim { get; private set; }

	public string runAnim { get; private set; }

	public MyFloat walkSpeed { get; private set; }

	public MyFloat runSpeed { get; private set; }

	public MyFloat patrolRadius { get; private set; }

	public MyFloat patrolInterval { get; private set; }

	public int patrolMotionType { get; private set; }

	public MyFloat patrolSpeedRatio { get; private set; }

	public int isAggressive { get; private set; }

	public MyFloat hatredRadius { get; private set; }

	public MyFloat chaseRadius { get; private set; }

	public int chaseMotionType { get; private set; }

	public MyFloat chaseSpeedRatio { get; private set; }

	public int goBackMotionType { get; private set; }

	public MyFloat goBackSpeedRatio { get; private set; }

	public MyFloat battleRadius { get; private set; }

	public MyFloat dov { get; private set; }

	public MyFloat fov { get; private set; }

	public MyFloat alertHeavy { get; private set; }

	public MyFloat alertWeak { get; private set; }

	public MyFloat perceiveTime { get; private set; }
}
