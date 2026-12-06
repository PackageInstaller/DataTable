using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;

namespace RootMotion;

[HelpURL("http://www.root-motion.com/finalikdox/html/page3.html")]
[AddComponentMenu("Scripts/RootMotion/Baker")]
public abstract class Baker : MonoBehaviour
{
	[Serializable]
	public enum Mode
	{
		AnimationClips,
		AnimationStates,
		PlayableDirector,
		Realtime
	}

	[Tooltip("In AnimationClips, AnimationStates or PlayableDirector mode - the frame rate at which the animation clip will be sampled. In Realtime mode - the frame rate at which the pose will be sampled. With the latter, the frame rate is not guaranteed if the player is not able to reach it.")]
	[Range(1f, 90f)]
	public int frameRate = 30;

	[Tooltip("Maximum allowed error for keyframe reduction.")]
	[Range(0f, 0.1f)]
	public float keyReductionError = 0.01f;

	[Tooltip("AnimationClips mode can be used to bake a batch of AnimationClips directly without the need of setting up an AnimatorController. AnimationStates mode is useful for when you need to set up a more complex rig with layers and AvatarMasks in Mecanim. PlayableDirector mode bakes a Timeline. Realtime mode is for continuous baking of gameplay, ragdoll phsysics or PuppetMaster dynamics.")]
	public Mode mode;

	[Tooltip("AnimationClips to bake.")]
	public AnimationClip[] animationClips = new AnimationClip[0];

	[Tooltip("The name of the AnimationStates to bake (must be on the base layer) in the Animator above (Right-click on this component header and select 'Find Animation States' to have Baker fill those in automatically, required that state names match with the names of the clips used in them).")]
	public string[] animationStates = new string[0];

	[Tooltip("Sets the baked animation clip to loop time and matches the last frame keys with the first. Note that when overwriting a previously baked clip, AnimationClipSettings will be copied from the existing clip.")]
	public bool loop = true;

	[Tooltip("The folder to save the baked AnimationClips to.")]
	public string saveToFolder = "Assets";

	[Tooltip("String that will be added to each clip or animation state name for the saved clip. For example if your animation state/clip names were 'Idle' and 'Walk', then with '_Baked' as Append Name, the Baker will create 'Idle_Baked' and 'Walk_Baked' animation clips.")]
	public string appendName = "_Baked";

	[Tooltip("Name of the created AnimationClip file.")]
	public string saveName = "Baked Clip";

	[CompilerGenerated]
	private bool MNLFKFAFEPE__BackingField;

	[CompilerGenerated]
	private float FGMFEPKLEBC__BackingField;

	[HideInInspector]
	public Animator animator;

	[HideInInspector]
	public PlayableDirector director;

	[CompilerGenerated]
	private float KECDCJJKOBB__BackingField;

	public bool IEJGCCHDMAP
	{
		[CompilerGenerated]
		get
		{
			return MNLFKFAFEPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MNLFKFAFEPE__BackingField = value;
		}
	}

	public float EOJONILGFDM
	{
		[CompilerGenerated]
		get
		{
			return FGMFEPKLEBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGMFEPKLEBC__BackingField = value;
		}
	}

	protected float KOIKPKJDAEL
	{
		[CompilerGenerated]
		get
		{
			return KECDCJJKOBB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KECDCJJKOBB__BackingField = value;
		}
	}

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	protected abstract Transform IFIFIHNJHHI();

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_baker.html");
	}

	protected abstract void DBFBGIDLCCO(ref AnimationClip LPGLJLFKGKP);

	protected abstract void GNCGPJELIIJ(float LMPKNNDBFFF, bool LPCOKAGDMKK);

	public void NGJJJDBBOCP()
	{
	}

	protected abstract void MALIPOALMLO(float LMPKNNDBFFF);

	protected abstract void ODBBKOHOCIG();

	private void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page3.html");
	}

	public void HBDEHJLFLGH()
	{
	}

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void BBPCEBCOFLH()
	{
	}
}
