using UnityEngine;
using UnityEngine.Playables;

namespace RootMotion;

public class HumanoidBaker : Baker
{
	[Tooltip("Should the hand IK curves be added to the animation? Disable this if the original hand positions are not important when using the clip on another character via Humanoid retargeting.")]
	public bool bakeHandIK = true;

	[Tooltip("Max keyframe reduction error for the Root.Q/T, LeftFoot IK and RightFoot IK channels. Having a larger error value for 'Key Reduction Error' and a smaller one for this enables you to optimize clip data size without the floating feet effect by enabling 'Foot IK' in the Animator.")]
	[Range(0f, 0.1f)]
	public float IKKeyReductionError;

	[Tooltip("Frame rate divider for the muscle curves. If you have 'Frame Rate' set to 30, and this value set to 3, the muscle curves will be baked at 10 fps. Only the Root Q/T and Hand and Foot IK curves will be baked at 30. This enables you to optimize clip data size without the floating feet effect by enabling 'Foot IK' in the Animator.")]
	[Range(1f, 9f)]
	public int muscleFrameRateDiv = 1;

	private BakerMuscle[] FACKKHCHHJC;

	private BakerHumanoidQT CEPAIODHGII;

	private BakerHumanoidQT OHFDKMNIGHK;

	private BakerHumanoidQT HHPGCIMJAMO;

	private BakerHumanoidQT KPDKIOEDGFA;

	private BakerHumanoidQT ENJAGCOKAIC;

	private float[] CCGAMLLMAID = new float[0];

	private HumanPose HOCIPHHIENE;

	private HumanPoseHandler BKAAJALFCPE;

	private Vector3 EJMPIDKKGIL;

	private Quaternion LOPKDHDPALE = Quaternion.identity;

	private int ECFPDOBMGCL;

	private Quaternion OMPOHEDCHNG = Quaternion.identity;

	protected override Transform IFIFIHNJHHI()
	{
		return animator.transform;
	}

	protected override void ODBBKOHOCIG()
	{
		CEPAIODHGII.GGMBBFPLMHH();
		OHFDKMNIGHK.GGMBBFPLMHH();
		HHPGCIMJAMO.GGMBBFPLMHH();
		KPDKIOEDGFA.GGMBBFPLMHH();
		ENJAGCOKAIC.GGMBBFPLMHH();
		for (int i = 0; i < FACKKHCHHJC.Length; i++)
		{
			FACKKHCHHJC[i].GGMBBFPLMHH();
		}
		ECFPDOBMGCL = muscleFrameRateDiv;
		OMPOHEDCHNG = Quaternion.identity;
	}

	protected override void GNCGPJELIIJ(float LMPKNNDBFFF, bool LPCOKAGDMKK)
	{
		ECFPDOBMGCL++;
		bool flag = true;
		if (ECFPDOBMGCL < muscleFrameRateDiv && !LPCOKAGDMKK)
		{
			flag = false;
		}
		if (ECFPDOBMGCL >= muscleFrameRateDiv)
		{
			ECFPDOBMGCL = 0;
		}
		JHILKIAPKMA();
		if (flag)
		{
			for (int i = 0; i < FACKKHCHHJC.Length; i++)
			{
				FACKKHCHHJC[i].KIALEINBDPF(LMPKNNDBFFF, CCGAMLLMAID);
			}
		}
		CEPAIODHGII.KDCOOAJANOL(LMPKNNDBFFF, EJMPIDKKGIL, LOPKDHDPALE);
		Vector3 eJMPIDKKGIL = EJMPIDKKGIL * animator.humanScale;
		OHFDKMNIGHK.EHLEBEBLNFN(LMPKNNDBFFF, animator.avatar, animator.transform, animator.humanScale, eJMPIDKKGIL, LOPKDHDPALE);
		HHPGCIMJAMO.EHLEBEBLNFN(LMPKNNDBFFF, animator.avatar, animator.transform, animator.humanScale, eJMPIDKKGIL, LOPKDHDPALE);
		KPDKIOEDGFA.EHLEBEBLNFN(LMPKNNDBFFF, animator.avatar, animator.transform, animator.humanScale, eJMPIDKKGIL, LOPKDHDPALE);
		ENJAGCOKAIC.EHLEBEBLNFN(LMPKNNDBFFF, animator.avatar, animator.transform, animator.humanScale, eJMPIDKKGIL, LOPKDHDPALE);
	}

