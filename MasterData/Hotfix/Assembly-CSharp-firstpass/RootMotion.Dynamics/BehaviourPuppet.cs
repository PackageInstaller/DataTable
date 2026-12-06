using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Behaviours/BehaviourPuppet")]
[HelpURL("http://root-motion.com/puppetmasterdox/html/page10.html")]
public class BehaviourPuppet : BehaviourBase
{
	[Serializable]
	public enum State
	{
		Puppet,
		Unpinned,
		GetUp
	}

	[Serializable]
	public enum NormalMode
	{
		Active,
		Unmapped,
		Kinematic
	}

	[Serializable]
	public class MasterProps
	{
		public NormalMode normalMode;

		public float mappingBlendSpeed = 10f;

		public bool activateOnStaticCollisions;

		public float activateOnImpulse;
	}

	[Serializable]
	public struct MuscleProps
	{
		[Range(0f, 1f)]
		[Tooltip("How much will collisions with muscles of this group unpin parent muscles?")]
		public float unpinParents;

		[Range(0f, 1f)]
		[Tooltip("How much will collisions with muscles of this group unpin child muscles?")]
		public float unpinChildren;

		[Range(0f, 1f)]
		[Tooltip("How much will collisions with muscles of this group unpin muscles of the same group?")]
		public float unpinGroup;

		[Range(0f, 1f)]
		[Tooltip("If 1, muscles of this group will always be mapped to the ragdoll.")]
		public float minMappingWeight;

		[Range(0f, 1f)]
		[Tooltip("If 0, muscles of this group will not be mapped to the ragdoll pose even if they are unpinned.")]
		public float maxMappingWeight;

		[Tooltip("Defines minimum pin weight for the muscles. Muscle pin weight can’t be reduced beyond this value when damage occurs from collisions.")]
		[Range(0f, 1f)]
		public float minPinWeight;

		[Tooltip("If true, muscles of this group will have their colliders disabled while in puppet state (not unbalanced nor getting up).")]
		public bool disableColliders;

		[Tooltip("How fast will muscles of this group regain their pin weight (multiplier)?")]
		public float regainPinSpeed;

		[Tooltip("Smaller value means more unpinning from collisions (multiplier).")]
		public float collisionResistance;

		[Tooltip("If the distance from the muscle to its target is larger than this value, the character will be knocked out.")]
		public float knockOutDistance;

		[Tooltip("The PhysicsMaterial applied to the muscles while the character is in Puppet or GetUp state. Using a lower friction material reduces the risk of muscles getting stuck and pulled out of their joints.")]
		public PhysicMaterial puppetMaterial;

		[Tooltip("The PhysicsMaterial applied to the muscles while the character is in Unpinned state.")]
		public PhysicMaterial unpinnedMaterial;
	}

	[Serializable]
	public struct MusclePropsGroup
	{
		[HideInInspector]
		public string name;

		[Tooltip("Muscle groups to which those properties apply.")]
		public Muscle.Group[] groups;

		[Tooltip("The muscle properties for those muscle groups.")]
		public MuscleProps props;
	}

	[Serializable]
	public struct CollisionResistanceMultiplier
	{
		public LayerMask layers;

		[Tooltip("Multiplier for the 'Collision Resistance' for these layers.")]
		public float multiplier;

		[Tooltip("Overrides 'Collision Threshold' for these layers.")]
		public float collisionThreshold;
	}

	public delegate void PEPDIMIDLCG(JBOBCMHHCCC GGJHPICOAOI, float CHOANACKLCA);

	private const string IBHODKNHAPH = "BehaviourPuppet";

	[PCJDMNDKGFL("Collision And Recovery")]
	public MasterProps masterProps = new MasterProps();

	[Tooltip("Will ground the target to those layers when getting up.")]
	public LayerMask groundLayers;

	[Tooltip("Will unpin the muscles that collide with those layers.")]
	public LayerMask collisionLayers;

	[Tooltip("The collision impulse sqrMagnitude threshold under which collisions will be ignored.")]
	public float collisionThreshold;

	public Weight collisionResistance = new Weight(3f, "Smaller value means more unpinning from collisions so the characters get knocked out more easily. If using a curve, the value will be evaluated by each muscle's target velocity magnitude. This can be used to make collision resistance higher while the character moves or animates faster.");

	[Tooltip("Multiplies collision resistance for the specified layers.")]
	public CollisionResistanceMultiplier[] collisionResistanceMultipliers;

	[Range(1f, 30f)]
	[Tooltip("An optimisation. Will only process up to this number of collisions per physics step.")]
	public int maxCollisions = 30;

	[Tooltip("How fast will the muscles of this group regain their pin weight?")]
	[Range(0.001f, 10f)]
	public float regainPinSpeed = 1f;

	[Tooltip("'Boosting' is a term used for making muscles temporarily immune to collisions and/or deal more damage to the muscles of other characters. That is done by increasing Muscle.State.immunity and Muscle.State.impulseMlp. For example when you set muscle.state.immunity to 1, boostFalloff will determine how fast this value will fall back to normal (0). Use BehaviourPuppet.BoostImmunity() and BehaviourPuppet.BoostImpulseMlp() for boosting from your own scripts. It is helpful for making the puppet stronger and deliever more punch while playing a melee hitting/kicking animation.")]
	public float boostFalloff = 1f;

	[Tooltip("The default muscle properties. If there are no 'Group Overrides', this will be used for all muscles.")]
	[PCJDMNDKGFL("Muscle Group Properties")]
	public MuscleProps defaults;

	[Tooltip("Overriding default muscle properties for some muscle groups (for example making the feet stiffer or the hands looser).")]
	public MusclePropsGroup[] groupOverrides;

	[Tooltip("If the distance from the muscle to its target is larger than this value, the character will be knocked out.")]
	[Range(0.001f, 10f)]
	[PCJDMNDKGFL("Losing Balance")]
	public float knockOutDistance = 1f;

	[Tooltip("Smaller value makes the muscles weaker when the puppet is knocked out.")]
	[Range(0f, 1f)]
	public float unpinnedMuscleWeightMlp = 0.3f;

	[Tooltip("Most character controllers apply supernatural accelerations to characters when changing running direction or jumping. It will require major pinning forces to be applied on the ragdoll to keep up with that acceleration. When a puppet collides with something at that point and is unpinned, those forces might shoot the puppet off to space. This variable limits the velocity of the ragdoll's Rigidbodies when the puppet is unpinned.")]
	public float maxRigidbodyVelocity = 10f;

