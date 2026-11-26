using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Story.OnLookTimeline;

public class ResolvedTarget
{
	public BindingTargetType Type;

	public GameObject Go;

	public WorldUnit Unit;

	public EntityHandle Entity;

	public bool NeedResume;

	public bool RestoreApplyRootMotion;

	public bool NeedAutoPauseAI;

	public float timeScale = 1f;

	public AnimatorUpdateMode RestoreupdateMode;

	public bool IsValid => Go != null;
}