	protected override void MALIPOALMLO(float LMPKNNDBFFF)
	{
		for (int i = 0; i < FACKKHCHHJC.Length; i++)
		{
			FACKKHCHHJC[i].NHGNJOCJHBF(LMPKNNDBFFF);
		}
		CEPAIODHGII.PAIJAFEJEHD(LMPKNNDBFFF);
		OHFDKMNIGHK.NHGNJOCJHBF(LMPKNNDBFFF);
		HHPGCIMJAMO.NHGNJOCJHBF(LMPKNNDBFFF);
		KPDKIOEDGFA.NHGNJOCJHBF(LMPKNNDBFFF);
		ENJAGCOKAIC.NHGNJOCJHBF(LMPKNNDBFFF);
	}

	protected override void DBFBGIDLCCO(ref AnimationClip LPGLJLFKGKP)
	{
		float time = FACKKHCHHJC[0].curve.keys[FACKKHCHHJC[0].curve.keys.Length - 1].time;
		float nEPPKHINCCJ = ((mode != Mode.Realtime) ? (KOIKPKJDAEL / time) : 1f);
		for (int i = 0; i < FACKKHCHHJC.Length; i++)
		{
			FACKKHCHHJC[i].KNDBODFEIIN(ref LPGLJLFKGKP, keyReductionError, nEPPKHINCCJ);
		}
		CEPAIODHGII.KNDBODFEIIN(ref LPGLJLFKGKP, IKKeyReductionError, nEPPKHINCCJ);
		OHFDKMNIGHK.KNDBODFEIIN(ref LPGLJLFKGKP, IKKeyReductionError, nEPPKHINCCJ);
		HHPGCIMJAMO.KNDBODFEIIN(ref LPGLJLFKGKP, IKKeyReductionError, nEPPKHINCCJ);
		if (bakeHandIK)
		{
			KPDKIOEDGFA.KNDBODFEIIN(ref LPGLJLFKGKP, IKKeyReductionError, nEPPKHINCCJ);
			ENJAGCOKAIC.KNDBODFEIIN(ref LPGLJLFKGKP, IKKeyReductionError, nEPPKHINCCJ);
		}
	}

	private void JHILKIAPKMA()
	{
		BKAAJALFCPE.GetHumanPose(ref HOCIPHHIENE);
		EJMPIDKKGIL = HOCIPHHIENE.bodyPosition;
		LOPKDHDPALE = HOCIPHHIENE.bodyRotation;
		LOPKDHDPALE = DAHLNGAMNNK.KCLNODEGNPH(OMPOHEDCHNG, LOPKDHDPALE);
		OMPOHEDCHNG = LOPKDHDPALE;
		for (int i = 0; i < HOCIPHHIENE.muscles.Length; i++)
		{
			CCGAMLLMAID[i] = HOCIPHHIENE.muscles[i];
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
		director = GetComponent<PlayableDirector>();
		if (mode == Mode.AnimationStates || mode == Mode.AnimationClips)
		{
			if (animator == null || !animator.isHuman)
			{
				Debug.LogError("HumanoidBaker GameObject does not have a Humanoid Animator component, can not bake.");
				enabled = false;
				return;
			}
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		else if (mode == Mode.PlayableDirector && director == null)
		{
			Debug.LogError("HumanoidBaker GameObject does not have a PlayableDirector component, can not bake.");
		}
		CCGAMLLMAID = new float[HumanTrait.MuscleCount];
		FACKKHCHHJC = new BakerMuscle[HumanTrait.MuscleCount];
		for (int i = 0; i < FACKKHCHHJC.Length; i++)
		{
			FACKKHCHHJC[i] = new BakerMuscle(i);
		}
		CEPAIODHGII = new BakerHumanoidQT("Root");
		OHFDKMNIGHK = new BakerHumanoidQT(animator.GetBoneTransform(HumanBodyBones.LeftFoot), AvatarIKGoal.LeftFoot, "LeftFoot");
		HHPGCIMJAMO = new BakerHumanoidQT(animator.GetBoneTransform(HumanBodyBones.RightFoot), AvatarIKGoal.RightFoot, "RightFoot");
		KPDKIOEDGFA = new BakerHumanoidQT(animator.GetBoneTransform(HumanBodyBones.LeftHand), AvatarIKGoal.LeftHand, "LeftHand");
		ENJAGCOKAIC = new BakerHumanoidQT(animator.GetBoneTransform(HumanBodyBones.RightHand), AvatarIKGoal.RightHand, "RightHand");
		BKAAJALFCPE = new HumanPoseHandler(animator.avatar, animator.transform);
	}
}