	[Tooltip("If a muscle has drifted farther than 'Knock Out Distance', will only unpin the puppet if its pin weight is less than this value. Lowering this value will make puppets less likely to lose balance on minor collisions.")]
	[Range(0f, 1f)]
	public float pinWeightThreshold = 1f;

	[Tooltip("If false, will not unbalance the puppet by muscles that have their pin weight set to 0 in PuppetMaster muscle settings.")]
	public bool unpinnedMuscleKnockout = true;

	[Tooltip("If true, all muscles of the 'Prop' group will be detached from the puppet when it loses balance.")]
	public bool dropProps;

	[Tooltip("If true, GetUp state will be triggerred automatically after 'Get Up Delay' and when the velocity of the hip muscle is less than 'Max Get Up Velocity'.")]
	[PCJDMNDKGFL("Getting Up")]
	public bool canGetUp = true;

	[Tooltip("Minimum delay for getting up after loosing balance. After that time has passed, will wait for the velocity of the hip muscle to come down below 'Max Get Up Velocity' and then switch to the GetUp state.")]
	public float getUpDelay = 5f;

	[Tooltip("The duration of blending the animation target from the ragdoll pose to the getting up animation once the GetUp state has been triggered.")]
	public float blendToAnimationTime = 0.2f;

	[Tooltip("Will not get up before the velocity of the hip muscle has come down to this value.")]
	public float maxGetUpVelocity = 0.3f;

	[Tooltip("The duration of the 'GetUp' state after which it switches to the 'Puppetä state.")]
	public float minGetUpDuration = 1f;

	[Tooltip("Collision resistance multiplier while in the GetUp state. Increasing this will prevent the character from loosing balance again immediatelly after going from Unpinned to GetUp state.")]
	public float getUpCollisionResistanceMlp = 2f;

	[Tooltip("Regain pin weight speed multiplier while in the GetUp state. Increasing this will prevent the character from loosing balance again immediatelly after going from Unpinned to GetUp state.")]
	public float getUpRegainPinSpeedMlp = 2f;

	[Tooltip("Knock out distance multiplier while in the GetUp state. Increasing this will prevent the character from loosing balance again immediatelly after going from Unpinned to GetUp state.")]
	public float getUpKnockOutDistanceMlp = 10f;

	[Tooltip("Offset of the target character (in character rotation space) from the hip bone when initiating getting up animation from a prone pose. Tweak this value if your character slides a bit when starting to get up.")]
	public Vector3 getUpOffsetProne;

	[Tooltip("Offset of the target character (in character rotation space) from the hip bone when initiating getting up animation from a supine pose. Tweak this value if your character slides a bit when starting to get up.")]
	public Vector3 getUpOffsetSupine;

	[Tooltip("If enabled, onGetUpProne will be called when laying on the right side and onGetUpSupine when on the left side.")]
	public bool isQuadruped;

	[PCJDMNDKGFL("Events")]
	[Tooltip("Called when the character starts getting up from a prone pose (facing down) or from the right side when 'Is Quadruped' is enabled.")]
	public PuppetEvent onGetUpProne;

	[Tooltip("Called when the character starts getting up from a supine pose (facing up) or from the left side when 'Is Quadruped' is enabled.")]
	public PuppetEvent onGetUpSupine;

	[Tooltip("Called when the character is knocked out (loses balance). Doesn't matter from which state.")]
	public PuppetEvent onLoseBalance;

	[Tooltip("Called when the character is knocked out (loses balance) only from the normal Puppet state.")]
	public PuppetEvent onLoseBalanceFromPuppet;

	[Tooltip("Called when the character is knocked out (loses balance) only from the GetUp state.")]
	public PuppetEvent onLoseBalanceFromGetUp;

	[Tooltip("Called when the character has fully recovered and switched to the Puppet state.")]
	public PuppetEvent onRegainBalance;

	public EPHANOOLLCO OnCollision;

	public PEPDIMIDLCG OnCollisionImpulse;

	[CompilerGenerated]
	private State DFNMJOMMJLO__BackingField;

	[HideInInspector]
	public bool canMoveTarget = true;

	private float IPGKGCNFJHJ;

	private float MHHDHFKGADK;

	private Vector3 KGIJDBPMMFP;

	private Vector3 FBANEDNGFKC;

	private float ADFGIJBIBMD;

	private bool NJHLIHCIMNE;

	private NormalMode DDIICHEHJOL;

	private int AMCEJIAIOJP;

	private bool KDPLFPOLJHG;

	private float OAMCONJIEBN;

	private float KLDKOMMBJMG;

	private bool MJDEAKIBCBO;

	private bool CIKLGMLABAB;

	private bool FPHBBHACMKG;

	private MuscleCollisionBroadcaster BEHNOCIMPNN;

	[CompilerGenerated]
	private Vector3 PGDLPOPANMH__BackingField;

	private bool FBBJBENONOP;

	public State DCNCKLOKFJM
	{
		[CompilerGenerated]
		get
		{
			return DFNMJOMMJLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DFNMJOMMJLO__BackingField = value;
		}
	}

	public Vector3 IOJBOCKLKKM
	{
		[CompilerGenerated]
		get
		{
			return PGDLPOPANMH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PGDLPOPANMH__BackingField = value;
		}
	}

	public void OPOPBICIDHK(int CLCLPKCGMOD, float FOAAPBEMMGH, float KELELGABOAD, float JHAGGAIEEKP)
	{
		FPHBBHACMKG = true;
		for (int i = 0; i < puppetMaster.muscles.Length; i++)
		{
			float num = DPIFDIHJHMI(i, CLCLPKCGMOD, KELELGABOAD, JHAGGAIEEKP);
			OPOPBICIDHK(i, FOAAPBEMMGH * num);
		}
	}

	private float IJJOFPCJJLP(JBOBCMHHCCC GGJHPICOAOI, ref float HPKKFCLCLAO)
	{
		float sqrMagnitude = GGJHPICOAOI.BMALJDGNHOM.impulse.sqrMagnitude;
		sqrMagnitude /= puppetMaster.muscles[GGJHPICOAOI.CLCLPKCGMOD].rigidbody.mass;
		sqrMagnitude *= 0.3f;
		CollisionResistanceMultiplier[] array = collisionResistanceMultipliers;
		for (int i = 0; i < array.Length; i++)
		{
			CollisionResistanceMultiplier collisionResistanceMultiplier = array[i];
			if (PEMJKOEHKGK.IFJABGMAMOB(collisionResistanceMultiplier.layers, GGJHPICOAOI.BMALJDGNHOM.collider.gameObject.layer))
			{
				sqrMagnitude = ((!(collisionResistanceMultiplier.multiplier <= 0f)) ? (sqrMagnitude / collisionResistanceMultiplier.multiplier) : float.PositiveInfinity);
				HPKKFCLCLAO = collisionResistanceMultiplier.collisionThreshold;
				break;
			}
		}
		return sqrMagnitude;
	}

