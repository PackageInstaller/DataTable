using System;

[Serializable]
public class CharacterConfig_common
{
	public string prefabName = "";

	public bool oldModel;

	public bool useCharacterController = true;

	public string root = "root";

	public string bip = "Bip001";

	public float walkSpeed = 1.72f;

	public float runSpeed = 7.9f;

	public string defaultActionName = "ready_battle_normal";

	public string walkActionName = "run_battle";

	public string runActionName = "run_battle";

	public string readyActionName = "";

	public string moveLeftActionName = "walk_left";

	public string moveRightActionName = "walk_right";

	public string moveForwardActionName = "walk_forward";

	public string moveBackActionName = "walk_back";

	public string physicModel = "";

	public bool useTimeLine;

	public bool useMonsterBarrier;

	public string bindModelName = "";

	public bool extractAnimation;

	public bool animUnloadable;
}