	public void BGLEDLICCJC()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < -65)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public override void BMKHCNDHGIL()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < -65)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	private float DPIFDIHJHMI(int LMOJOLOLOCJ, int CLCLPKCGMOD, float MKEPEODKFIJ, float PFFNFNPIFPD, float BKMBPDGEEPI)
	{
		float num = DPIFDIHJHMI(LMOJOLOLOCJ, CLCLPKCGMOD, MKEPEODKFIJ, PFFNFNPIFPD);
		if (BKMBPDGEEPI > 0f && LMOJOLOLOCJ != CLCLPKCGMOD && FBKDNCFHBOL(puppetMaster.muscles[LMOJOLOLOCJ].props.group, puppetMaster.muscles[CLCLPKCGMOD].props.group))
		{
			num = Mathf.Max(num, BKMBPDGEEPI);
		}
		return num;
	}

	public void BHFPNODCEPB(int CLCLPKCGMOD, float JBHOAACNMCL, float KELELGABOAD, float JHAGGAIEEKP)
	{
		FPHBBHACMKG = true;
		for (int i = 0; i < puppetMaster.muscles.Length; i++)
		{
			float num = DPIFDIHJHMI(i, CLCLPKCGMOD, KELELGABOAD, JHAGGAIEEKP);
			BHFPNODCEPB(i, JBHOAACNMCL * num);
		}
	}

	private MuscleProps OFCCMEAFEEN(Muscle.Group NLNIODAMACF)
	{
		MusclePropsGroup[] array = groupOverrides;
		for (int i = 0; i < array.Length; i++)
		{
			MusclePropsGroup musclePropsGroup = array[i];
			Muscle.Group[] groups = musclePropsGroup.groups;
			for (int j = 0; j < groups.Length; j++)
			{
				if (groups[j] == NLNIODAMACF)
				{
					return musclePropsGroup.props;
				}
			}
		}
		return defaults;
	}

	public void JIMKMHMFGBN(bool INJLPKPFBIK)
	{
		Muscle[] muscles = puppetMaster.muscles;
		foreach (Muscle gGJHPICOAOI in muscles)
		{
			JIMKMHMFGBN(gGJHPICOAOI, INJLPKPFBIK);
		}
	}

	public override void JECFPPBGIOL(Muscle GGJHPICOAOI)
	{
		base.JECFPPBGIOL(GGJHPICOAOI);
		if (GGJHPICOAOI == puppetMaster.muscles[0])
		{
			LPPAJJGAGKC(State.Puppet);
		}
		float num = ((DCNCKLOKFJM == State.Puppet) ? 1f : 0f);
		GGJHPICOAOI.state.NKBIPFFAAFI = num;
		GGJHPICOAOI.state.IKEEMGOLNHB = num;
		GGJHPICOAOI.state.MBGALDIPGEM = num;
		GGJHPICOAOI.state.CEPBEACNMEN = 1f;
		GGJHPICOAOI.state.KGJIDPEBCLK = 1f;
		JIMKMHMFGBN(GGJHPICOAOI, DCNCKLOKFJM == State.Unpinned);
	}

	public void BHFPNODCEPB(float JBHOAACNMCL)
	{
		FPHBBHACMKG = true;
		if (!(JBHOAACNMCL < 0f))
		{
			for (int i = 0; i < puppetMaster.muscles.Length; i++)
			{
				BHFPNODCEPB(i, JBHOAACNMCL);
			}
		}
	}

	public void MBEFKIIOBOE(int CLCLPKCGMOD, float FLEPEEDINAF)
	{
		if (CLCLPKCGMOD < puppetMaster.muscles.Length)
		{
			MuscleProps muscleProps = OFCCMEAFEEN(puppetMaster.muscles[CLCLPKCGMOD].props.group);
			for (int i = 0; i < puppetMaster.muscles.Length; i++)
			{
				FGEDJLCFCEI(i, FLEPEEDINAF * DPIFDIHJHMI(i, CLCLPKCGMOD, muscleProps.unpinParents, muscleProps.unpinChildren, muscleProps.unpinGroup));
			}
			CIKLGMLABAB = true;
		}
	}

	private void OnDrawGizmosSelected()
	{
		for (int i = 0; i < groupOverrides.Length; i++)
		{
			groupOverrides[i].name = string.Empty;
			if (groupOverrides[i].groups.Length == 0)
			{
				continue;
			}
			for (int j = 0; j < groupOverrides[i].groups.Length; j++)
			{
				if (j > 0)
				{
					groupOverrides[i].name += ", ";
				}
				groupOverrides[i].name += groupOverrides[i].groups[j];
			}
		}
	}

	protected void LIMFMCJBDBH(Quaternion LLKOLAIIBDB)
	{
		if (canMoveTarget)
		{
			puppetMaster.targetRoot.rotation = LLKOLAIIBDB;
		}
	}

	protected override void DFFODAOPDON()
	{
		CollisionResistanceMultiplier[] array = collisionResistanceMultipliers;
		for (int i = 0; i < array.Length; i++)
		{
			if ((int)array[i].layers == 0)
			{
				Debug.LogWarning("BehaviourPuppet has a Collision Resistance Multiplier that's layers is set to Nothing. Please add some layers.", transform);
			}
		}
		int num = 0;
		Muscle[] muscles = puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (muscle.joint.gameObject.layer == puppetMaster.targetRoot.gameObject.layer)
			{
				Debug.LogError("One of the ragdoll bones is on the same layer as the animated character. This might make the ragdoll collide with the character controller.");
			}
			if (!Physics.GetIgnoreLayerCollision(muscle.joint.gameObject.layer, puppetMaster.targetRoot.gameObject.layer))
			{
				Debug.LogError("The ragdoll layer (" + muscle.joint.gameObject.layer + ") and the character controller layer (" + puppetMaster.targetRoot.gameObject.layer + ") are not set to ignore each other in Edit/Project Settings/Physics/Layer Collision Matrix. This might cause the ragdoll bones to collide with the character controller.");
			}
			if (muscle.props.group == Muscle.Group.Hips)
			{
				num++;
			}
			if (num > 1)
			{
				Debug.LogError("BehaviourPuppet found more than 1 muscle with 'Hips' group. Please expand the 'Muscles' array on the bottom of PuppetMaster and assign all muscles to the appropriate groups.", transform);
			}
		}
		KGIJDBPMMFP = Quaternion.Inverse(puppetMaster.muscles[0].transform.rotation) * puppetMaster.targetRoot.forward;
		FBANEDNGFKC = Quaternion.Inverse(puppetMaster.muscles[0].transform.rotation) * puppetMaster.targetRoot.up;
		DCNCKLOKFJM = State.Unpinned;
		KDPLFPOLJHG = true;
	}

	protected override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		APEGKGDLNBF = DCNCKLOKFJM != State.Puppet;
		if (!puppetMaster.CBEPJGGIKFO)
		{
			return;
		}
		if (masterProps.normalMode != DDIICHEHJOL)
		{
			if (DDIICHEHJOL == NormalMode.Unmapped)
			{
				Muscle[] muscles = puppetMaster.muscles;
				for (int i = 0; i < muscles.Length; i++)
				{
					muscles[i].state.KGJIDPEBCLK = 1f;
				}
			}
			if (DDIICHEHJOL == NormalMode.Kinematic && puppetMaster.mode == PuppetMaster.Mode.Kinematic)
			{
				puppetMaster.mode = PuppetMaster.Mode.Active;
			}
			DDIICHEHJOL = masterProps.normalMode;
		}
		switch (masterProps.normalMode)
		{
		case NormalMode.Unmapped:
			if (puppetMaster.JLDANEKNAAH)
			{
				bool BHPNAHLMIHE = puppetMaster.pinWeight < 1f;
				for (int j = 0; j < puppetMaster.muscles.Length; j++)
				{
					ALLBEKMLIIA(j, ref BHPNAHLMIHE, PHLIBECGKMO);
				}
			}
			break;
		case NormalMode.Kinematic:
			if (OBNJMHCDLAO())
			{
				puppetMaster.mode = PuppetMaster.Mode.Kinematic;
			}
			break;
		}
	}

	private void IAJOOEPBCPK()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page10.html");
	}

	public void LPPAJJGAGKC(State BLDCAGLHICC)
	{
		if (DCNCKLOKFJM == BLDCAGLHICC)
		{
			return;
		}
		switch (BLDCAGLHICC)
		{
		case State.Puppet:
			puppetMaster.BIAJCNLCOEC();
			IPGKGCNFJHJ = 0f;
			MHHDHFKGADK = 0f;
			CIKLGMLABAB = false;
			if (DCNCKLOKFJM == State.Unpinned)
			{
				Muscle[] muscles = puppetMaster.muscles;
				foreach (Muscle muscle2 in muscles)
				{
					if (!muscle2.state.OKOMGEOFHIP)
					{
						muscle2.state.NKBIPFFAAFI = 1f;
						muscle2.state.IKEEMGOLNHB = 1f;
						muscle2.state.PADGFNOEJIF = 0f;
						muscle2.positionOffset = Vector3.zero;
						JIMKMHMFGBN(muscle2, INJLPKPFBIK: false);
					}
				}
			}
			DCNCKLOKFJM = State.Puppet;
			if (KDPLFPOLJHG)
			{
				onRegainBalance.BHJJHABHLIL(puppetMaster);
				if (onRegainBalance.switchBehaviour)
				{
					return;
				}
			}
			break;
		case State.Unpinned:
		{
			IPGKGCNFJHJ = 0f;
			MHHDHFKGADK = 0f;
			ADFGIJBIBMD = 0f;
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle3 in muscles)
			{
				if (FPHBBHACMKG)
				{
					muscle3.state.JBHOAACNMCL = 0f;
				}
				if (maxRigidbodyVelocity != float.PositiveInfinity)
				{
					muscle3.rigidbody.velocity = Vector3.ClampMagnitude(muscle3.rigidbody.velocity, maxRigidbodyVelocity);
					muscle3.mappedVelocity = Vector3.ClampMagnitude(muscle3.mappedVelocity, maxRigidbodyVelocity);
				}
				JIMKMHMFGBN(muscle3, INJLPKPFBIK: true);
			}
			if (dropProps)
			{
				FBBJBENONOP = true;
			}
			muscles = puppetMaster.muscles;
			foreach (Muscle muscle4 in muscles)
			{
				if (!muscle4.state.OKOMGEOFHIP)
				{
					muscle4.state.IKEEMGOLNHB = (puppetMaster.CBEPJGGIKFO ? unpinnedMuscleWeightMlp : puppetMaster.stateSettings.deadMuscleWeight);
				}
			}
			onLoseBalance.BHJJHABHLIL(puppetMaster, puppetMaster.CBEPJGGIKFO);
			if (onLoseBalance.switchBehaviour)
			{
				DCNCKLOKFJM = State.Unpinned;
				return;
			}
			if (DCNCKLOKFJM == State.Puppet)
			{
				onLoseBalanceFromPuppet.BHJJHABHLIL(puppetMaster, puppetMaster.CBEPJGGIKFO);
				if (onLoseBalanceFromPuppet.switchBehaviour)
				{
					DCNCKLOKFJM = State.Unpinned;
					return;
				}
			}
			else
			{
				onLoseBalanceFromGetUp.BHJJHABHLIL(puppetMaster, puppetMaster.CBEPJGGIKFO);
				if (onLoseBalanceFromGetUp.switchBehaviour)
				{
					DCNCKLOKFJM = State.Unpinned;
					return;
				}
			}
			muscles = puppetMaster.muscles;
			for (int i = 0; i < muscles.Length; i++)
			{
				muscles[i].state.NKBIPFFAAFI = 0f;
			}
			break;
		}
		case State.GetUp:
		{
			IPGKGCNFJHJ = 0f;
			MHHDHFKGADK = 0f;
			CIKLGMLABAB = false;
			bool flag = EDKMIHHGNPD();
			DCNCKLOKFJM = State.GetUp;
			if (flag)
			{
				onGetUpProne.BHJJHABHLIL(puppetMaster);
				if (onGetUpProne.switchBehaviour)
				{
					return;
				}
			}
			else
			{
				onGetUpSupine.BHJJHABHLIL(puppetMaster);
				if (onGetUpSupine.switchBehaviour)
				{
					return;
				}
			}
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (!muscle.state.OKOMGEOFHIP)
				{
					JIMKMHMFGBN(muscle, INJLPKPFBIK: false);
				}
			}
			if (isQuadruped)
			{
				Vector3 tangent = puppetMaster.muscles[0].rigidbody.rotation * KGIJDBPMMFP;
				Vector3 normal = puppetMaster.targetRoot.up;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				LIMFMCJBDBH(Quaternion.LookRotation(tangent, puppetMaster.targetRoot.up));
			}
			else
			{
				Vector3 tangent2 = puppetMaster.muscles[0].rigidbody.rotation * FBANEDNGFKC;
				Vector3 normal2 = puppetMaster.targetRoot.up;
				Vector3.OrthoNormalize(ref normal2, ref tangent2);
				LIMFMCJBDBH(Quaternion.LookRotation(flag ? tangent2 : (-tangent2), puppetMaster.targetRoot.up));
			}
			puppetMaster.BIAJCNLCOEC();
			Vector3 vector = (flag ? getUpOffsetProne : getUpOffsetSupine);
			BEBOLANCMKI(puppetMaster.muscles[0].rigidbody.position + puppetMaster.targetRoot.rotation * vector);
			BBFLGPDAIAP(groundLayers);
			IOJBOCKLKKM = puppetMaster.targetRoot.position;
			ADFGIJBIBMD = 1f;
			NJHLIHCIMNE = false;
			break;
		}
		}
		DCNCKLOKFJM = BLDCAGLHICC;
	}

	private float DPIFDIHJHMI(int LMOJOLOLOCJ, int CLCLPKCGMOD, float MKEPEODKFIJ, float PFFNFNPIFPD)
	{
		if (LMOJOLOLOCJ == CLCLPKCGMOD)
		{
			return 1f;
		}
		bool b = puppetMaster.muscles[CLCLPKCGMOD].childFlags[LMOJOLOLOCJ];
		return Mathf.Pow(p: puppetMaster.muscles[CLCLPKCGMOD].kinshipDegrees[LMOJOLOLOCJ], f: b ? PFFNFNPIFPD : MKEPEODKFIJ);
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/class_root_motion_1_1_dynamics_1_1_behaviour_puppet.html");
	}

	protected override void LCJFGKEAGAM(float PHLIBECGKMO)
	{
		if (!enabled)
		{
			return;
		}
		if (!puppetMaster.HMHBMJMJJBJ && DCNCKLOKFJM == State.Unpinned && puppetMaster.JLDANEKNAAH && !puppetMaster.CNCHJCGJPNG && !puppetMaster.muscles[0].state.OKOMGEOFHIP && puppetMaster.muscles[0].state.KGJIDPEBCLK >= 1f)
		{
			BEBOLANCMKI(puppetMaster.muscles[0].rigidbody.position);
			BBFLGPDAIAP(groundLayers);
			IOJBOCKLKKM = puppetMaster.targetRoot.position;
		}
		if ((DCNCKLOKFJM == State.GetUp && MHHDHFKGADK < minGetUpDuration * 0.1f) || ADFGIJBIBMD > 0f)
		{
			Vector3 vector = Vector3.Project(puppetMaster.targetRoot.position - IOJBOCKLKKM, puppetMaster.targetRoot.up);
			IOJBOCKLKKM += vector;
			BEBOLANCMKI(IOJBOCKLKKM);
		}
		if (ADFGIJBIBMD > 0f)
		{
			ADFGIJBIBMD = Mathf.MoveTowards(ADFGIJBIBMD, 0f, PHLIBECGKMO);
			if (ADFGIJBIBMD < 0.01f)
			{
				ADFGIJBIBMD = 0f;
			}
			puppetMaster.GLOEMJJEBPG(BCGPHILMBND.MAGMGALDGAJ(ADFGIJBIBMD, InterpolationMode.InOutCubic));
		}
		NJHLIHCIMNE = true;
	}

	public override void KFKADENNJKO()
	{
		MJDEAKIBCBO = false;
		if (DCNCKLOKFJM == State.Unpinned)
		{
			MHHDHFKGADK = float.PositiveInfinity;
			IPGKGCNFJHJ = float.PositiveInfinity;
			ADFGIJBIBMD = 0f;
			Muscle[] muscles = puppetMaster.muscles;
			for (int i = 0; i < muscles.Length; i++)
			{
				muscles[i].state.NKBIPFFAAFI = 0f;
			}
		}
	}

	private bool FBKDNCFHBOL(Muscle.Group KNPKJFPGOLK, Muscle.Group GMMDNPFCBGD)
	{
		if (KNPKJFPGOLK == GMMDNPFCBGD)
		{
			return true;
		}
		MusclePropsGroup[] array = groupOverrides;
		for (int i = 0; i < array.Length; i++)
		{
			MusclePropsGroup musclePropsGroup = array[i];
			Muscle.Group[] groups = musclePropsGroup.groups;
			for (int j = 0; j < groups.Length; j++)
			{
				if (groups[j] != KNPKJFPGOLK)
				{
					continue;
				}
				Muscle.Group[] groups2 = musclePropsGroup.groups;
				for (int k = 0; k < groups2.Length; k++)
				{
					if (groups2[k] == GMMDNPFCBGD)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override void CNGKDLMDFFH(Muscle GGJHPICOAOI)
	{
		base.CNGKDLMDFFH(GGJHPICOAOI);
		JIMKMHMFGBN(GGJHPICOAOI, INJLPKPFBIK: true);
	}

	private void FGEDJLCFCEI(int CLCLPKCGMOD, float FLEPEEDINAF)
	{
		if (!(FLEPEEDINAF <= 0f) && !(puppetMaster.muscles[CLCLPKCGMOD].state.JBHOAACNMCL >= 1f))
		{
			MuscleProps muscleProps = OFCCMEAFEEN(puppetMaster.muscles[CLCLPKCGMOD].props.group);
			float num = 1f;
			if (DCNCKLOKFJM == State.GetUp)
			{
				num = Mathf.Lerp(getUpCollisionResistanceMlp, 1f, puppetMaster.muscles[CLCLPKCGMOD].state.NKBIPFFAAFI);
			}
			float num2 = ((collisionResistance.mode == Weight.Mode.Float) ? collisionResistance.floatValue : collisionResistance.BDCJABPHONE(puppetMaster.muscles[CLCLPKCGMOD].targetVelocity.magnitude));
			float num3 = FLEPEEDINAF / (muscleProps.collisionResistance * num2 * num);
			num3 *= 1f - puppetMaster.muscles[CLCLPKCGMOD].state.JBHOAACNMCL;
			if (!puppetMaster.muscles[CLCLPKCGMOD].state.OKOMGEOFHIP)
			{
				puppetMaster.muscles[CLCLPKCGMOD].state.NKBIPFFAAFI = Mathf.Max(puppetMaster.muscles[CLCLPKCGMOD].state.NKBIPFFAAFI - num3, muscleProps.minPinWeight);
			}
		}
	}

	protected override void PAEMALJELEO(float PHLIBECGKMO)
	{
		AMCEJIAIOJP = 0;
		if (FBBJBENONOP)
		{
			OOPPFJEIKMJ();
			PropMuscle[] propMuscles = puppetMaster.propMuscles;
			for (int i = 0; i < propMuscles.Length; i++)
			{
				propMuscles[i].currentProp = null;
			}
			FBBJBENONOP = false;
		}
		if (!puppetMaster.JLDANEKNAAH && !puppetMaster.LPNJIKILCKK)
		{
			LPPAJJGAGKC(State.Puppet);
			return;
		}
		if (!puppetMaster.CBEPJGGIKFO)
		{
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (!muscle.state.OKOMGEOFHIP)
				{
					muscle.state.NKBIPFFAAFI = 0f;
					muscle.state.KGJIDPEBCLK = Mathf.MoveTowards(muscle.state.KGJIDPEBCLK, 1f, PHLIBECGKMO * 5f);
				}
			}
			return;
		}
		if (FPHBBHACMKG)
		{
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle2 in muscles)
			{
				if (!muscle2.state.OKOMGEOFHIP)
				{
					muscle2.state.JBHOAACNMCL = Mathf.MoveTowards(muscle2.state.JBHOAACNMCL, 0f, PHLIBECGKMO * boostFalloff);
					muscle2.state.FOAAPBEMMGH = Mathf.Lerp(muscle2.state.FOAAPBEMMGH, 1f, PHLIBECGKMO * boostFalloff);
				}
			}
		}
		if (DCNCKLOKFJM == State.Unpinned)
		{
			IPGKGCNFJHJ += PHLIBECGKMO;
			if (IPGKGCNFJHJ >= getUpDelay && canGetUp && !MJDEAKIBCBO && puppetMaster.muscles[0].rigidbody.velocity.magnitude < maxGetUpVelocity)
			{
				LPPAJJGAGKC(State.GetUp);
				return;
			}
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle3 in muscles)
			{
				if (!muscle3.state.OKOMGEOFHIP)
				{
					muscle3.state.NKBIPFFAAFI = 0f;
					muscle3.state.KGJIDPEBCLK = Mathf.MoveTowards(muscle3.state.KGJIDPEBCLK, 1f, PHLIBECGKMO * masterProps.mappingBlendSpeed);
				}
			}
		}
		if (DCNCKLOKFJM != State.Unpinned && !puppetMaster.GCLIJACBCMO)
		{
			if (knockOutDistance != OAMCONJIEBN)
			{
				KLDKOMMBJMG = Mathf.Sqrt(knockOutDistance);
				OAMCONJIEBN = knockOutDistance;
			}
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle4 in muscles)
			{
				MuscleProps muscleProps = OFCCMEAFEEN(muscle4.props.group);
				float num = 1f;
				if (DCNCKLOKFJM == State.GetUp)
				{
					num = Mathf.Lerp(getUpKnockOutDistanceMlp, num, muscle4.state.NKBIPFFAAFI);
				}
				float num2 = (unpinnedMuscleKnockout ? muscle4.positionOffset.sqrMagnitude : (muscle4.positionOffset.sqrMagnitude * muscle4.props.pinWeight * puppetMaster.pinWeight));
				if (puppetMaster.pinWeight < 1f)
				{
					CIKLGMLABAB = true;
				}
				float num3 = muscle4.state.NKBIPFFAAFI * muscle4.props.pinWeight * puppetMaster.pinWeight;
				if (CIKLGMLABAB && !muscle4.state.OKOMGEOFHIP && !puppetMaster.CNCHJCGJPNG && num2 > 0f && num3 <= pinWeightThreshold && num2 > muscleProps.knockOutDistance * KLDKOMMBJMG * num)
				{
					if (DCNCKLOKFJM != State.GetUp || NJHLIHCIMNE)
					{
						LPPAJJGAGKC(State.Unpinned);
					}
					return;
				}
				if (muscle4.state.OKOMGEOFHIP)
				{
					continue;
				}
				muscle4.state.IKEEMGOLNHB = Mathf.Lerp(unpinnedMuscleWeightMlp, 1f, muscle4.state.NKBIPFFAAFI);
				if (DCNCKLOKFJM == State.GetUp)
				{
					muscle4.state.PADGFNOEJIF = 0f;
				}
				if (!puppetMaster.GCLIJACBCMO)
				{
					float num4 = 1f;
					if (DCNCKLOKFJM == State.GetUp)
					{
						num4 = Mathf.Lerp(getUpRegainPinSpeedMlp, 1f, muscle4.state.NKBIPFFAAFI);
					}
					muscle4.state.NKBIPFFAAFI += PHLIBECGKMO * muscleProps.regainPinSpeed * regainPinSpeed * num4;
				}
			}
			float num5 = 1f;
			muscles = puppetMaster.muscles;
			foreach (Muscle muscle5 in muscles)
			{
				if ((muscle5.props.group == Muscle.Group.Leg || muscle5.props.group == Muscle.Group.Foot) && !muscle5.state.OKOMGEOFHIP && muscle5.state.NKBIPFFAAFI < num5)
				{
					num5 = muscle5.state.NKBIPFFAAFI;
				}
			}
			muscles = puppetMaster.muscles;
			foreach (Muscle muscle6 in muscles)
			{
				muscle6.state.NKBIPFFAAFI = Mathf.Clamp(muscle6.state.NKBIPFFAAFI, 0f, num5 * 5f);
			}
		}
		if (DCNCKLOKFJM == State.GetUp)
		{
			MHHDHFKGADK += PHLIBECGKMO;
			if (MHHDHFKGADK > minGetUpDuration)
			{
				MHHDHFKGADK = 0f;
				LPPAJJGAGKC(State.Puppet);
			}
		}
	}

	public void Reset(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		Debug.LogWarning("BehaviourPuppet.Reset has been deprecated, please use PuppetMaster.Teleport instead.");
	}

	public bool EDKMIHHGNPD()
	{
		if (isQuadruped)
		{
			return Vector3.Dot(puppetMaster.muscles[0].transform.rotation * FBANEDNGFKC, puppetMaster.targetRoot.right) > 0f;
		}
		return Vector3.Dot(puppetMaster.muscles[0].transform.rotation * KGIJDBPMMFP, puppetMaster.targetRoot.up) < 0f;
	}

	public void OPOPBICIDHK(int CLCLPKCGMOD, float FOAAPBEMMGH)
	{
		FPHBBHACMKG = true;
		puppetMaster.muscles[CLCLPKCGMOD].state.FOAAPBEMMGH = Mathf.Max(FOAAPBEMMGH, puppetMaster.muscles[CLCLPKCGMOD].state.FOAAPBEMMGH);
	}

	public void FGDIBKMDHNC(int CLCLPKCGMOD, float JBHOAACNMCL, float FOAAPBEMMGH)
	{
		FPHBBHACMKG = true;
		BHFPNODCEPB(CLCLPKCGMOD, JBHOAACNMCL);
		OPOPBICIDHK(CLCLPKCGMOD, FOAAPBEMMGH);
	}

	protected void BEBOLANCMKI(Vector3 OPADFCOKLIM)
	{
		if (canMoveTarget)
		{
			puppetMaster.targetRoot.position = OPADFCOKLIM;
		}
	}

	private void ALLBEKMLIIA(int CLCLPKCGMOD, ref bool BHPNAHLMIHE, float PHLIBECGKMO)
	{
		if (puppetMaster.muscles[CLCLPKCGMOD].state.NKBIPFFAAFI < 1f)
		{
			BHPNAHLMIHE = true;
		}
		MuscleProps muscleProps = OFCCMEAFEEN(puppetMaster.muscles[CLCLPKCGMOD].props.group);
		float target;
		if (BHPNAHLMIHE)
		{
			target = ((DCNCKLOKFJM == State.Puppet) ? muscleProps.maxMappingWeight : 1f);
		}
		else
		{
			target = muscleProps.minMappingWeight;
		}
		puppetMaster.muscles[CLCLPKCGMOD].state.KGJIDPEBCLK = Mathf.MoveTowards(puppetMaster.muscles[CLCLPKCGMOD].state.KGJIDPEBCLK, target, PHLIBECGKMO * masterProps.mappingBlendSpeed);
	}

	public void FGDIBKMDHNC(int CLCLPKCGMOD, float JBHOAACNMCL, float FOAAPBEMMGH, float KELELGABOAD, float JHAGGAIEEKP)
	{
		FPHBBHACMKG = true;
		if (KELELGABOAD <= 0f && JHAGGAIEEKP <= 0f)
		{
			FGDIBKMDHNC(CLCLPKCGMOD, JBHOAACNMCL, FOAAPBEMMGH);
			return;
		}
		for (int i = 0; i < puppetMaster.muscles.Length; i++)
		{
			float num = DPIFDIHJHMI(i, CLCLPKCGMOD, KELELGABOAD, JHAGGAIEEKP);
			FGDIBKMDHNC(i, JBHOAACNMCL * num, FOAAPBEMMGH * num);
		}
	}

	public void JIMKMHMFGBN(Muscle GGJHPICOAOI, bool INJLPKPFBIK)
	{
		MuscleProps muscleProps = OFCCMEAFEEN(GGJHPICOAOI.props.group);
		Collider[] colliders;
		if (INJLPKPFBIK)
		{
			colliders = GGJHPICOAOI.colliders;
			foreach (Collider collider in colliders)
			{
				collider.material = ((muscleProps.unpinnedMaterial != null) ? muscleProps.unpinnedMaterial : defaults.unpinnedMaterial);
				if (muscleProps.disableColliders)
				{
					collider.enabled = true;
				}
			}
			return;
		}
		colliders = GGJHPICOAOI.colliders;
		foreach (Collider collider2 in colliders)
		{
			collider2.material = ((muscleProps.puppetMaterial != null) ? muscleProps.puppetMaterial : defaults.puppetMaterial);
			if (muscleProps.disableColliders)
			{
				Vector3 inertiaTensor = GGJHPICOAOI.rigidbody.inertiaTensor;
				collider2.enabled = false;
				GGJHPICOAOI.rigidbody.inertiaTensor = inertiaTensor;
			}
		}
	}

	private bool OBNJMHCDLAO()
	{
		if (!puppetMaster.JLDANEKNAAH)
		{
			return false;
		}
		if (DCNCKLOKFJM != State.Puppet)
		{
			return false;
		}
		if (puppetMaster.CNCHJCGJPNG)
		{
			return false;
		}
		if (ADFGIJBIBMD > 0f)
		{
			return false;
		}
		if (!puppetMaster.CBEPJGGIKFO)
		{
			return false;
		}
		Muscle[] muscles = puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (!muscle.state.OKOMGEOFHIP && muscle.state.NKBIPFFAAFI < 1f)
			{
				return false;
			}
		}
		return true;
	}

	protected override string KGNDJEHCNCC()
	{
		return "BehaviourPuppet";
	}

	public void BHFPNODCEPB(int CLCLPKCGMOD, float JBHOAACNMCL)
	{
		FPHBBHACMKG = true;
		puppetMaster.muscles[CLCLPKCGMOD].state.JBHOAACNMCL = Mathf.Clamp(JBHOAACNMCL, puppetMaster.muscles[CLCLPKCGMOD].state.JBHOAACNMCL, 1f);
	}

	public override void AHLEJGHEMKM(Muscle GGJHPICOAOI)
	{
		base.AHLEJGHEMKM(GGJHPICOAOI);
		JIMKMHMFGBN(GGJHPICOAOI, INJLPKPFBIK: true);
	}

	private bool GPIJEPMACPH(Collision BMALJDGNHOM, float CHOANACKLCA)
	{
		if (masterProps.normalMode != NormalMode.Kinematic)
		{
			return false;
		}
		if (puppetMaster.mode != PuppetMaster.Mode.Kinematic)
		{
			return false;
		}
		if (CHOANACKLCA < masterProps.activateOnImpulse)
		{
			return false;
		}
		if (BMALJDGNHOM.gameObject.isStatic)
		{
			return masterProps.activateOnStaticCollisions;
		}
		return true;
	}

	public override void DJGFJEHENDC(Quaternion KNAPLIAGEJJ, Vector3 APFNHKFLFMG, Vector3 MOMKFFADDKH, bool BJLMHLMBNJC)
	{
		IOJBOCKLKKM = MOMKFFADDKH + KNAPLIAGEJJ * (IOJBOCKLKKM - MOMKFFADDKH) + APFNHKFLFMG;
		if (BJLMHLMBNJC)
		{
			ADFGIJBIBMD = 0f;
		}
	}

	public override void DDLMGGJMJMH()
	{
		MJDEAKIBCBO = true;
		Muscle[] muscles = puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (!muscle.state.OKOMGEOFHIP)
			{
				muscle.state.NKBIPFFAAFI = 0f;
				if (FPHBBHACMKG)
				{
					muscle.state.JBHOAACNMCL = 0f;
				}
				JIMKMHMFGBN(muscle, INJLPKPFBIK: true);
			}
		}
	}

	protected override void EFECIMHADGC()
	{
		DCNCKLOKFJM = State.Unpinned;
	}

	protected override void BBFLGPDAIAP(LayerMask AKPDMDMOEBL)
	{
		if (canMoveTarget)
		{
			base.BBFLGPDAIAP(AKPDMDMOEBL);
		}
	}

	protected override void HJBGILGCHND()
	{
		bool flag = true;
		if (puppetMaster.pinWeight > 0f)
		{
			Muscle[] muscles = puppetMaster.muscles;
			for (int i = 0; i < muscles.Length; i++)
			{
				if (muscles[i].state.NKBIPFFAAFI > 0.5f)
				{
					flag = false;
					break;
				}
			}
		}
		bool kDPLFPOLJHG = KDPLFPOLJHG;
		KDPLFPOLJHG = false;
		if (flag)
		{
			LPPAJJGAGKC(State.Unpinned);
		}
		else
		{
			LPPAJJGAGKC(State.Puppet);
		}
		KDPLFPOLJHG = kDPLFPOLJHG;
	}

	protected override void GENKHADAPCB(CJIOMPGICEN HCAMKFEPJJI)
	{
		if (masterProps.normalMode == NormalMode.Kinematic)
		{
			puppetMaster.mode = PuppetMaster.Mode.Active;
		}
		MBEFKIIOBOE(HCAMKFEPJJI.CLCLPKCGMOD, HCAMKFEPJJI.EILCJBCKGLE);
		puppetMaster.muscles[HCAMKFEPJJI.CLCLPKCGMOD].OBNJMHCDLAO(BHPNAHLMIHE: false);
		puppetMaster.muscles[HCAMKFEPJJI.CLCLPKCGMOD].rigidbody.AddForceAtPosition(HCAMKFEPJJI.KOIOGLNOFPH, HCAMKFEPJJI.OPADFCOKLIM);
	}

	public override void BPNHPGBLOIF(Muscle GGJHPICOAOI)
	{
		base.BPNHPGBLOIF(GGJHPICOAOI);
		JIMKMHMFGBN(GGJHPICOAOI, DCNCKLOKFJM == State.Unpinned);
	}

	public void OPOPBICIDHK(float FOAAPBEMMGH)
	{
		FPHBBHACMKG = true;
		for (int i = 0; i < puppetMaster.muscles.Length; i++)
		{
			OPOPBICIDHK(i, FOAAPBEMMGH);
		}
	}

	public void FGDIBKMDHNC(float JBHOAACNMCL, float FOAAPBEMMGH)
	{
		FPHBBHACMKG = true;
		for (int i = 0; i < puppetMaster.muscles.Length; i++)
		{
			FGDIBKMDHNC(i, JBHOAACNMCL, FOAAPBEMMGH);
		}
	}

	public override void ICECPBCCPFM()
	{
		DCNCKLOKFJM = ((puppetMaster.state != PuppetMaster.State.Alive) ? State.Unpinned : State.Puppet);
		MHHDHFKGADK = 0f;
		IPGKGCNFJHJ = 0f;
		ADFGIJBIBMD = 0f;
		NJHLIHCIMNE = false;
		MJDEAKIBCBO = puppetMaster.state != PuppetMaster.State.Alive;
		DCNCKLOKFJM = ((puppetMaster.state != PuppetMaster.State.Alive) ? State.Unpinned : State.Puppet);
		Muscle[] muscles = puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (!muscle.state.OKOMGEOFHIP)
			{
				JIMKMHMFGBN(muscle, DCNCKLOKFJM == State.Unpinned);
			}
		}
		enabled = true;
	}

	protected override void PNKJEPEFJMJ(JBOBCMHHCCC GGJHPICOAOI)
	{
		if (OnCollision != null)
		{
			OnCollision(GGJHPICOAOI);
		}
		if (!enabled || DCNCKLOKFJM == State.Unpinned || AMCEJIAIOJP > maxCollisions || !PEMJKOEHKGK.IFJABGMAMOB(collisionLayers, GGJHPICOAOI.BMALJDGNHOM.gameObject.layer) || (PEMJKOEHKGK.IFJABGMAMOB(groundLayers, GGJHPICOAOI.BMALJDGNHOM.gameObject.layer) && (DCNCKLOKFJM == State.GetUp || puppetMaster.muscles[GGJHPICOAOI.CLCLPKCGMOD].props.group == Muscle.Group.Foot)) || (masterProps.normalMode == NormalMode.Kinematic && !puppetMaster.JLDANEKNAAH && !masterProps.activateOnStaticCollisions && GGJHPICOAOI.BMALJDGNHOM.gameObject.isStatic))
		{
			return;
		}
		if (puppetMaster.muscles[GGJHPICOAOI.CLCLPKCGMOD].rigidbody.isKinematic && GGJHPICOAOI.BMALJDGNHOM.collider.attachedRigidbody != null && GGJHPICOAOI.BMALJDGNHOM.collider.attachedRigidbody.isKinematic)
		{
			if (masterProps.normalMode == NormalMode.Kinematic && puppetMaster.mode == PuppetMaster.Mode.Kinematic)
			{
				puppetMaster.mode = PuppetMaster.Mode.Active;
			}
			return;
		}
		float HPKKFCLCLAO = collisionThreshold;
		float num = IJJOFPCJJLP(GGJHPICOAOI, ref HPKKFCLCLAO);
		float num2 = ((Singleton<PuppetMasterSettings>.BJNGHCLFJAL != null) ? (1f + (float)Singleton<PuppetMasterSettings>.BJNGHCLFJAL.KIEECMFABCE * Singleton<PuppetMasterSettings>.BJNGHCLFJAL.activePuppetCollisionThresholdMlp) : 1f);
		float num3 = HPKKFCLCLAO * num2;
		if (num <= num3)
		{
			return;
		}
		AMCEJIAIOJP++;
		if (GGJHPICOAOI.BMALJDGNHOM.collider.attachedRigidbody != null)
		{
			BEHNOCIMPNN = GGJHPICOAOI.BMALJDGNHOM.collider.attachedRigidbody.GetComponent<MuscleCollisionBroadcaster>();
			if (BEHNOCIMPNN != null && BEHNOCIMPNN.muscleIndex < BEHNOCIMPNN.puppetMaster.muscles.Length)
			{
				num *= BEHNOCIMPNN.puppetMaster.muscles[BEHNOCIMPNN.muscleIndex].state.FOAAPBEMMGH;
			}
		}
		if (OnCollisionImpulse != null)
		{
			OnCollisionImpulse(GGJHPICOAOI, num);
		}
		if (GPIJEPMACPH(GGJHPICOAOI.BMALJDGNHOM, num))
		{
			puppetMaster.mode = PuppetMaster.Mode.Active;
		}
		MBEFKIIOBOE(GGJHPICOAOI.CLCLPKCGMOD, num);
	}
}
