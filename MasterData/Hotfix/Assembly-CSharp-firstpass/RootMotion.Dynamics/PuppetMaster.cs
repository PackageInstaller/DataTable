using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Puppet Master")]
[HelpURL("https://www.youtube.com/watch?v=LYusqeqHAUc")]
public class PuppetMaster : MonoBehaviour
{
	[Serializable]
	public enum Mode
	{
		Active,
		Kinematic,
		Disabled
	}

	public delegate void COAHANMKAJN();

	public delegate void PDFOIMBLALP(Muscle DOMHJPOHDJA);

	[Serializable]
	public enum UpdateMode
	{
		Normal,
		AnimatePhysics,
		FixedUpdate
	}

	[Serializable]
	public enum State
	{
		Alive,
		Dead,
		Frozen
	}

	[Serializable]
	public struct StateSettings(float ACGHPBFNMJL, float HOIEPODADLE = 0.01f, float MIPNLODELFM = 2f, float LJDHANHMDAH = 0.02f, bool LBPFINGCEHG = false, bool EAGDDKMOHGE = true, bool HKEFCNMHGMC = true)
	{
		[Tooltip("How much does it take to weigh out muscle weight to deadMuscleWeight?")]
		public float killDuration = ACGHPBFNMJL;

		[Tooltip("The muscle weight mlp while the puppet is Dead.")]
		public float deadMuscleWeight = HOIEPODADLE;

		[Tooltip("The muscle damper add while the puppet is Dead.")]
		public float deadMuscleDamper = MIPNLODELFM;

		[Tooltip("The max square velocity of the ragdoll bones for freezing the puppet.")]
		public float maxFreezeSqrVelocity = LJDHANHMDAH;

		[Tooltip("If true, PuppetMaster, all its behaviours and the ragdoll will be destroyed when the puppet is frozen.")]
		public bool freezePermanently = LBPFINGCEHG;

		[Tooltip("If true, will enable angular limits when killing the puppet.")]
		public bool enableAngularLimitsOnKill = EAGDDKMOHGE;

		[Tooltip("If true, will enable internal collisions when killing the puppet.")]
		public bool enableInternalCollisionsOnKill = HKEFCNMHGMC;

		public static StateSettings Default => new StateSettings(1f);
	}

	[CompilerGenerated]
	private sealed class PJLKHAFJNOF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMaster _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC4*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC4*/;
			}
		}

		[DebuggerHidden]
		public PJLKHAFJNOF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PuppetMaster puppetMaster = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				Muscle[] muscles = puppetMaster.muscles;
				foreach (Muscle muscle in muscles)
				{
					if (!muscle.state.OKOMGEOFHIP)
					{
						muscle.GGMBBFPLMHH();
					}
				}
				muscles = puppetMaster.muscles;
				foreach (Muscle muscle2 in muscles)
				{
					if (!muscle2.state.OKOMGEOFHIP)
					{
						muscle2.rigidbody.gameObject.SetActive(value: true);
						muscle2.OBNJMHCDLAO(BHPNAHLMIHE: false);
						muscle2.rigidbody.WakeUp();
						muscle2.rigidbody.velocity = muscle2.mappedVelocity;
						muscle2.rigidbody.angularVelocity = muscle2.mappedAngularVelocity;
					}
				}
				puppetMaster.JCCAAGDJPLA();
				muscles = puppetMaster.muscles;
				foreach (Muscle muscle3 in muscles)
				{
					if (!muscle3.state.OKOMGEOFHIP)
					{
						muscle3.MIJIAMFGIAD();
					}
				}
				puppetMaster.DIIELFEDCEA();
				if (!(puppetMaster.blendTime > 0f))
				{
					puppetMaster.HMHJJJNECNA = 1f;
					goto IL_0167;
				}
			}
			if (puppetMaster.HMHJJJNECNA < 1f)
			{
				puppetMaster.HMHJJJNECNA = Mathf.Clamp(puppetMaster.HMHJJJNECNA + Time.deltaTime / puppetMaster.blendTime, 0f, 1f);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0167;
			IL_0167:
			puppetMaster.GCDMJNOIPGI = Mode.Active;
			puppetMaster.LPNJIKILCKK = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class OHCJIJMIGMM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMaster _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}
		}

		[DebuggerHidden]
		public OHCJIJMIGMM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PuppetMaster puppetMaster = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				Muscle[] muscles = puppetMaster.muscles;
				foreach (Muscle muscle in muscles)
				{
					if (!muscle.state.OKOMGEOFHIP)
					{
						muscle.OBNJMHCDLAO(BHPNAHLMIHE: false);
						muscle.rigidbody.WakeUp();
						muscle.rigidbody.velocity = muscle.mappedVelocity;
						muscle.rigidbody.angularVelocity = muscle.mappedAngularVelocity;
					}
				}
				muscles = puppetMaster.muscles;
				foreach (Muscle muscle2 in muscles)
				{
					if (!muscle2.state.OKOMGEOFHIP)
					{
						muscle2.MIJIAMFGIAD();
					}
				}
				puppetMaster.DIIELFEDCEA();
				if (!(puppetMaster.blendTime > 0f))
				{
					puppetMaster.HMHJJJNECNA = 1f;
					goto IL_0120;
				}
			}
			if (puppetMaster.HMHJJJNECNA < 1f)
			{
				puppetMaster.HMHJJJNECNA = Mathf.Clamp(puppetMaster.HMHJJJNECNA + Time.deltaTime / puppetMaster.blendTime, 0f, 1f);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0120;
			IL_0120:
			puppetMaster.GCDMJNOIPGI = Mode.Active;
			puppetMaster.LPNJIKILCKK = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class OBBBIEJALKL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMaster _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCA*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCA*/;
			}
		}

		[DebuggerHidden]
		public OBBBIEJALKL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PuppetMaster puppetMaster = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				if (!(puppetMaster.blendTime > 0f))
				{
					puppetMaster.HMHJJJNECNA = 0f;
					goto IL_0081;
				}
			}
			if (puppetMaster.HMHJJJNECNA > 0f)
			{
				puppetMaster.HMHJJJNECNA = Mathf.Max(puppetMaster.HMHJJJNECNA - Time.deltaTime / puppetMaster.blendTime, 0f);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0081;
			IL_0081:
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (!muscle.state.OKOMGEOFHIP)
				{
					muscle.rigidbody.gameObject.SetActive(value: false);
				}
			}
			puppetMaster.GCDMJNOIPGI = Mode.Disabled;
			puppetMaster.LPNJIKILCKK = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class APEIMPPOCIH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMaster _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
			}
		}

		[DebuggerHidden]
		public APEIMPPOCIH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PuppetMaster puppetMaster = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				if (!(puppetMaster.blendTime > 0f))
				{
					puppetMaster.HMHJJJNECNA = 0f;
					goto IL_0081;
				}
			}
			if (puppetMaster.HMHJJJNECNA > 0f)
			{
				puppetMaster.HMHJJJNECNA = Mathf.Max(puppetMaster.HMHJJJNECNA - Time.deltaTime / puppetMaster.blendTime, 0f);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0081;
			IL_0081:
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (!muscle.state.OKOMGEOFHIP)
				{
					muscle.OBNJMHCDLAO(BHPNAHLMIHE: true);
				}
			}
			muscles = puppetMaster.muscles;
			foreach (Muscle muscle2 in muscles)
			{
				if (!muscle2.state.OKOMGEOFHIP)
				{
					muscle2.MIJIAMFGIAD();
				}
			}
			puppetMaster.GCDMJNOIPGI = Mode.Kinematic;
			puppetMaster.LPNJIKILCKK = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class JBEACMCMGOA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMaster _003C_003E4__this;

		public bool freeze;

		private float _003Crange_003E5__2;

		private float _003CmW_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JBEACMCMGOA(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PuppetMaster puppetMaster = _003C_003E4__this;
			Muscle[] muscles;
			BehaviourBase[] behaviours;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				puppetMaster.GCLIJACBCMO = true;
				puppetMaster.mode = Mode.Active;
				if (puppetMaster.stateSettings.enableAngularLimitsOnKill && !puppetMaster.angularLimits)
				{
					puppetMaster.angularLimits = true;
					puppetMaster.EJOBFBIEPCE = true;
				}
				if (puppetMaster.stateSettings.enableInternalCollisionsOnKill && !puppetMaster.internalCollisions)
				{
					puppetMaster.internalCollisions = true;
					puppetMaster.OMAHLCKIHJN = true;
				}
				muscles = puppetMaster.muscles;
				foreach (Muscle muscle in muscles)
				{
					if (!muscle.state.OKOMGEOFHIP)
					{
						muscle.state.NKBIPFFAAFI = 0f;
						muscle.state.PADGFNOEJIF = puppetMaster.stateSettings.deadMuscleDamper;
						muscle.rigidbody.velocity = muscle.mappedVelocity;
						muscle.rigidbody.angularVelocity = muscle.mappedAngularVelocity;
					}
				}
				_003Crange_003E5__2 = puppetMaster.muscles[0].state.IKEEMGOLNHB - puppetMaster.stateSettings.deadMuscleWeight;
				behaviours = puppetMaster.behaviours;
				for (int i = 0; i < behaviours.Length; i++)
				{
					behaviours[i].DDLMGGJMJMH();
				}
				if (!(puppetMaster.stateSettings.killDuration > 0f) || !(_003Crange_003E5__2 > 0f))
				{
					goto IL_01f8;
				}
				_003CmW_003E5__3 = puppetMaster.muscles[0].state.IKEEMGOLNHB;
			}
			if (_003CmW_003E5__3 > puppetMaster.stateSettings.deadMuscleWeight)
			{
				_003CmW_003E5__3 = Mathf.Max(_003CmW_003E5__3 - Time.deltaTime * (_003Crange_003E5__2 / puppetMaster.stateSettings.killDuration), puppetMaster.stateSettings.deadMuscleWeight);
				muscles = puppetMaster.muscles;
				for (int i = 0; i < muscles.Length; i++)
				{
					muscles[i].state.IKEEMGOLNHB = _003CmW_003E5__3;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_01f8;
			IL_01f8:
			muscles = puppetMaster.muscles;
			for (int i = 0; i < muscles.Length; i++)
			{
				muscles[i].state.IKEEMGOLNHB = puppetMaster.stateSettings.deadMuscleWeight;
			}
			puppetMaster.EAKOJMOAGDL(BHPNAHLMIHE: false);
			puppetMaster.GCLIJACBCMO = false;
			puppetMaster.IHFNNGEKEBJ = State.Dead;
			if (freeze)
			{
				puppetMaster.LHOAJADLBKN = true;
			}
			behaviours = puppetMaster.behaviours;
			for (int i = 0; i < behaviours.Length; i++)
			{
				behaviours[i].BMKHCNDHGIL();
			}
			if (puppetMaster.OnDeath != null)
			{
				puppetMaster.OnDeath();
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Tooltip("Humanoid Config allows you to easily share PuppetMaster properties, including individual muscle props between Humanoid puppets.")]
	public PuppetMasterHumanoidConfig humanoidConfig;

	public Transform targetRoot;

	[PCJDMNDKGFL("Simulation")]
	[Tooltip("Sets/sets the state of the puppet (Alive, Dead or Frozen). Frozen means the ragdoll will be deactivated once it comes to stop in dead state.")]
	public State state;

	[ContextMenuItem("Reset To Default", "ResetStateSettings")]
	[Tooltip("Settings for killing and freezing the puppet.")]
	public StateSettings stateSettings = StateSettings.Default;

	[Tooltip("Active mode means all muscles are active and the character is physically simulated. Kinematic mode sets rigidbody.isKinematic to true for all the muscles and simply updates their position/rotation to match the target's. Disabled mode disables the ragdoll. Switching modes is done by simply changing this value, blending in/out will be handled automatically by the PuppetMaster.")]
	public Mode mode;

	[Tooltip("The time of blending when switching from Active to Kinematic/Disabled or from Kinematic/Disabled to Active. Switching from Kinematic to Disabled or vice versa will be done instantly.")]
	public float blendTime = 0.1f;

	[Tooltip("If true, will fix the target character's Transforms to their default local positions and rotations in each update cycle to avoid drifting from additive reading-writing. Use this only if the target contains unanimated bones.")]
	public bool fixTargetTransforms = true;

	[Tooltip("Rigidbody.solverIterationCount for the muscles of this Puppet.")]
	public int solverIterationCount = 6;

	[Tooltip("If true, will draw the target's pose as green lines in the Scene view. This runs in the Editor only. If you wish to profile PuppetMaster, switch this off.")]
	public bool visualizeTargetPose = true;

	[PCJDMNDKGFL("Master Weights")]
	[Tooltip("The weight of mapping the animated character to the ragdoll pose.")]
	[Range(0f, 1f)]
	public float mappingWeight = 1f;

	[Tooltip("The weight of pinning the muscles to the position of their animated targets using simple AddForce.")]
	[Range(0f, 1f)]
	public float pinWeight = 1f;

	[Tooltip("The normalized strength of the muscles.")]
	[Range(0f, 1f)]
	public float muscleWeight = 1f;

	[Tooltip("The positionSpring of the ConfigurableJoints' Slerp Drive.")]
	[PCJDMNDKGFL("Joint and Muscle Settings")]
	public float muscleSpring = 100f;

	[Tooltip("The positionDamper of the ConfigurableJoints' Slerp Drive.")]
	public float muscleDamper;

	[Range(1f, 8f)]
	[Tooltip("Adjusts the slope of the pinWeight curve. Has effect only while interpolating pinWeight from 0 to 1 and back.")]
	public float pinPow = 4f;

	[Range(0f, 100f)]
	[Tooltip("Reduces pinning force the farther away the target is. Bigger value loosens the pinning, resulting in sloppier behaviour.")]
	public float pinDistanceFalloff = 5f;

	[Tooltip("If disabled, only world space AddForce will be used to pin the ragdoll to the animation while 'Pin Weight' > 0. If enabled, AddTorque will also be used for rotational pinning. Keep it disabled if you don't see any noticeable improvement from it to avoid wasting CPU resources.")]
	public bool angularPinning;

	[Tooltip("When the target has animated bones between the muscle bones, the joint anchors need to be updated in every update cycle because the muscles' targets move relative to each other in position space. This gives much more accurate results, but is computationally expensive so consider leaving it off.")]
	public bool updateJointAnchors = true;

	[Tooltip("Enable this if any of the target's bones has translation animation.")]
	public bool supportTranslationAnimation;

	[Tooltip("Should the joints use angular limits? If the PuppetMaster fails to match the target's pose, it might be because the joint limits are too stiff and do not allow for such motion. Uncheck this to see if the limits are clamping the range of your puppet's animation. Since the joints are actuated, most PuppetMaster simulations will not actually require using joint limits at all.")]
	public bool angularLimits;

	[Tooltip("Should the muscles collide with each other? Consider leaving this off while the puppet is pinned for performance and better accuracy.  Since the joints are actuated, most PuppetMaster simulations will not actually require internal collisions at all.")]
	public bool internalCollisions;

	[Tooltip("The Muscles managed by this PuppetMaster.")]
	[PCJDMNDKGFL("Individual Muscle Settings")]
	public Muscle[] muscles = new Muscle[0];

	[HideInInspector]
	public PropMuscle[] propMuscles = new PropMuscle[0];

	public COAHANMKAJN OnPostInitiate;

	public COAHANMKAJN OnRead;

	public COAHANMKAJN OnWrite;

	public COAHANMKAJN OnPostLateUpdate;

	public COAHANMKAJN OnFixTransforms;

	public COAHANMKAJN OnHierarchyChanged;

	public PDFOIMBLALP OnMuscleRemoved;

	public PDFOIMBLALP OnMuscleDisconnected;

	public PDFOIMBLALP OnMuscleReconnected;

	private Animator IPBFKKAOIMP;

	[CompilerGenerated]
	private Animation CPJINJIKEKG__BackingField;

	[NonSerialized]
	[HideInInspector]
	public BehaviourBase[] behaviours = new BehaviourBase[0];

	[CompilerGenerated]
	private bool NCDLAPELBFD__BackingField;

	[HideInInspector]
	public List<SolverManager> solvers = new List<SolverManager>();

	[NonSerialized]
	[HideInInspector]
	public bool manualInternalCollisionControl;

	[NonSerialized]
	[HideInInspector]
	public bool manualAngularLimitControl;

	[HideInInspector]
	public bool mapDisconnectedMuscles = true;

	private bool FAICKJIHGJL = true;

	private bool NDFJJKHODIG = true;

	private bool NGKOODNEALI;

	private int GEHMLBEGDLA;

	private bool OOMDHFIMCPE;

	private bool HPGOALLAJCC;

	private bool IGPEKHMBFOB;

	private bool NNGMBKLMHNC;

	private bool LHOAJADLBKN;

	private bool PGJCONIPOHN;

	private bool PMFFKIGLJHC;

	private bool NNJJLHHLMCB;

	private Vector3 OAKBEGGINMF;

	private Quaternion MAMLCCOPHLB = Quaternion.identity;

	private bool CAOLGKIHIMD;

	private bool CKBCHAEBALB;

	private bool JMNMMAMFIDM;

	private bool[] LOJFICFPBBE = new bool[0];

	private MuscleDisconnectMode[] HMAMOAOJGOL = new MuscleDisconnectMode[0];

	private bool[] AEKNFKOBBOI = new bool[0];

	private bool[] FIDGAGGENAC = new bool[0];

	private Muscle[] DCCFECHJEEH = new Muscle[0];

	private Vector3 NOFBBPDHHOP;

	private Quaternion ONIBNKAEDJI = Quaternion.identity;

	private float FEDOJEFPNCB;

	private bool HGIJCIIAPME;

	[CompilerGenerated]
	private bool EHMNKCAAINN__BackingField;

	private Mode GCDMJNOIPGI;

	private Mode GLABHADDDGJ;

	private float HMHJJJNECNA = 1f;

	[CompilerGenerated]
	private bool NDEMOBBDHKO__BackingField;

	public COAHANMKAJN OnFreeze;

	public COAHANMKAJN OnUnfreeze;

	public COAHANMKAJN OnDeath;

	public COAHANMKAJN OnResurrection;

	private State IHFNNGEKEBJ;

	private State AGJFLBMADJA;

	private bool EJOBFBIEPCE;

	private bool OMAHLCKIHJN;

	private bool LHGDKIMAIIE;

	[HideInInspector]
	public bool storeTargetMappedState = true;

	private bool IDGDLDIPIBP;

	private bool CBIDFEICEGL;

	private bool MIHGCFKKJMG;

	private bool ADMKKOKFDPB;

	public Animator DPKKOIOBJKH
	{
		get
		{
			if (IPBFKKAOIMP == null)
			{
				IPBFKKAOIMP = targetRoot.GetComponentInChildren<Animator>();
			}
			if (IPBFKKAOIMP == null && targetRoot.parent != null)
			{
				IPBFKKAOIMP = targetRoot.parent.GetComponentInChildren<Animator>();
			}
			return IPBFKKAOIMP;
		}
		set
		{
			IPBFKKAOIMP = value;
		}
	}

	public Animation NNKJLPFEGCO
	{
		[CompilerGenerated]
		get
		{
			return CPJINJIKEKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPJINJIKEKG__BackingField = value;
		}
	}

	public bool JLDANEKNAAH
	{
		get
		{
			if (gameObject.activeInHierarchy && JOHCLJKEGLP)
			{
				if (GCDMJNOIPGI != Mode.Active)
				{
					return CNCHJCGJPNG;
				}
				return true;
			}
			return false;
		}
	}

	public bool JOHCLJKEGLP
	{
		[CompilerGenerated]
		get
		{
			return NCDLAPELBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCDLAPELBFD__BackingField = value;
		}
	}

	public UpdateMode FLOCOKDOILD
	{
		get
		{
			if (AAFADGNEKIH != AnimatorUpdateMode.AnimatePhysics)
			{
				return UpdateMode.Normal;
			}
			if (!OOMDHFIMCPE)
			{
				return UpdateMode.FixedUpdate;
			}
			return UpdateMode.AnimatePhysics;
		}
	}

	public bool HJGBKDPMJLK
	{
		get
		{
			if (isActiveAndEnabled && JLDANEKNAAH && JOHCLJKEGLP)
			{
				return FLOCOKDOILD == UpdateMode.FixedUpdate;
			}
			return false;
		}
	}

	public bool CNCHJCGJPNG
	{
		get
		{
			if (!LPNJIKILCKK)
			{
				return LFHPNANKDLB;
			}
			return true;
		}
	}

	private bool DEBMAFOLKGA => Physics.autoSimulation;

	private AnimatorUpdateMode AAFADGNEKIH
	{
		get
		{
			if (DPKKOIOBJKH != null)
			{
				return DPKKOIOBJKH.updateMode;
			}
			if (NNKJLPFEGCO != null)
			{
				if (!NNKJLPFEGCO.animatePhysics)
				{
					return AnimatorUpdateMode.Normal;
				}
				return AnimatorUpdateMode.AnimatePhysics;
			}
			return AnimatorUpdateMode.Normal;
		}
	}

	public bool LPNJIKILCKK
	{
		[CompilerGenerated]
		get
		{
			return EHMNKCAAINN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHMNKCAAINN__BackingField = value;
		}
	}

	public bool LFHPNANKDLB => IHFNNGEKEBJ != state;

	public bool GCLIJACBCMO
	{
		[CompilerGenerated]
		get
		{
			return NDEMOBBDHKO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDEMOBBDHKO__BackingField = value;
		}
	}

	public bool CBEPJGGIKFO => IHFNNGEKEBJ == State.Alive;

	public bool HMHBMJMJJBJ => IHFNNGEKEBJ == State.Frozen;

	private void BJJGHAPGMID(ref int[] MLPLJNDGFNA, int DLGKCNPIMMD, int JFDBEBMJNEE)
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i == JFDBEBMJNEE || !(muscles[i].rigidbody == muscles[JFDBEBMJNEE].joint.connectedBody))
			{
				continue;
			}
			MLPLJNDGFNA[i] = DLGKCNPIMMD;
			BJJGHAPGMID(ref MLPLJNDGFNA, DLGKCNPIMMD + 1, i);
			for (int j = 0; j < muscles.Length; j++)
			{
				if (j != i && j != JFDBEBMJNEE && muscles[j].joint.connectedBody == muscles[i].rigidbody)
				{
					MLPLJNDGFNA[j] = DLGKCNPIMMD + 1;
					PHHGJMKMACJ(ref MLPLJNDGFNA, DLGKCNPIMMD + 2, j);
				}
			}
		}
	}

	public Muscle PCOEAHJLFBM(ConfigurableJoint KKACALCKBHA)
	{
		int num = DPIMAGJDGDC(KKACALCKBHA);
		if (num == -1)
		{
			return null;
		}
		return muscles[num];
	}

	public void IMOOMKCFPKN(float PHLIBECGKMO)
	{
		FEDOJEFPNCB = PHLIBECGKMO;
		BehaviourBase[] array = behaviours;
		foreach (BehaviourBase obj in array)
		{
			obj.DAOBMLKJHPP(PHLIBECGKMO);
			obj.BLMEHBGNNFB(PHLIBECGKMO);
		}
		if (!JOHCLJKEGLP)
		{
			return;
		}
		if (CKBCHAEBALB)
		{
			OLFJCDOCPEA();
		}
		PropMuscle[] array2 = propMuscles;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].LKOLLIOIEBI();
		}
		GPNFOANFMIP();
		LANHCKEEGPB();
		if (muscles.Length == 0)
		{
			return;
		}
		NNGMBKLMHNC = JIJENONKPIO();
		if (!JLDANEKNAAH)
		{
			if (NNJJLHHLMCB)
			{
				DIIELFEDCEA();
			}
			return;
		}
		pinWeight = Mathf.Clamp(pinWeight, 0f, 1f);
		muscleWeight = Mathf.Clamp(muscleWeight, 0f, 1f);
		muscleSpring = Mathf.Clamp(muscleSpring, 0f, muscleSpring);
		muscleDamper = Mathf.Clamp(muscleDamper, 0f, muscleDamper);
		pinPow = Mathf.Clamp(pinPow, 1f, 8f);
		pinDistanceFalloff = Mathf.Max(pinDistanceFalloff, 0f);
		FEJDMCIHAPA();
		if (DPKKOIOBJKH != null)
		{
			if (DPKKOIOBJKH.enabled)
			{
				DPKKOIOBJKH.enabled = false;
			}
			DPKKOIOBJKH.Update(PHLIBECGKMO);
		}
		foreach (SolverManager solver in solvers)
		{
			if (solver != null)
			{
				solver.AAOMNENONNM();
			}
		}
		if (OnRead != null)
		{
			OnRead();
		}
		array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].LPLEDKMLCDE(PHLIBECGKMO);
		}
		DIIELFEDCEA();
		if (!HMHBMJMJJBJ)
		{
			FPGCGNMLMFO();
			CPDLJBHBLBB();
			if (solverIterationCount != GEHMLBEGDLA)
			{
				for (int j = 0; j < muscles.Length; j++)
				{
					muscles[j].rigidbody.solverIterations = solverIterationCount;
				}
				GEHMLBEGDLA = solverIterationCount;
			}
			for (int k = 0; k < muscles.Length; k++)
			{
				muscles[k].Update(pinWeight, muscleWeight, muscleSpring, muscleDamper, pinPow, pinDistanceFalloff, OGHNHCLGGFL: true, angularPinning, PHLIBECGKMO);
			}
		}
		if (FLOCOKDOILD == UpdateMode.AnimatePhysics)
		{
			FEJDMCIHAPA();
		}
	}

	public void KOAOMMMLOIA(bool APBGBAMPJBF, bool HKEDOGKOAGN)
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			for (int j = i; j < muscles.Length; j++)
			{
				if (i != j)
				{
					if (APBGBAMPJBF)
					{
						muscles[i].DBBHABGFMCL(muscles[j], HKEDOGKOAGN);
					}
					else
					{
						muscles[i].CNFHLCMEMOJ(muscles[j]);
					}
				}
			}
		}
	}

	public bool PJNLIPDOHKK(int CLCLPKCGMOD)
	{
		return LOJFICFPBBE[CLCLPKCGMOD];
	}

	public void ICNHNBEDKNK(ConfigurableJoint JDPIHFHPPAH, ConfigurableJoint CPKFOEDJDIP)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: ldloca 74 (out-of-bounds)*/;
		/*Error near IL_000a: Not a type handle*/;
	}

	protected virtual void FixedUpdate()
	{
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].BLMEHBGNNFB(Time.deltaTime);
		}
		if (!JOHCLJKEGLP || !DEBMAFOLKGA)
		{
			return;
		}
		if (CKBCHAEBALB)
		{
			OLFJCDOCPEA();
		}
		PropMuscle[] array2 = propMuscles;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].LKOLLIOIEBI();
		}
		GPNFOANFMIP();
		LANHCKEEGPB();
		if (muscles.Length == 0)
		{
			return;
		}
		NNGMBKLMHNC = JIJENONKPIO();
		NGKOODNEALI = true;
		if (!JLDANEKNAAH)
		{
			if (NNJJLHHLMCB)
			{
				DIIELFEDCEA();
			}
			return;
		}
		pinWeight = Mathf.Clamp(pinWeight, 0f, 1f);
		muscleWeight = Mathf.Clamp(muscleWeight, 0f, 1f);
		muscleSpring = Mathf.Clamp(muscleSpring, 0f, muscleSpring);
		muscleDamper = Mathf.Clamp(muscleDamper, 0f, muscleDamper);
		pinPow = Mathf.Clamp(pinPow, 1f, 8f);
		pinDistanceFalloff = Mathf.Max(pinDistanceFalloff, 0f);
		if (FLOCOKDOILD == UpdateMode.FixedUpdate)
		{
			FEJDMCIHAPA();
			if (DPKKOIOBJKH.enabled || (!DPKKOIOBJKH.enabled && HPGOALLAJCC))
			{
				DPKKOIOBJKH.enabled = false;
				HPGOALLAJCC = true;
				DPKKOIOBJKH.Update(Time.fixedDeltaTime);
			}
			else
			{
				HPGOALLAJCC = false;
				DPKKOIOBJKH.enabled = false;
			}
			foreach (SolverManager solver in solvers)
			{
				if (solver != null)
				{
					solver.AAOMNENONNM();
				}
			}
			if (OnRead != null)
			{
				OnRead();
			}
			array = behaviours;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LPLEDKMLCDE(Time.deltaTime);
			}
			DIIELFEDCEA();
			HGIJCIIAPME = true;
		}
		if (!HMHBMJMJJBJ)
		{
			FPGCGNMLMFO();
			CPDLJBHBLBB();
			if (solverIterationCount != GEHMLBEGDLA)
			{
				for (int j = 0; j < muscles.Length; j++)
				{
					muscles[j].rigidbody.solverIterations = solverIterationCount;
				}
				GEHMLBEGDLA = solverIterationCount;
			}
			for (int k = 0; k < muscles.Length; k++)
			{
				muscles[k].Update(pinWeight, muscleWeight, muscleSpring, muscleDamper, pinPow, pinDistanceFalloff, OGHNHCLGGFL: true, angularPinning, Time.fixedDeltaTime);
			}
		}
		if (FLOCOKDOILD == UpdateMode.AnimatePhysics)
		{
			FEJDMCIHAPA();
		}
	}

	private bool DEGFPHPMEGM()
	{
		if (!JOHCLJKEGLP)
		{
			UnityEngine.Debug.LogError("PuppetMaster has not been initiated yet.");
		}
		return JOHCLJKEGLP;
	}

	public void FPGCGNMLMFO(Muscle GGJHPICOAOI)
	{
		if (manualInternalCollisionControl)
		{
			return;
		}
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle != GGJHPICOAOI)
			{
				if (internalCollisions)
				{
					GGJHPICOAOI.DBBHABGFMCL(muscle, HKEDOGKOAGN: true);
				}
				else
				{
					GGJHPICOAOI.CNFHLCMEMOJ(muscle);
				}
			}
		}
	}

	private void LDOFDFBJDAD(Muscle GGJHPICOAOI, bool GLBPDOKHOCJ, bool GBEHJBBJGCJ)
	{
		GGJHPICOAOI.state.NKBIPFFAAFI = 0f;
		GGJHPICOAOI.state.IKEEMGOLNHB = 0f;
		GGJHPICOAOI.state.PADGFNOEJIF = 0f;
		GGJHPICOAOI.state.MBGALDIPGEM = 0f;
		GGJHPICOAOI.state.KGJIDPEBCLK = 0f;
		GGJHPICOAOI.state.CEPBEACNMEN = 0f;
		GGJHPICOAOI.state.JBHOAACNMCL = 0f;
		GGJHPICOAOI.state.FOAAPBEMMGH = 1f;
		if (GLBPDOKHOCJ)
		{
			GGJHPICOAOI.joint.xMotion = ConfigurableJointMotion.Free;
			GGJHPICOAOI.joint.yMotion = ConfigurableJointMotion.Free;
			GGJHPICOAOI.joint.zMotion = ConfigurableJointMotion.Free;
			GGJHPICOAOI.LNJFCJEGIAF(EEMBCJOEPCI: true);
			if (!PMFFKIGLJHC)
			{
				GGJHPICOAOI.joint.transform.parent = transform;
			}
		}
		else
		{
			GGJHPICOAOI.LNJFCJEGIAF(EEMBCJOEPCI: false);
		}
		bool flag = !GGJHPICOAOI.joint.gameObject.activeInHierarchy || GGJHPICOAOI.rigidbody.isKinematic;
		if (IHFNNGEKEBJ == State.Frozen)
		{
			flag = false;
		}
		if (!GGJHPICOAOI.joint.gameObject.activeInHierarchy && !GBEHJBBJGCJ)
		{
			GGJHPICOAOI.MIJIAMFGIAD();
			GGJHPICOAOI.joint.gameObject.SetActive(value: true);
		}
		GGJHPICOAOI.OBNJMHCDLAO(BHPNAHLMIHE: false);
		JointDrive slerpDrive = new JointDrive
		{
			positionSpring = 0f,
			maximumForce = 0f,
			positionDamper = 0f
		};
		GGJHPICOAOI.joint.slerpDrive = slerpDrive;
		if (!GBEHJBBJGCJ)
		{
			for (int i = 0; i < muscles.Length; i++)
			{
				if (muscles[i] == GGJHPICOAOI || muscles[i].state.OKOMGEOFHIP)
				{
					continue;
				}
				Collider[] colliders = GGJHPICOAOI.colliders;
				foreach (Collider collider in colliders)
				{
					Collider[] colliders2 = muscles[i].colliders;
					foreach (Collider collider2 in colliders2)
					{
						if (collider.enabled && collider2.enabled)
						{
							Physics.IgnoreCollision(collider, collider2, ignore: false);
						}
					}
				}
			}
			if (flag)
			{
				GGJHPICOAOI.rigidbody.velocity = GGJHPICOAOI.mappedVelocity;
				GGJHPICOAOI.rigidbody.angularVelocity = GGJHPICOAOI.mappedAngularVelocity;
			}
		}
		else
		{
			GGJHPICOAOI.joint.gameObject.SetActive(value: false);
		}
		if (GGJHPICOAOI.isPropMuscle)
		{
			PropMuscle component = GGJHPICOAOI.joint.GetComponent<PropMuscle>();
			if (component.GNFFOHDIKID != null)
			{
				component.currentProp = null;
			}
		}
		GGJHPICOAOI.state.OKOMGEOFHIP = true;
		BehaviourBase[] array = behaviours;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].CNGKDLMDFFH(GGJHPICOAOI);
		}
		if (OnMuscleDisconnected != null)
		{
			OnMuscleDisconnected(GGJHPICOAOI);
		}
	}

	private void HGDFGCIKBAN()
	{
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (!muscle.state.OKOMGEOFHIP)
			{
				muscle.GGMBBFPLMHH();
			}
		}
		array = muscles;
		foreach (Muscle muscle2 in array)
		{
			if (!muscle2.state.OKOMGEOFHIP)
			{
				muscle2.rigidbody.gameObject.SetActive(value: true);
				muscle2.OBNJMHCDLAO(BHPNAHLMIHE: true);
			}
		}
		JCCAAGDJPLA();
		array = muscles;
		foreach (Muscle muscle3 in array)
		{
			if (!muscle3.state.OKOMGEOFHIP)
			{
				muscle3.MIJIAMFGIAD();
			}
		}
		GCDMJNOIPGI = Mode.Kinematic;
		LPNJIKILCKK = false;
	}

	private void LANHCKEEGPB()
	{
		for (int i = 0; i < FIDGAGGENAC.Length; i++)
		{
			if (FIDGAGGENAC[i])
			{
				EFBNFPFJPGB(i);
			}
		}
		for (int j = 0; j < FIDGAGGENAC.Length; j++)
		{
			FIDGAGGENAC[j] = false;
		}
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/class_root_motion_1_1_dynamics_1_1_puppet_master.html");
	}

	private void OnDisable()
	{
		if (!gameObject.activeInHierarchy && JOHCLJKEGLP && Application.isPlaying)
		{
			Muscle[] array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GGMBBFPLMHH();
			}
		}
		PGJCONIPOHN = true;
	}

	private void EEHMIOOPAGD()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=mIN9bxJgfOU&index=2&list=PLVxSIA1OaTOuE2SB9NUbckQ9r2hTg4mvL");
	}

	private int AIADJDCFEOL(int JFDBEBMJNEE)
	{
		for (int num = muscles[JFDBEBMJNEE].parentIndexes.Length - 1; num > -1; num--)
		{
			int num2 = muscles[JFDBEBMJNEE].parentIndexes[num];
			if (muscles[num2].state.OKOMGEOFHIP)
			{
				return num2;
			}
		}
		return JFDBEBMJNEE;
	}

	public void FOIFDGCHHPL()
	{
		if (!DEGFPHPMEGM() || !storeTargetMappedState)
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i == 0)
			{
				muscles[i].KIIKCAMJMHC();
			}
			muscles[i].KMAPGLGKCGF();
		}
		IDGDLDIPIBP = true;
		if (MIHGCFKKJMG)
		{
			BIAJCNLCOEC();
		}
		MIHGCFKKJMG = false;
	}

	public Muscle PCOEAHJLFBM(Transform IEELGIJIDAL)
	{
		int num = DPIMAGJDGDC(IEELGIJIDAL);
		if (num == -1)
		{
			return null;
		}
		return muscles[num];
	}

	private void GMJBHBHIGML()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page4.html");
	}

	private void DBBHABGFMCL()
	{
		if (manualInternalCollisionControl)
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			for (int j = i; j < muscles.Length; j++)
			{
				if (i != j)
				{
					muscles[i].DBBHABGFMCL(muscles[j], HKEDOGKOAGN: true);
				}
			}
		}
		internalCollisions = true;
		FAICKJIHGJL = true;
	}

	private void DIIELFEDCEA()
	{
		Muscle[] array;
		if (NNJJLHHLMCB)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.position = ((transform.parent != null) ? transform.parent.position : Vector3.zero);
			gameObject.transform.rotation = ((transform.parent != null) ? transform.parent.rotation : Quaternion.identity);
			Transform parent = transform.parent;
			Transform parent2 = targetRoot.parent;
			transform.parent = gameObject.transform;
			targetRoot.parent = gameObject.transform;
			Vector3 position = transform.parent.position;
			Quaternion quaternion = KHMMPHLJJLJ.BOBLJGPKCMG(targetRoot.rotation, MAMLCCOPHLB);
			transform.parent.rotation = quaternion * transform.parent.rotation;
			Vector3 vector = OAKBEGGINMF - targetRoot.position;
			transform.parent.position += vector;
			transform.parent = parent;
			targetRoot.parent = parent2;
			UnityEngine.Object.Destroy(gameObject);
			muscles[0].targetMappedPosition = position + quaternion * (muscles[0].targetMappedPosition - position) + vector;
			muscles[0].targetSampledPosition = position + quaternion * (muscles[0].targetSampledPosition - position) + vector;
			muscles[0].targetMappedRotation = quaternion * muscles[0].targetMappedRotation;
			muscles[0].targetSampledRotation = quaternion * muscles[0].targetSampledRotation;
			if (CAOLGKIHIMD)
			{
				array = muscles;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].MIJIAMFGIAD();
				}
			}
			array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].PAGKNMNPGJP();
			}
			BehaviourBase[] array2 = behaviours;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].DJGFJEHENDC(quaternion, vector, position, CAOLGKIHIMD);
			}
			NNJJLHHLMCB = false;
		}
		if (!CBEPJGGIKFO)
		{
			return;
		}
		array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIIELFEDCEA();
		}
		if (CBEPJGGIKFO && updateJointAnchors)
		{
			for (int j = 0; j < muscles.Length; j++)
			{
				muscles[j].PGOHLNEPLMB(supportTranslationAnimation);
			}
		}
	}

	private void GMJCMMPAJBE()
	{
		Muscle[] array = muscles;
		foreach (Muscle obj in array)
		{
			obj.state.NKBIPFFAAFI = 1f;
			obj.state.IKEEMGOLNHB = 1f;
			obj.state.PADGFNOEJIF = 0f;
		}
		if (EJOBFBIEPCE)
		{
			angularLimits = false;
			EJOBFBIEPCE = false;
		}
		if (OMAHLCKIHJN)
		{
			internalCollisions = false;
			OMAHLCKIHJN = false;
		}
		BehaviourBase[] array2 = behaviours;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].KFKADENNJKO();
		}
		EAKOJMOAGDL(BHPNAHLMIHE: true);
		IHFNNGEKEBJ = State.Alive;
		if (OnResurrection != null)
		{
			OnResurrection();
		}
	}

	private void GNHGNOHIEAL()
	{
		LHOAJADLBKN = true;
	}

	public void GBGDPIFGPDB(Transform DGNLLBGCHJG, int COLAOMHEEPL, int MMAFGGGLNNG)
	{
		if (DGNLLBGCHJG == null)
		{
			UnityEngine.Debug.LogWarning("SetUpTo is null. Can not set the PuppetMaster up to a null Transform.", base.transform);
			return;
		}
		if (DGNLLBGCHJG == base.transform)
		{
			DGNLLBGCHJG = UnityEngine.Object.Instantiate(DGNLLBGCHJG.gameObject, DGNLLBGCHJG.position, DGNLLBGCHJG.rotation).transform;
			DGNLLBGCHJG.name = name;
			NOMBPHHBDHC(DGNLLBGCHJG, COLAOMHEEPL);
		}
		CCEMMCIJGMM();
		Component[] componentsInChildren = GetComponentsInChildren<Component>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i] is PuppetMaster) && !(componentsInChildren[i] is Transform) && !(componentsInChildren[i] is Rigidbody) && !(componentsInChildren[i] is BoxCollider) && !(componentsInChildren[i] is CapsuleCollider) && !(componentsInChildren[i] is SphereCollider) && !(componentsInChildren[i] is MeshCollider) && !(componentsInChildren[i] is Joint) && !(componentsInChildren[i] is Animator))
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
			}
		}
		Animator[] componentsInChildren2 = GetComponentsInChildren<Animator>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			UnityEngine.Object.DestroyImmediate(componentsInChildren2[j]);
		}
		componentsInChildren = base.transform.GetComponents<Component>();
		for (int k = 0; k < componentsInChildren.Length; k++)
		{
			if (!(componentsInChildren[k] is PuppetMaster) && !(componentsInChildren[k] is Transform))
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[k]);
			}
		}
		Rigidbody[] componentsInChildren3 = base.transform.GetComponentsInChildren<Rigidbody>();
		foreach (Rigidbody rigidbody in componentsInChildren3)
		{
			if (rigidbody.transform != base.transform && rigidbody.GetComponent<ConfigurableJoint>() == null)
			{
				rigidbody.gameObject.AddComponent<ConfigurableJoint>();
			}
		}
		targetRoot = DGNLLBGCHJG;
		BMNHDHCDAMO(DGNLLBGCHJG);
		name = "PuppetMaster";
		Transform transform = ((DGNLLBGCHJG.parent == null || DGNLLBGCHJG.parent != base.transform.parent || DGNLLBGCHJG.parent.name != DGNLLBGCHJG.name + " Root") ? new GameObject(DGNLLBGCHJG.name + " Root").transform : DGNLLBGCHJG.parent);
		transform.parent = base.transform.parent;
		Transform transform2 = new GameObject("Behaviours").transform;
		Comments comments = transform2.gameObject.GetComponent<Comments>();
		if (comments == null)
		{
			comments = transform2.gameObject.AddComponent<Comments>();
		}
		comments.text = "All Puppet Behaviours should be parented to this GameObject, the PuppetMaster will automatically find them from here. All Puppet Behaviours have been designed so that they could be simply copied from one character to another without changing any references. It is important because they contain a lot of parameters and would be otherwise tedious to set up and tweak.";
		transform.position = DGNLLBGCHJG.position;
		transform.rotation = DGNLLBGCHJG.rotation;
		transform2.position = DGNLLBGCHJG.position;
		transform2.rotation = DGNLLBGCHJG.rotation;
		base.transform.position = DGNLLBGCHJG.position;
		base.transform.rotation = DGNLLBGCHJG.rotation;
		transform2.parent = transform;
		base.transform.parent = transform;
		DGNLLBGCHJG.parent = transform;
		targetRoot.gameObject.layer = COLAOMHEEPL;
		gameObject.layer = MMAFGGGLNNG;
		Muscle[] array = muscles;
		for (int l = 0; l < array.Length; l++)
		{
			array[l].joint.gameObject.layer = MMAFGGGLNNG;
		}
		Physics.IgnoreLayerCollision(COLAOMHEEPL, MMAFGGGLNNG);
	}

	private void GFOJBLAKMFO(int JFDBEBMJNEE, MuscleDisconnectMode HKDGHJALOED = MuscleDisconnectMode.Sever, bool GBEHJBBJGCJ = false)
	{
		if (!muscles[JFDBEBMJNEE].joint.gameObject.activeInHierarchy | GBEHJBBJGCJ)
		{
			muscles[JFDBEBMJNEE].state.KKLJMHPIGBK = true;
		}
		for (int i = 0; i < muscles[JFDBEBMJNEE].childIndexes.Length; i++)
		{
			int num = muscles[JFDBEBMJNEE].childIndexes[i];
			if (!muscles[num].joint.gameObject.activeInHierarchy | GBEHJBBJGCJ)
			{
				muscles[num].state.KKLJMHPIGBK = true;
			}
		}
		LDOFDFBJDAD(muscles[JFDBEBMJNEE], GLBPDOKHOCJ: true, GBEHJBBJGCJ);
		for (int j = 0; j < muscles[JFDBEBMJNEE].childIndexes.Length; j++)
		{
			int num2 = muscles[JFDBEBMJNEE].childIndexes[j];
			bool flag = HKDGHJALOED == MuscleDisconnectMode.Sever && muscles[num2].state.OKOMGEOFHIP;
			if (HKDGHJALOED == MuscleDisconnectMode.Explode && muscles[num2].joint.xMotion != ConfigurableJointMotion.Free)
			{
				flag = false;
			}
			if (!flag)
			{
				LDOFDFBJDAD(muscles[num2], HKDGHJALOED == MuscleDisconnectMode.Explode, GBEHJBBJGCJ);
			}
		}
		if (muscles[0].state.OKOMGEOFHIP)
		{
			return;
		}
		bool flag2 = true;
		for (int k = 1; k < muscles.Length; k++)
		{
			if (!muscles[k].state.OKOMGEOFHIP)
			{
				flag2 = false;
				break;
			}
			if (flag2)
			{
				DDPHAOJFGPN(0);
			}
		}
	}

	private void JPLNIAALILK()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page5.html");
	}

	public bool BENGCFPBJEI(ConfigurableJoint KKACALCKBHA)
	{
		if (!DEGFPHPMEGM())
		{
			return false;
		}
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].joint == KKACALCKBHA)
			{
				return true;
			}
		}
		return false;
	}

	public void NDCNJBFHNDM()
	{
		mode = Mode.Disabled;
	}

	private int DOGKGJHIEHO(ConfigurableJoint KKACALCKBHA)
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i].joint == KKACALCKBHA)
			{
				return i;
			}
		}
		return -1;
	}

	protected virtual void IFEOEGOLKAI()
	{
		if (!JOHCLJKEGLP)
		{
			return;
		}
		if (HPGOALLAJCC)
		{
			DPKKOIOBJKH.enabled = true;
			HPGOALLAJCC = false;
		}
		bool num = FLOCOKDOILD == UpdateMode.Normal || (!HGIJCIIAPME && NGKOODNEALI);
		HGIJCIIAPME = false;
		bool flag = num && JLDANEKNAAH;
		if (num)
		{
			if (OnRead != null)
			{
				OnRead();
			}
			BehaviourBase[] array = behaviours;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LPLEDKMLCDE(Time.deltaTime);
			}
		}
		if (flag)
		{
			DIIELFEDCEA();
		}
		DGLHBDCOPAO();
		CDBKPEDPEPG();
		switch (FLOCOKDOILD)
		{
		case UpdateMode.FixedUpdate:
			if (!NGKOODNEALI && !NNGMBKLMHNC)
			{
				return;
			}
			break;
		case UpdateMode.AnimatePhysics:
			if (!NGKOODNEALI && !NNGMBKLMHNC)
			{
				return;
			}
			break;
		}
		NGKOODNEALI = false;
		if (!HMHBMJMJJBJ)
		{
			mappingWeight = Mathf.Clamp(mappingWeight, 0f, 1f);
			float num2 = mappingWeight * HMHJJJNECNA;
			if (num2 > 0f)
			{
				if (JLDANEKNAAH)
				{
					for (int j = 0; j < muscles.Length; j++)
					{
						muscles[j].FFAHJOPCPBL(num2);
					}
				}
			}
			else if (GCDMJNOIPGI == Mode.Kinematic)
			{
				MIJIAMFGIAD();
			}
			BehaviourBase[] array = behaviours;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].KPNFEDAMEAH(Time.deltaTime);
			}
			if (OnWrite != null)
			{
				OnWrite();
			}
			FOIFDGCHHPL();
			Muscle[] array2 = muscles;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].KDKBOLIJDJI();
			}
		}
		if (mapDisconnectedMuscles)
		{
			for (int k = 0; k < muscles.Length; k++)
			{
				muscles[k].JNPEAPINJBJ();
			}
		}
		if (LHOAJADLBKN)
		{
			ANOFLIOMIIA();
		}
	}

	private void GDJFICOOJLO()
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i].broadcaster != null)
			{
				muscles[i].broadcaster.muscleIndex = i;
			}
			if (muscles[i].jointBreakBroadcaster != null)
			{
				muscles[i].jointBreakBroadcaster.muscleIndex = i;
			}
		}
	}

	public bool EOJBBFJEIKB()
	{
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].joint.transform.parent != transform)
			{
				return false;
			}
		}
		return true;
	}

	public void OIAOFIHMMJA(Muscle.Group NLNIODAMACF, float LLPIHEOHEFM, float ONCGNBEENBD = 1f, float HLLGOLNILBG = 1f, float LNAOMDAFBNM = 1f)
	{
		if (!DEGFPHPMEGM())
		{
			return;
		}
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle.props.group == NLNIODAMACF)
			{
				muscle.props.muscleWeight = LLPIHEOHEFM;
				muscle.props.pinWeight = ONCGNBEENBD;
				muscle.props.mappingWeight = HLLGOLNILBG;
				muscle.props.muscleDamper = LNAOMDAFBNM;
			}
		}
	}

	public void KAAKOAIBGLP(ConfigurableJoint KKACALCKBHA, Transform IEELGIJIDAL, Rigidbody IIGFIFHGNOG, Transform MBOCGKFIHDA, Muscle.Props OIDOFFENIJL = null, bool PGBDFPDNOGO = false, bool EFBPBOBCMGP = true)
	{
		if (!DEGFPHPMEGM())
		{
			return;
		}
		if (!JOHCLJKEGLP)
		{
			UnityEngine.Debug.LogWarning("PuppetMaster has not been initiated.", transform);
			return;
		}
		if (BENGCFPBJEI(KKACALCKBHA))
		{
			UnityEngine.Debug.LogWarning("Joint " + KKACALCKBHA.name + " is already used by a Muscle", transform);
			return;
		}
		if (IEELGIJIDAL == null)
		{
			UnityEngine.Debug.LogWarning("AddMuscle was called with a null 'target' reference.", transform);
			return;
		}
		if (IIGFIFHGNOG == KKACALCKBHA.GetComponent<Rigidbody>())
		{
			UnityEngine.Debug.LogWarning("ConnectTo is the joint's own Rigidbody, can not add muscle.", transform);
			return;
		}
		if (GCDMJNOIPGI == Mode.Disabled)
		{
			UnityEngine.Debug.LogWarning("Adding muscles to disabled PuppetMasters is not currently supported.", transform);
			return;
		}
		if (OIDOFFENIJL == null)
		{
			OIDOFFENIJL = new Muscle.Props();
		}
		Muscle muscle = new Muscle();
		muscle.props = OIDOFFENIJL;
		muscle.joint = KKACALCKBHA;
		muscle.target = IEELGIJIDAL;
		muscle.joint.transform.parent = (((PMFFKIGLJHC || IIGFIFHGNOG == null) && !PGBDFPDNOGO) ? transform : IIGFIFHGNOG.transform);
		AnimationBlocker component = IEELGIJIDAL.GetComponent<AnimationBlocker>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		if (EFBPBOBCMGP)
		{
			KKACALCKBHA.gameObject.layer = gameObject.layer;
			IEELGIJIDAL.gameObject.layer = targetRoot.gameObject.layer;
		}
		if (IIGFIFHGNOG != null)
		{
			muscle.target.parent = MBOCGKFIHDA;
			Vector3 position = PCOEAHJLFBM(IIGFIFHGNOG).transform.InverseTransformPoint(muscle.target.position);
			Quaternion quaternion = Quaternion.Inverse(PCOEAHJLFBM(IIGFIFHGNOG).transform.rotation) * muscle.target.rotation;
			KKACALCKBHA.transform.position = IIGFIFHGNOG.transform.TransformPoint(position);
			KKACALCKBHA.transform.rotation = IIGFIFHGNOG.transform.rotation * quaternion;
			KKACALCKBHA.connectedBody = IIGFIFHGNOG;
			KKACALCKBHA.xMotion = ConfigurableJointMotion.Locked;
			KKACALCKBHA.yMotion = ConfigurableJointMotion.Locked;
			KKACALCKBHA.zMotion = ConfigurableJointMotion.Locked;
		}
		muscle.DIJEBFFMCGA(muscles);
		if (IIGFIFHGNOG != null)
		{
			muscle.rigidbody.velocity = IIGFIFHGNOG.velocity;
			muscle.rigidbody.angularVelocity = IIGFIFHGNOG.angularVelocity;
		}
		if (!internalCollisions)
		{
			for (int i = 0; i < muscles.Length; i++)
			{
				muscle.CNFHLCMEMOJ(muscles[i]);
			}
		}
		Array.Resize(ref muscles, muscles.Length + 1);
		muscles[muscles.Length - 1] = muscle;
		muscle.index = muscles.Length - 1;
		muscle.LNJFCJEGIAF(!angularLimits);
		if (behaviours.Length != 0)
		{
			muscle.broadcaster = muscle.joint.gameObject.AddComponent<MuscleCollisionBroadcaster>();
			muscle.broadcaster.puppetMaster = this;
			muscle.broadcaster.muscleIndex = muscles.Length - 1;
		}
		muscle.jointBreakBroadcaster = muscle.joint.gameObject.AddComponent<JointBreakBroadcaster>();
		muscle.jointBreakBroadcaster.puppetMaster = this;
		muscle.jointBreakBroadcaster.muscleIndex = muscles.Length - 1;
		OBIHMPIOOPO();
		FHODOEHNICP(100f, GFNKLLBLKLK: true);
		BehaviourBase[] array = behaviours;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].BPNHPGBLOIF(muscle);
		}
	}

	public void DBBHABGFMCL(Muscle GGJHPICOAOI, bool HKEDOGKOAGN)
	{
		if (manualInternalCollisionControl)
		{
			return;
		}
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle != GGJHPICOAOI)
			{
				GGJHPICOAOI.DBBHABGFMCL(muscle, HKEDOGKOAGN);
			}
		}
	}

	public void OIAOFIHMMJA(Transform IEELGIJIDAL, float LLPIHEOHEFM, float ONCGNBEENBD = 1f, float HLLGOLNILBG = 1f, float LNAOMDAFBNM = 1f)
	{
		if (DEGFPHPMEGM())
		{
			int num = DPIMAGJDGDC(IEELGIJIDAL);
			if (num != -1)
			{
				OIAOFIHMMJA(num, LLPIHEOHEFM, ONCGNBEENBD, HLLGOLNILBG, LNAOMDAFBNM);
			}
		}
	}

	private void MOCGBEHHJIP()
	{
		LHOAJADLBKN = false;
		Muscle[] array = muscles;
		foreach (Muscle obj in array)
		{
			obj.state.NKBIPFFAAFI = 1f;
			obj.state.IKEEMGOLNHB = 1f;
			obj.state.PADGFNOEJIF = 0f;
		}
		if (EJOBFBIEPCE)
		{
			angularLimits = false;
			EJOBFBIEPCE = false;
		}
		if (OMAHLCKIHJN)
		{
			internalCollisions = false;
			OMAHLCKIHJN = false;
		}
		EHLBPDBIBEJ();
		BehaviourBase[] array2 = behaviours;
		foreach (BehaviourBase behaviourBase in array2)
		{
			behaviourBase.HIKGHJEEFCA();
			behaviourBase.KFKADENNJKO();
			if (behaviourBase.deactivated)
			{
				behaviourBase.gameObject.SetActive(value: true);
			}
		}
		if (DPKKOIOBJKH != null)
		{
			DPKKOIOBJKH.enabled = true;
		}
		if (NNKJLPFEGCO != null)
		{
			NNKJLPFEGCO.enabled = true;
		}
		IHFNNGEKEBJ = State.Alive;
		if (OnUnfreeze != null)
		{
			OnUnfreeze();
		}
		if (OnResurrection != null)
		{
			OnResurrection();
		}
	}

	protected virtual void LateUpdate()
	{
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DPJNLBCDLNA(Time.deltaTime);
		}
		if (!DEBMAFOLKGA || muscles.Length == 0)
		{
			return;
		}
		IFEOEGOLKAI();
		if (JMNMMAMFIDM)
		{
			DCCFECHJEEH[0].target.position = NOFBBPDHHOP;
			DCCFECHJEEH[0].target.rotation = ONIBNKAEDJI;
			Muscle[] array2 = muscles;
			foreach (Muscle obj in array2)
			{
				obj.MIJIAMFGIAD();
				obj.PAGKNMNPGJP();
			}
			JMNMMAMFIDM = false;
		}
		if (OnPostLateUpdate != null)
		{
			OnPostLateUpdate();
		}
	}

	private void CPDLJBHBLBB()
	{
		if (manualAngularLimitControl || NDFJJKHODIG == angularLimits)
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (!muscles[i].state.OKOMGEOFHIP)
			{
				muscles[i].LNJFCJEGIAF(!angularLimits);
			}
		}
		NDFJJKHODIG = angularLimits;
	}

	public int DPIMAGJDGDC(ConfigurableJoint KKACALCKBHA)
	{
		if (KKACALCKBHA == null)
		{
			UnityEngine.Debug.LogWarning("Joint is null, can not get muscle index.", transform);
			return -1;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i].joint == KKACALCKBHA)
			{
				return i;
			}
		}
		UnityEngine.Debug.LogWarning("No muscle with Joint " + KKACALCKBHA.name + "found on the PuppetMaster.", transform);
		return -1;
	}

	[IteratorStateMachine(typeof(APEIMPPOCIH))]
	private IEnumerator GNMHJMJHPCD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new APEIMPPOCIH(0)
		{
			_003C_003E4__this = this
		};
	}

	public void KFKADENNJKO()
	{
		state = State.Alive;
	}

	private bool FHODOEHNICP(float FFJNBOFAEKN, bool GFNKLLBLKLK)
	{
		float num = float.PositiveInfinity;
		float num2 = 0f;
		for (int i = 0; i < muscles.Length; i++)
		{
			float mass = muscles[i].joint.GetComponent<Rigidbody>().mass;
			if (mass < num)
			{
				num = mass;
			}
			if (mass > num2)
			{
				num2 = mass;
			}
		}
		if (num2 / num > FFJNBOFAEKN)
		{
			if (GFNKLLBLKLK)
			{
				UnityEngine.Debug.LogWarning("Mass variation between the Rigidbodies in the ragdoll is more than " + FFJNBOFAEKN.ToString() + " times. This might cause instability and unwanted results with Rigidbodies connected by Joints. Min mass: " + num + ", max mass: " + num2, transform);
			}
			return false;
		}
		return true;
	}

	public void OIAOFIHMMJA(int CLCLPKCGMOD, float LLPIHEOHEFM, float ONCGNBEENBD, float HLLGOLNILBG, float LNAOMDAFBNM)
	{
		if (DEGFPHPMEGM())
		{
			if ((float)CLCLPKCGMOD < 0f || CLCLPKCGMOD >= muscles.Length)
			{
				UnityEngine.Debug.LogWarning("Muscle index out of range (" + CLCLPKCGMOD + ").", transform);
				return;
			}
			muscles[CLCLPKCGMOD].props.muscleWeight = LLPIHEOHEFM;
			muscles[CLCLPKCGMOD].props.pinWeight = ONCGNBEENBD;
			muscles[CLCLPKCGMOD].props.mappingWeight = HLLGOLNILBG;
			muscles[CLCLPKCGMOD].props.muscleDamper = LNAOMDAFBNM;
		}
	}

	private void EGLKKILPOAB()
	{
		if (!visualizeTargetPose || !Application.isEditor || !JLDANEKNAAH)
		{
			return;
		}
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (!(muscle.joint.connectedBody != null) || !(muscle.connectedBodyTarget != null))
			{
				continue;
			}
			UnityEngine.Debug.DrawLine(muscle.target.position, muscle.connectedBodyTarget.position, Color.cyan);
			bool flag = true;
			Muscle[] array2 = muscles;
			foreach (Muscle muscle2 in array2)
			{
				if (muscle != muscle2 && muscle2.joint.connectedBody == muscle.rigidbody)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				INKMNMGAGLH(muscle.target, Color.cyan);
			}
		}
	}

	private void GPNFOANFMIP()
	{
		for (int i = 0; i < LOJFICFPBBE.Length; i++)
		{
			if (LOJFICFPBBE[i])
			{
				GFOJBLAKMFO(i, HMAMOAOJGOL[i], AEKNFKOBBOI[i]);
			}
		}
		for (int j = 0; j < LOJFICFPBBE.Length; j++)
		{
			LOJFICFPBBE[j] = false;
			AEKNFKOBBOI[j] = false;
		}
	}

	public void JCCAAGDJPLA()
	{
		if (!manualInternalCollisionControl)
		{
			FAICKJIHGJL = !internalCollisions;
		}
	}

	private void EFBNFPFJPGB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE == 0)
		{
			state = State.Alive;
			Muscle[] array = muscles;
			foreach (Muscle muscle in array)
			{
				if (!muscle.isPropMuscle)
				{
					muscle.state.OKOMGEOFHIP = false;
					muscle.FEJDMCIHAPA();
				}
			}
			array = muscles;
			foreach (Muscle muscle2 in array)
			{
				if (!muscle2.isPropMuscle)
				{
					muscle2.GGMBBFPLMHH();
					muscle2.DIIELFEDCEA();
					muscle2.PAGKNMNPGJP();
				}
			}
		}
		JLGMHPCDGPG(muscles[JFDBEBMJNEE]);
		for (int j = 0; j < muscles[JFDBEBMJNEE].childIndexes.Length; j++)
		{
			int num = muscles[JFDBEBMJNEE].childIndexes[j];
			if (!muscles[num].isPropMuscle)
			{
				JLGMHPCDGPG(muscles[num]);
			}
		}
	}

	public bool HFPDEGIMDKA(ConfigurableJoint BMIBBOMNNPA, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, Vector3 ELGHDOLKNAN, Transform MBOCGKFIHDA = null, PuppetMasterProp LBDNAPNAFEB = null)
	{
		if (!JOHCLJKEGLP)
		{
			UnityEngine.Debug.LogError("Can not add Prop Muscle to PuppetMaster that has not been initiated! Please use Start() instead of Awake() or PuppetMaster.OnPostInitiate delegate to call AddPropMuscle.", transform);
			return false;
		}
		if (BMIBBOMNNPA != null)
		{
			bool flag = EOJBBFJEIKB();
			Muscle muscle = PCOEAHJLFBM(BMIBBOMNNPA);
			if (muscle != null)
			{
				GameObject gameObject = new GameObject("Prop Muscle " + BMIBBOMNNPA.name);
				gameObject.layer = BMIBBOMNNPA.gameObject.layer;
				gameObject.transform.parent = (flag ? transform : BMIBBOMNNPA.transform);
				gameObject.transform.position = OPADFCOKLIM;
				gameObject.transform.rotation = LLKOLAIIBDB;
				gameObject.AddComponent<Rigidbody>();
				GameObject gameObject2 = new GameObject("Prop Muscle Target " + BMIBBOMNNPA.name);
				gameObject2.gameObject.layer = muscle.target.gameObject.layer;
				gameObject2.transform.parent = ((MBOCGKFIHDA != null) ? MBOCGKFIHDA : muscle.target);
				gameObject2.transform.position = gameObject.transform.position;
				gameObject2.transform.rotation = gameObject.transform.rotation;
				ConfigurableJoint configurableJoint = gameObject.AddComponent<ConfigurableJoint>();
				configurableJoint.xMotion = ConfigurableJointMotion.Locked;
				configurableJoint.yMotion = ConfigurableJointMotion.Locked;
				configurableJoint.zMotion = ConfigurableJointMotion.Locked;
				configurableJoint.angularXMotion = ConfigurableJointMotion.Locked;
				configurableJoint.angularYMotion = ConfigurableJointMotion.Locked;
				configurableJoint.angularZMotion = ConfigurableJointMotion.Locked;
				Muscle.Props props = new Muscle.Props();
				props.group = Muscle.Group.Prop;
				KAAKOAIBGLP(configurableJoint, gameObject2.transform, BMIBBOMNNPA.GetComponent<Rigidbody>(), (MBOCGKFIHDA != null) ? MBOCGKFIHDA : muscle.target, props);
				muscles[muscles.Length - 1].isPropMuscle = true;
				PropMuscle propMuscle = gameObject.AddComponent<PropMuscle>();
				propMuscle.puppetMaster = this;
				propMuscle.additionalPinOffset = ELGHDOLKNAN;
				propMuscle.currentProp = LBDNAPNAFEB;
				if (ELGHDOLKNAN != Vector3.zero)
				{
					propMuscle.AJBDDOJGNMJ();
				}
				Array.Resize(ref propMuscles, propMuscles.Length + 1);
				propMuscles[propMuscles.Length - 1] = propMuscle;
				propMuscle.DFFODAOPDON();
				return true;
			}
			UnityEngine.Debug.LogError("Can't add Prop Muscle to a ConfigurableJoint that is not in the list of PuppetMaster.muscles.", transform);
			return false;
		}
		UnityEngine.Debug.LogError("Please assign the ConfigurableJoint of the muscle you wish to add the Prop Muscle to.", transform);
		return false;
	}

	public void Start()
	{
		if (!JOHCLJKEGLP && !IGPEKHMBFOB)
		{
			DIJEBFFMCGA();
		}
		if (JOHCLJKEGLP)
		{
			SolverManager[] componentsInChildren = targetRoot.GetComponentsInChildren<SolverManager>();
			solvers.AddRange(componentsInChildren);
		}
	}

	public void DDPHAOJFGPN(int JFDBEBMJNEE, MuscleDisconnectMode HKDGHJALOED = MuscleDisconnectMode.Sever, bool GBEHJBBJGCJ = false)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= muscles.Length)
		{
			UnityEngine.Debug.LogError("PuppetMaster.DisconnectMuscleRecursive() called with out of range index: " + JFDBEBMJNEE, transform);
			return;
		}
		LOJFICFPBBE[JFDBEBMJNEE] = true;
		HMAMOAOJGOL[JFDBEBMJNEE] = HKDGHJALOED;
		AEKNFKOBBOI[JFDBEBMJNEE] = GBEHJBBJGCJ;
	}

	public void LHLMHBJAMIL(Muscle[] GMGAAMKBMIF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: ldloca 74 (out-of-bounds)*/;
		/*Error near IL_000a: Not a type handle*/;
	}

	private void HCBHPHNPCFM(ConfigurableJoint KKACALCKBHA)
	{
		if (mode == Mode.Disabled)
		{
			KKACALCKBHA.gameObject.SetActive(value: true);
		}
		KKACALCKBHA.connectedBody = null;
		OOMLNACAKHB(KKACALCKBHA);
		KKACALCKBHA.xMotion = ConfigurableJointMotion.Free;
		KKACALCKBHA.yMotion = ConfigurableJointMotion.Free;
		KKACALCKBHA.zMotion = ConfigurableJointMotion.Free;
		KKACALCKBHA.angularXMotion = ConfigurableJointMotion.Free;
		KKACALCKBHA.angularYMotion = ConfigurableJointMotion.Free;
		KKACALCKBHA.angularZMotion = ConfigurableJointMotion.Free;
	}

	private void KNCDDKGKPBL()
	{
		stateSettings = StateSettings.Default;
	}

	public void ECIOGCPCGNH(int CLCLPKCGMOD, float LLPIHEOHEFM, float ONCGNBEENBD = 1f, float HLLGOLNILBG = 1f, float LNAOMDAFBNM = 1f)
	{
		if (DEGFPHPMEGM())
		{
			OIAOFIHMMJA(CLCLPKCGMOD, LLPIHEOHEFM, ONCGNBEENBD, HLLGOLNILBG, LNAOMDAFBNM);
			for (int i = 0; i < muscles[CLCLPKCGMOD].childIndexes.Length; i++)
			{
				int cLCLPKCGMOD = muscles[CLCLPKCGMOD].childIndexes[i];
				OIAOFIHMMJA(cLCLPKCGMOD, LLPIHEOHEFM, ONCGNBEENBD, HLLGOLNILBG, LNAOMDAFBNM);
			}
		}
	}

	private void ACENHHMNKLA(ConfigurableJoint KKACALCKBHA, ref int[] EADDBJIPOOH)
	{
		if (KKACALCKBHA == null)
		{
			return;
		}
		int num = DOGKGJHIEHO(KKACALCKBHA);
		if (num != -1)
		{
			Array.Resize(ref EADDBJIPOOH, EADDBJIPOOH.Length + 1);
			EADDBJIPOOH[EADDBJIPOOH.Length - 1] = num;
			if (!(KKACALCKBHA.connectedBody == null))
			{
				ACENHHMNKLA(KKACALCKBHA.connectedBody.GetComponent<ConfigurableJoint>(), ref EADDBJIPOOH);
			}
		}
	}

	private bool PACIECPKODO()
	{
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].props.group == Muscle.Group.Prop)
			{
				return true;
			}
		}
		return false;
	}

	private void Awake()
	{
		if (muscles.Length != 0)
		{
			DIJEBFFMCGA();
			if (!JOHCLJKEGLP)
			{
				IGPEKHMBFOB = true;
			}
		}
	}

	private void OnDestroy()
	{
		if (Singleton<PuppetMasterSettings>.BJNGHCLFJAL != null)
		{
			Singleton<PuppetMasterSettings>.BJNGHCLFJAL.GNCHLMIOCBK(this);
		}
	}

	private void PHHGJMKMACJ(ref int[] MLPLJNDGFNA, int DLGKCNPIMMD, int JFDBEBMJNEE)
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i != JFDBEBMJNEE && muscles[i].joint.connectedBody == muscles[JFDBEBMJNEE].rigidbody)
			{
				MLPLJNDGFNA[i] = DLGKCNPIMMD;
				PHHGJMKMACJ(ref MLPLJNDGFNA, DLGKCNPIMMD + 1, i);
			}
		}
	}

	private void OOMLNACAKHB(ConfigurableJoint KKACALCKBHA)
	{
		KKACALCKBHA.targetRotation = Quaternion.identity;
		KKACALCKBHA.slerpDrive = new JointDrive
		{
			positionSpring = 0f,
			positionDamper = 0f
		};
	}

	[IteratorStateMachine(typeof(OBBBIEJALKL))]
	private IEnumerator DGGIELIGAIN()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OBBBIEJALKL(0)
		{
			_003C_003E4__this = this
		};
	}

	private void LNKGNBAKPLM()
	{
		LHOAJADLBKN = false;
		EHLBPDBIBEJ();
		BehaviourBase[] array = behaviours;
		foreach (BehaviourBase behaviourBase in array)
		{
			behaviourBase.HIKGHJEEFCA();
			if (behaviourBase.deactivated)
			{
				behaviourBase.gameObject.SetActive(value: true);
			}
		}
		IHFNNGEKEBJ = State.Dead;
		if (OnUnfreeze != null)
		{
			OnUnfreeze();
		}
	}

	public void ONAMPAHABMA(bool HEFKPBIKNBA)
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			if (!muscles[i].state.OKOMGEOFHIP)
			{
				muscles[i].LNJFCJEGIAF(!HEFKPBIKNBA);
			}
		}
	}

	public void ECIOGCPCGNH(Transform IEELGIJIDAL, float LLPIHEOHEFM, float ONCGNBEENBD = 1f, float HLLGOLNILBG = 1f, float LNAOMDAFBNM = 1f)
	{
		if (!DEGFPHPMEGM())
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i].target == IEELGIJIDAL)
			{
				ECIOGCPCGNH(i, LLPIHEOHEFM, ONCGNBEENBD, HLLGOLNILBG, LNAOMDAFBNM);
				break;
			}
		}
	}

	public int DPIMAGJDGDC(Rigidbody BJGFAKLLEGD)
	{
		if (!DEGFPHPMEGM())
		{
			return -1;
		}
		if (BJGFAKLLEGD == null)
		{
			UnityEngine.Debug.LogWarning("Rigidbody is null, can not get muscle index.", transform);
			return -1;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i].rigidbody == BJGFAKLLEGD)
			{
				return i;
			}
		}
		UnityEngine.Debug.LogWarning("No muscle with Rigidbody " + BJGFAKLLEGD.name + "found on the PuppetMaster.", transform);
		return -1;
	}

	public static PuppetMaster AGGLIEIAJPJ(Transform IEELGIJIDAL, int COLAOMHEEPL, int MMAFGGGLNNG)
	{
		PuppetMaster puppetMaster = UnityEngine.Object.Instantiate(IEELGIJIDAL.gameObject, IEELGIJIDAL.position, IEELGIJIDAL.rotation).transform.gameObject.AddComponent<PuppetMaster>();
		puppetMaster.GBGDPIFGPDB(IEELGIJIDAL, COLAOMHEEPL, MMAFGGGLNNG);
		NOMBPHHBDHC(IEELGIJIDAL, COLAOMHEEPL);
		return puppetMaster;
	}

	private void MIJIAMFGIAD()
	{
		if (Singleton<PuppetMasterSettings>.BJNGHCLFJAL == null || (Singleton<PuppetMasterSettings>.BJNGHCLFJAL != null && Singleton<PuppetMasterSettings>.BJNGHCLFJAL.EMAANINLHKE(this)))
		{
			Muscle[] array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].MIJIAMFGIAD();
			}
		}
	}

	private void GAFJAOJNCDK()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=LYusqeqHAUc");
	}

	[IteratorStateMachine(typeof(JBEACMCMGOA))]
	private IEnumerator AHPBAJOKOMO(bool JAKALCMPLPG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JBEACMCMGOA(0)
		{
			_003C_003E4__this = this,
			freeze = JAKALCMPLPG
		};
	}

	private void FEJDMCIHAPA()
	{
		if (!CBEPJGGIKFO)
		{
			return;
		}
		if (OnFixTransforms != null)
		{
			OnFixTransforms();
		}
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].MHNBAGFBICG();
		}
		if ((!fixTargetTransforms && !ADMKKOKFDPB) || !JLDANEKNAAH)
		{
			return;
		}
		mappingWeight = Mathf.Clamp(mappingWeight, 0f, 1f);
		if (mappingWeight * HMHJJJNECNA <= 0f)
		{
			return;
		}
		for (int j = 0; j < muscles.Length; j++)
		{
			if (fixTargetTransforms || muscles[j].props.group == Muscle.Group.Prop)
			{
				muscles[j].FEJDMCIHAPA();
			}
		}
	}

	private void CNFHLCMEMOJ()
	{
		if (manualInternalCollisionControl)
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			for (int j = i; j < muscles.Length; j++)
			{
				if (i != j)
				{
					muscles[i].CNFHLCMEMOJ(muscles[j]);
				}
			}
		}
		internalCollisions = false;
		FAICKJIHGJL = false;
	}

	private void OnEnable()
	{
		if (!gameObject.activeInHierarchy || !JOHCLJKEGLP || !PGJCONIPOHN || !Application.isPlaying)
		{
			return;
		}
		LPNJIKILCKK = false;
		GCDMJNOIPGI = mode;
		GLABHADDDGJ = mode;
		HMHJJJNECNA = ((mode == Mode.Active) ? 1f : 0f);
		IHFNNGEKEBJ = state;
		AGJFLBMADJA = state;
		GCLIJACBCMO = false;
		LHOAJADLBKN = false;
		EAKOJMOAGDL(state == State.Alive);
		if (state == State.Alive && DPKKOIOBJKH != null && DPKKOIOBJKH.gameObject.activeInHierarchy)
		{
			DPKKOIOBJKH.Update(0.001f);
		}
		Muscle[] array = muscles;
		foreach (Muscle obj in array)
		{
			obj.state.NKBIPFFAAFI = ((state == State.Alive) ? 1f : 0f);
			obj.state.IKEEMGOLNHB = ((state == State.Alive) ? 1f : stateSettings.deadMuscleWeight);
			obj.state.PADGFNOEJIF = 0f;
		}
		BehaviourBase[] array2;
		if (state != State.Frozen && mode != Mode.Disabled)
		{
			EHLBPDBIBEJ(mode == Mode.Kinematic);
			array2 = behaviours;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].gameObject.SetActive(value: true);
			}
		}
		else
		{
			array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].joint.gameObject.SetActive(value: false);
			}
			if (state == State.Frozen)
			{
				array2 = behaviours;
				foreach (BehaviourBase behaviourBase in array2)
				{
					if (behaviourBase.gameObject.activeSelf)
					{
						behaviourBase.deactivated = true;
						behaviourBase.gameObject.SetActive(value: false);
					}
				}
				if (stateSettings.freezePermanently)
				{
					if (behaviours.Length != 0 && behaviours[0] != null)
					{
						UnityEngine.Object.Destroy(behaviours[0].transform.parent.gameObject);
					}
					UnityEngine.Object.Destroy(gameObject);
					return;
				}
			}
		}
		array2 = behaviours;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].ICECPBCCPFM();
		}
	}

	public static void NOMBPHHBDHC(Transform IEELGIJIDAL, int COLAOMHEEPL)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		Rigidbody[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<Rigidbody>();
		Cloth[] componentsInChildren2 = IEELGIJIDAL.GetComponentsInChildren<Cloth>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i].gameObject != IEELGIJIDAL.gameObject))
			{
				continue;
			}
			Joint component = componentsInChildren[i].GetComponent<Joint>();
			Collider component2 = componentsInChildren[i].GetComponent<Collider>();
			if (component != null)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
			if (component2 != null)
			{
				if (!AOHHICHPGNB(component2, componentsInChildren2))
				{
					UnityEngine.Object.DestroyImmediate(component2);
				}
				else
				{
					component2.gameObject.layer = COLAOMHEEPL;
				}
			}
			UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
		}
		Collider[] componentsInChildren3 = IEELGIJIDAL.GetComponentsInChildren<Collider>();
		for (int j = 0; j < componentsInChildren3.Length; j++)
		{
			if (componentsInChildren3[j].transform != IEELGIJIDAL && !AOHHICHPGNB(componentsInChildren3[j], componentsInChildren2))
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren3[j]);
			}
		}
		PuppetMaster component3 = IEELGIJIDAL.GetComponent<PuppetMaster>();
		if (component3 != null)
		{
			UnityEngine.Object.DestroyImmediate(component3);
		}
	}

	public void NCFLLGOJBLN()
	{
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle.joint != null)
			{
				muscle.joint.transform.parent = transform;
			}
		}
		PMFFKIGLJHC = true;
	}

	private static bool AOHHICHPGNB(Collider KILFPECINGN, Cloth[] GDLMNDMLFLI)
	{
		if (GDLMNDMLFLI == null)
		{
			return false;
		}
		foreach (Cloth cloth in GDLMNDMLFLI)
		{
			if (cloth == null)
			{
				return false;
			}
			CapsuleCollider[] capsuleColliders = cloth.capsuleColliders;
			foreach (CapsuleCollider capsuleCollider in capsuleColliders)
			{
				if (capsuleCollider != null && capsuleCollider.gameObject == KILFPECINGN.gameObject)
				{
					return true;
				}
			}
			ClothSphereColliderPair[] sphereColliders = cloth.sphereColliders;
			for (int j = 0; j < sphereColliders.Length; j++)
			{
				ClothSphereColliderPair clothSphereColliderPair = sphereColliders[j];
				if (clothSphereColliderPair.first != null && clothSphereColliderPair.first.gameObject == KILFPECINGN.gameObject)
				{
					return true;
				}
				if (clothSphereColliderPair.second != null && clothSphereColliderPair.second.gameObject == KILFPECINGN.gameObject)
				{
					return true;
				}
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(PJLKHAFJNOF))]
	private IEnumerator JFPMEPONEHO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PJLKHAFJNOF(0)
		{
			_003C_003E4__this = this
		};
	}

	private void OBIHMPIOOPO()
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			muscles[i].index = i;
			if (muscles[i].broadcaster != null)
			{
				muscles[i].broadcaster.muscleIndex = i;
			}
			if (muscles[i].jointBreakBroadcaster != null)
			{
				muscles[i].jointBreakBroadcaster.muscleIndex = i;
			}
		}
		IDGDLDIPIBP = false;
		CBIDFEICEGL = false;
		PPGMLIBAOHH();
		GLFAJDOHHKD();
		GDJFICOOJLO();
		if (LOJFICFPBBE.Length != muscles.Length)
		{
			Array.Resize(ref LOJFICFPBBE, muscles.Length);
			Array.Resize(ref HMAMOAOJGOL, muscles.Length);
			Array.Resize(ref AEKNFKOBBOI, muscles.Length);
			Array.Resize(ref FIDGAGGENAC, muscles.Length);
		}
		propMuscles = GetComponentsInChildren<PropMuscle>();
		ADMKKOKFDPB = PACIECPKODO();
		if (OnHierarchyChanged != null)
		{
			OnHierarchyChanged();
		}
	}

	public void GKOCLDMJGOP(ConfigurableJoint KKACALCKBHA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: ldloca 74 (out-of-bounds)*/;
		/*Error near IL_000a: Not a type handle*/;
	}

	private void FGLNECFDJPJ(BehaviourBase PKLGAOKENDO)
	{
		BehaviourBase[] array = behaviours;
		foreach (BehaviourBase behaviourBase in array)
		{
			behaviourBase.enabled = behaviourBase == PKLGAOKENDO;
			if (behaviourBase.enabled)
			{
				behaviourBase.GPIJEPMACPH();
			}
		}
	}

	private void MJBEJGGFBPK(ConfigurableJoint KKACALCKBHA, ref int[] EADDBJIPOOH, ref bool[] PKOMEKJOLKI)
	{
		if (KKACALCKBHA == null)
		{
			return;
		}
		int num = DOGKGJHIEHO(KKACALCKBHA);
		if (num == -1)
		{
			return;
		}
		Array.Resize(ref EADDBJIPOOH, EADDBJIPOOH.Length + 1);
		EADDBJIPOOH[EADDBJIPOOH.Length - 1] = num;
		PKOMEKJOLKI[num] = true;
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i != num && muscles[i].joint.connectedBody == KKACALCKBHA.GetComponent<Rigidbody>())
			{
				MJBEJGGFBPK(muscles[i].joint, ref EADDBJIPOOH, ref PKOMEKJOLKI);
			}
		}
	}

	public void JIIEMMEDFAK()
	{
		HMHJJJNECNA = 0f;
		LPNJIKILCKK = false;
		mode = Mode.Disabled;
		GCDMJNOIPGI = mode;
		GLABHADDDGJ = mode;
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].rigidbody.gameObject.SetActive(value: false);
		}
	}

	public void OIAOFIHMMJA(HumanBodyBones FBJODLIKPGF, float LLPIHEOHEFM, float ONCGNBEENBD = 1f, float HLLGOLNILBG = 1f, float LNAOMDAFBNM = 1f)
	{
		if (DEGFPHPMEGM())
		{
			int num = DPIMAGJDGDC(FBJODLIKPGF);
			if (num != -1)
			{
				OIAOFIHMMJA(num, LLPIHEOHEFM, ONCGNBEENBD, HLLGOLNILBG, LNAOMDAFBNM);
			}
		}
	}

	public bool AFFJPPPMDLD(bool GFNKLLBLKLK)
	{
		if (muscles == null)
		{
			if (GFNKLLBLKLK)
			{
				UnityEngine.Debug.LogError("PuppetMaster Muscles is null.", transform);
			}
			return false;
		}
		if (muscles.Length == 0)
		{
			if (GFNKLLBLKLK)
			{
				UnityEngine.Debug.LogError("PuppetMaster has no muscles.", transform);
			}
			return false;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i] == null)
			{
				if (GFNKLLBLKLK)
				{
					UnityEngine.Debug.LogError("Muscle is null, PuppetMaster muscle setup is invalid.", transform);
				}
				return false;
			}
			if (!muscles[i].AFFJPPPMDLD(GFNKLLBLKLK))
			{
				return false;
			}
		}
		if (targetRoot == null)
		{
			if (GFNKLLBLKLK)
			{
				UnityEngine.Debug.LogError("'Target Root' of PuppetMaster is null.");
			}
			return false;
		}
		transform.position = targetRoot.position;
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			muscle.joint.transform.SetPositionAndRotation(muscle.target.position, muscle.target.rotation);
		}
		Physics.SyncTransforms();
		if (muscles[0].joint.connectedBody != null && muscles.Length > 1)
		{
			for (int k = 1; k < muscles.Length; k++)
			{
				if (muscles[k].joint.GetComponent<Rigidbody>() == muscles[0].joint.connectedBody)
				{
					if (GFNKLLBLKLK)
					{
						UnityEngine.Debug.LogError("The first muscle needs to be the one that all the others are connected to (the hips).", transform);
					}
					return false;
				}
			}
		}
		for (int l = 0; l < muscles.Length; l++)
		{
			if (Vector3.SqrMagnitude(muscles[l].joint.transform.position - muscles[l].target.position) > 0.001f)
			{
				if (GFNKLLBLKLK)
				{
					UnityEngine.Debug.LogError("The position of each muscle needs to match with the position of its target. Muscle '" + muscles[l].joint.name + "' position does not match with its target. Right-click on the PuppetMaster component's header and select 'Fix Muscle Positions' from the context menu.", muscles[l].joint.transform);
				}
				return false;
			}
		}
		FHODOEHNICP(100f, GFNKLLBLKLK: true);
		return true;
	}

	private void BMNHDHCDAMO(Transform DGNLLBGCHJG)
	{
		ConfigurableJoint[] componentsInChildren = base.transform.GetComponentsInChildren<ConfigurableJoint>();
		if (componentsInChildren.Length == 0)
		{
			UnityEngine.Debug.LogWarning("No ConfigurableJoints found, can not build PuppetMaster. Please create ConfigurableJoints to connect the ragdoll bones together.", base.transform);
			return;
		}
		Animator componentInChildren = targetRoot.GetComponentInChildren<Animator>();
		Transform[] componentsInChildren2 = DGNLLBGCHJG.GetComponentsInChildren<Transform>();
		muscles = new Muscle[componentsInChildren.Length];
		int num = -1;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			muscles[i] = new Muscle();
			muscles[i].joint = componentsInChildren[i];
			muscles[i].name = componentsInChildren[i].name;
			muscles[i].props = new Muscle.Props(1f, 1f, 1f, 1f);
			if (muscles[i].joint.connectedBody == null && num == -1)
			{
				num = i;
			}
			Transform[] array = componentsInChildren2;
			foreach (Transform transform in array)
			{
				if (transform.name == componentsInChildren[i].name)
				{
					muscles[i].target = transform;
					if (componentInChildren != null)
					{
						muscles[i].props.group = IGEJLEJJPMM(componentInChildren, muscles[i].target);
					}
					break;
				}
			}
		}
		if (num != 0)
		{
			Muscle muscle = muscles[0];
			Muscle muscle2 = muscles[num];
			muscles[num] = muscle;
			muscles[0] = muscle2;
		}
		bool flag = true;
		Muscle[] array2 = muscles;
		foreach (Muscle muscle3 in array2)
		{
			if (muscle3.target == null)
			{
				UnityEngine.Debug.LogWarning("No target Transform found for PuppetMaster muscle " + muscle3.joint.name + ". Please assign manually.", base.transform);
			}
			if (muscle3.props.group != muscles[0].props.group)
			{
				flag = false;
			}
		}
		if (flag)
		{
			UnityEngine.Debug.LogWarning("Muscle groups need to be assigned in the PuppetMaster!", base.transform);
		}
	}

	private void EHLBPDBIBEJ(bool PDLHBOKPGJN = false)
	{
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GGMBBFPLMHH();
		}
		array = muscles;
		foreach (Muscle muscle in array)
		{
			muscle.joint.gameObject.SetActive(value: true);
			if (PDLHBOKPGJN)
			{
				muscle.rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			}
			muscle.OBNJMHCDLAO(PDLHBOKPGJN);
			muscle.rigidbody.velocity = Vector3.zero;
			muscle.rigidbody.angularVelocity = Vector3.zero;
		}
		JCCAAGDJPLA();
		DIIELFEDCEA();
		array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].MIJIAMFGIAD();
		}
	}

	public void KKCCBLJLJDE(ConfigurableJoint KKACALCKBHA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: ldloca 74 (out-of-bounds)*/;
		/*Error near IL_000a: Not a type handle*/;
	}

	private void PPGMLIBAOHH()
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			muscles[i].parentIndexes = new int[0];
			if (muscles[i].joint.connectedBody != null)
			{
				ACENHHMNKLA(muscles[i].joint.connectedBody.GetComponent<ConfigurableJoint>(), ref muscles[i].parentIndexes);
			}
			muscles[i].childIndexes = new int[0];
			muscles[i].childFlags = new bool[muscles.Length];
			for (int j = 0; j < muscles.Length; j++)
			{
				if (i != j && muscles[j].joint.connectedBody == muscles[i].rigidbody)
				{
					MJBEJGGFBPK(muscles[j].joint, ref muscles[i].childIndexes, ref muscles[i].childFlags);
				}
			}
		}
	}

	public void GLOEMJJEBPG(float HKBKMKOIBMD)
	{
		if (!DEGFPHPMEGM() || HKBKMKOIBMD <= 0f || !CBIDFEICEGL)
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i == 0)
			{
				muscles[i].target.position = Vector3.Lerp(muscles[i].target.position, muscles[i].targetSampledPosition, HKBKMKOIBMD);
			}
			muscles[i].target.rotation = Quaternion.Lerp(muscles[i].target.rotation, muscles[i].targetSampledRotation, HKBKMKOIBMD);
		}
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			muscle.positionOffset = muscle.target.position - muscle.rigidbody.position;
		}
	}

	private void JLGMHPCDGPG(Muscle GGJHPICOAOI)
	{
		GGJHPICOAOI.state.OKOMGEOFHIP = false;
		if (IHFNNGEKEBJ != State.Frozen && !GGJHPICOAOI.isPropMuscle)
		{
			GGJHPICOAOI.target.position = GGJHPICOAOI.targetAnimatedPosition;
			GGJHPICOAOI.target.rotation = GGJHPICOAOI.targetAnimatedWorldRotation;
		}
		if (GGJHPICOAOI != muscles[0])
		{
			GGJHPICOAOI.joint.xMotion = ConfigurableJointMotion.Locked;
			GGJHPICOAOI.joint.yMotion = ConfigurableJointMotion.Locked;
			GGJHPICOAOI.joint.zMotion = ConfigurableJointMotion.Locked;
			if (!PMFFKIGLJHC && GGJHPICOAOI.joint.connectedBody != null)
			{
				GGJHPICOAOI.transform.parent = GGJHPICOAOI.joint.connectedBody.transform;
			}
		}
		bool flag = false;
		if (GGJHPICOAOI.joint.connectedBody != null && !GGJHPICOAOI.joint.connectedBody.gameObject.activeInHierarchy)
		{
			flag = true;
		}
		if (GGJHPICOAOI.joint.connectedBody == null && (GCDMJNOIPGI == Mode.Disabled || IHFNNGEKEBJ == State.Frozen))
		{
			flag = true;
		}
		if (flag)
		{
			GGJHPICOAOI.joint.gameObject.SetActive(value: false);
		}
		else if (!GGJHPICOAOI.joint.gameObject.activeInHierarchy || GGJHPICOAOI.state.KKLJMHPIGBK)
		{
			GGJHPICOAOI.GGMBBFPLMHH();
			GGJHPICOAOI.joint.gameObject.SetActive(value: true);
		}
		else if (IHFNNGEKEBJ != State.Frozen)
		{
			GGJHPICOAOI.MIJIAMFGIAD();
		}
		if (GCDMJNOIPGI == Mode.Kinematic)
		{
			GGJHPICOAOI.OBNJMHCDLAO(BHPNAHLMIHE: true);
		}
		if (IHFNNGEKEBJ == State.Dead)
		{
			GGJHPICOAOI.JKIHEAGLCAF();
			GGJHPICOAOI.PIOOADOCPGJ(muscleWeight * stateSettings.deadMuscleWeight, muscleSpring, muscleDamper + stateSettings.deadMuscleDamper);
		}
		GGJHPICOAOI.state.KKLJMHPIGBK = false;
		GGJHPICOAOI.PAGKNMNPGJP();
		GGJHPICOAOI.state.NKBIPFFAAFI = 1f;
		GGJHPICOAOI.state.IKEEMGOLNHB = 1f;
		GGJHPICOAOI.state.MBGALDIPGEM = 1f;
		GGJHPICOAOI.state.CEPBEACNMEN = 1f;
		GGJHPICOAOI.state.KGJIDPEBCLK = 1f;
		FPGCGNMLMFO(GGJHPICOAOI);
		GGJHPICOAOI.LNJFCJEGIAF(!angularLimits);
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].JECFPPBGIOL(GGJHPICOAOI);
		}
		if (OnMuscleReconnected != null)
		{
			OnMuscleReconnected(GGJHPICOAOI);
		}
	}

	public void PDEJHGJAKKO()
	{
		state = State.Frozen;
	}

	private void INKMNMGAGLH(Transform GIANBBJADPH, Color DEMILDDLMBN)
	{
		for (int i = 0; i < GIANBBJADPH.childCount; i++)
		{
			UnityEngine.Debug.DrawLine(GIANBBJADPH.position, GIANBBJADPH.GetChild(i).position, DEMILDDLMBN);
			INKMNMGAGLH(GIANBBJADPH.GetChild(i), DEMILDDLMBN);
		}
	}

	public void IFJCMEMOFMF()
	{
		mode = Mode.Kinematic;
	}

	private void OLFJCDOCPEA()
	{
		CKBCHAEBALB = false;
		if (GCDMJNOIPGI == Mode.Disabled)
		{
			UnityEngine.Debug.LogError("Can not rebuild a puppet in Disabled mode");
			return;
		}
		NOFBBPDHHOP = DCCFECHJEEH[0].target.position;
		ONIBNKAEDJI = DCCFECHJEEH[0].target.rotation;
		Muscle[] dCCFECHJEEH = DCCFECHJEEH;
		for (int i = 0; i < dCCFECHJEEH.Length; i++)
		{
			dCCFECHJEEH[i].FDCHEKJPFDJ();
		}
		dCCFECHJEEH = DCCFECHJEEH;
		foreach (Muscle muscle in dCCFECHJEEH)
		{
			if (!BENGCFPBJEI(muscle.joint))
			{
				KAAKOAIBGLP(muscle.joint, muscle.target, muscle.rebuildConnectedBody, muscle.rebuildTargetParent);
			}
		}
		JCCAAGDJPLA();
		NCBIJIMNHEC();
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ICECPBCCPFM();
		}
		JMNMMAMFIDM = true;
	}

	[IteratorStateMachine(typeof(OHCJIJMIGMM))]
	private IEnumerator IFHKGDFIODO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OHCJIJMIGMM(0)
		{
			_003C_003E4__this = this
		};
	}

	public void ECIOGCPCGNH(HumanBodyBones FBJODLIKPGF, float LLPIHEOHEFM, float ONCGNBEENBD = 1f, float HLLGOLNILBG = 1f, float LNAOMDAFBNM = 1f)
	{
		if (DEGFPHPMEGM())
		{
			int num = DPIMAGJDGDC(FBJODLIKPGF);
			if (num != -1)
			{
				ECIOGCPCGNH(num, LLPIHEOHEFM, ONCGNBEENBD, HLLGOLNILBG, LNAOMDAFBNM);
			}
		}
	}

	private void GLFAJDOHHKD()
	{
		for (int i = 0; i < muscles.Length; i++)
		{
			muscles[i].kinshipDegrees = new int[muscles.Length];
			PHHGJMKMACJ(ref muscles[i].kinshipDegrees, 1, i);
			BJJGHAPGMID(ref muscles[i].kinshipDegrees, 1, i);
		}
	}

	public Muscle PCOEAHJLFBM(Rigidbody BJGFAKLLEGD)
	{
		int num = DPIMAGJDGDC(BJGFAKLLEGD);
		if (num == -1)
		{
			return null;
		}
		return muscles[num];
	}

	private bool HKIEKKBBAIH()
	{
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].rigidbody.velocity.sqrMagnitude > stateSettings.maxFreezeSqrVelocity)
			{
				return false;
			}
		}
		return true;
	}

	public int DPIMAGJDGDC(HumanBodyBones FBJODLIKPGF)
	{
		if (!DEGFPHPMEGM())
		{
			return -1;
		}
		if (DPKKOIOBJKH == null)
		{
			UnityEngine.Debug.LogWarning("PuppetMaster 'Target Root' has no Animator component on it nor on its children.", transform);
			return -1;
		}
		if (!DPKKOIOBJKH.isHuman)
		{
			UnityEngine.Debug.LogWarning("PuppetMaster target's Animator does not belong to a Humanoid, can hot get human muscle index.", transform);
			return -1;
		}
		Transform boneTransform = DPKKOIOBJKH.GetBoneTransform(FBJODLIKPGF);
		if (boneTransform == null)
		{
			UnityEngine.Debug.LogWarning("PuppetMaster target's Avatar does not contain a bone Transform for " + FBJODLIKPGF, transform);
			return -1;
		}
		return DPIMAGJDGDC(boneTransform);
	}

	private void ANOFLIOMIIA()
	{
		if (!HKIEKKBBAIH())
		{
			return;
		}
		EAKOJMOAGDL(BHPNAHLMIHE: false);
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].joint.gameObject.SetActive(value: false);
		}
		BehaviourBase[] array2 = behaviours;
		foreach (BehaviourBase behaviourBase in array2)
		{
			behaviourBase.PDEJHGJAKKO();
			if (behaviourBase.gameObject.activeSelf)
			{
				behaviourBase.deactivated = true;
				behaviourBase.gameObject.SetActive(value: false);
			}
		}
		LHOAJADLBKN = false;
		IHFNNGEKEBJ = State.Frozen;
		if (OnFreeze != null)
		{
			OnFreeze();
		}
		if (stateSettings.freezePermanently)
		{
			if (behaviours.Length != 0 && behaviours[0] != null)
			{
				UnityEngine.Object.Destroy(behaviours[0].transform.parent.gameObject);
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public void LMHFJLNDNEC()
	{
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle.joint != null)
			{
				muscle.joint.transform.parent = ((muscle.joint.connectedBody != null) ? muscle.joint.connectedBody.transform : transform);
			}
		}
		PMFFKIGLJHC = false;
	}

	private void CCEMMCIJGMM()
	{
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			bool flag = false;
			if (componentsInChildren[i].GetComponent<Rigidbody>() != null || componentsInChildren[i].GetComponent<ConfigurableJoint>() != null)
			{
				flag = true;
			}
			if (componentsInChildren[i].GetComponent<Collider>() != null && componentsInChildren[i].GetComponent<Rigidbody>() == null)
			{
				flag = true;
			}
			if (componentsInChildren[i].GetComponent<CharacterController>() != null)
			{
				flag = false;
			}
			if (!flag)
			{
				Transform[] array = new Transform[componentsInChildren[i].childCount];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = componentsInChildren[i].GetChild(j);
				}
				for (int k = 0; k < array.Length; k++)
				{
					array[k].parent = componentsInChildren[i].parent;
				}
				UnityEngine.Object.DestroyImmediate(componentsInChildren[i].gameObject);
			}
		}
	}

	public void OJABJCCPPKH()
	{
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle.joint != null && muscle.target != null)
			{
				muscle.joint.transform.position = muscle.target.position;
				muscle.joint.transform.rotation = muscle.target.rotation;
			}
		}
	}

	private bool JIJENONKPIO()
	{
		if (!JOHCLJKEGLP)
		{
			return false;
		}
		Muscle[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].rigidbody.interpolation != RigidbodyInterpolation.None)
			{
				return true;
			}
		}
		return false;
	}

	private static Muscle.Group IGEJLEJJPMM(Animator JODIKCJCEIP, Transform GIANBBJADPH)
	{
		if (!JODIKCJCEIP.isHuman)
		{
			return Muscle.Group.Hips;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Chest))
		{
			return Muscle.Group.Spine;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Head))
		{
			return Muscle.Group.Head;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.Hips))
		{
			return Muscle.Group.Hips;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftFoot))
		{
			return Muscle.Group.Foot;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftHand))
		{
			return Muscle.Group.Hand;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftLowerArm))
		{
			return Muscle.Group.Arm;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftLowerLeg))
		{
			return Muscle.Group.Leg;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftUpperArm))
		{
			return Muscle.Group.Arm;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.LeftUpperLeg))
		{
			return Muscle.Group.Leg;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightFoot))
		{
			return Muscle.Group.Foot;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightHand))
		{
			return Muscle.Group.Hand;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightLowerArm))
		{
			return Muscle.Group.Arm;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightLowerLeg))
		{
			return Muscle.Group.Leg;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightUpperArm))
		{
			return Muscle.Group.Arm;
		}
		if (GIANBBJADPH == JODIKCJCEIP.GetBoneTransform(HumanBodyBones.RightUpperLeg))
		{
			return Muscle.Group.Leg;
		}
		return Muscle.Group.Spine;
	}

	private void EAKOJMOAGDL(bool BHPNAHLMIHE)
	{
		HPGOALLAJCC = false;
		if (DPKKOIOBJKH != null)
		{
			DPKKOIOBJKH.enabled = BHPNAHLMIHE;
		}
		if (NNKJLPFEGCO != null)
		{
			NNKJLPFEGCO.enabled = BHPNAHLMIHE;
		}
	}

	public void EKPABBJCAKC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= muscles.Length)
		{
			UnityEngine.Debug.LogError("PuppetMaster.ReconnectMuscleRecursive() called with out of range index: " + JFDBEBMJNEE, transform);
			return;
		}
		if (JFDBEBMJNEE > 0)
		{
			JFDBEBMJNEE = AIADJDCFEOL(JFDBEBMJNEE);
		}
		FIDGAGGENAC[JFDBEBMJNEE] = true;
		if (muscles[JFDBEBMJNEE].state.KKLJMHPIGBK)
		{
			muscles[JFDBEBMJNEE].joint.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < muscles[JFDBEBMJNEE].childIndexes.Length; i++)
		{
			int num = muscles[JFDBEBMJNEE].childIndexes[i];
			if (muscles[num].state.KKLJMHPIGBK)
			{
				muscles[num].joint.gameObject.SetActive(value: false);
			}
		}
	}

	public void FNFONCKCBAP()
	{
		mode = Mode.Active;
	}

	protected virtual void DGLHBDCOPAO()
	{
		if (state == AGJFLBMADJA || GCLIJACBCMO)
		{
			return;
		}
		if (LHOAJADLBKN)
		{
			if (state == State.Alive)
			{
				IHFNNGEKEBJ = State.Dead;
				AGJFLBMADJA = State.Dead;
				LHOAJADLBKN = false;
			}
			else if (state == State.Dead)
			{
				AGJFLBMADJA = State.Dead;
				LHOAJADLBKN = false;
				return;
			}
			if (LHOAJADLBKN)
			{
				return;
			}
		}
		if (AGJFLBMADJA == State.Alive)
		{
			if (state == State.Dead)
			{
				StartCoroutine(AHPBAJOKOMO(JAKALCMPLPG: false));
			}
			else if (state == State.Frozen)
			{
				StartCoroutine(AHPBAJOKOMO(JAKALCMPLPG: true));
			}
		}
		else if (AGJFLBMADJA == State.Dead)
		{
			if (state == State.Alive)
			{
				GMJCMMPAJBE();
			}
			else if (state == State.Frozen)
			{
				GNHGNOHIEAL();
			}
		}
		else if (AGJFLBMADJA == State.Frozen)
		{
			if (state == State.Alive)
			{
				MOCGBEHHJIP();
			}
			else if (state == State.Dead)
			{
				LNKGNBAKPLM();
			}
		}
		AGJFLBMADJA = state;
	}

	public void CNFHLCMEMOJ(Muscle GGJHPICOAOI)
	{
		if (manualInternalCollisionControl)
		{
			return;
		}
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle != GGJHPICOAOI)
			{
				GGJHPICOAOI.CNFHLCMEMOJ(muscle);
			}
		}
	}

	public void ANGLPNEHDMB(StateSettings EFKCLLOECEK)
	{
		stateSettings = EFKCLLOECEK;
		state = State.Dead;
	}

	public bool MBOFMMALBLE(int CLCLPKCGMOD)
	{
		return FIDGAGGENAC[CLCLPKCGMOD];
	}

	public void ANGLPNEHDMB()
	{
		state = State.Dead;
	}

	protected virtual void Update()
	{
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DAOBMLKJHPP(Time.deltaTime);
		}
		if (JOHCLJKEGLP && DEBMAFOLKGA && muscles.Length != 0)
		{
			if (HPGOALLAJCC)
			{
				DPKKOIOBJKH.enabled = true;
				HPGOALLAJCC = false;
			}
			if (FLOCOKDOILD == UpdateMode.Normal)
			{
				FEJDMCIHAPA();
			}
		}
	}

	public int DPIMAGJDGDC(Transform IEELGIJIDAL)
	{
		if (!DEGFPHPMEGM())
		{
			return -1;
		}
		if (IEELGIJIDAL == null)
		{
			UnityEngine.Debug.LogWarning("Target is null, can not get muscle index.", transform);
			return -1;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (muscles[i].target == IEELGIJIDAL)
			{
				return i;
			}
		}
		UnityEngine.Debug.LogWarning("No muscle with target " + IEELGIJIDAL.name + "found on the PuppetMaster.", transform);
		return -1;
	}

	private void INLFFLOEAIH()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page8.html");
	}

	public void NCBIJIMNHEC()
	{
		if (!manualAngularLimitControl)
		{
			NDFJJKHODIG = !angularLimits;
		}
	}

	private void DIJEBFFMCGA()
	{
		JOHCLJKEGLP = false;
		if (muscles.Length != 0 && muscles[0].target != null && targetRoot == null)
		{
			targetRoot = KFOFLJLLJMM(muscles[0].target);
		}
		if (targetRoot != null && DPKKOIOBJKH == null)
		{
			DPKKOIOBJKH = targetRoot.GetComponentInChildren<Animator>();
			if (DPKKOIOBJKH == null)
			{
				NNKJLPFEGCO = targetRoot.GetComponentInChildren<Animation>();
			}
		}
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return;
		}
		if (humanoidConfig != null && DPKKOIOBJKH != null && DPKKOIOBJKH.isHuman)
		{
			humanoidConfig.KJJDCAEPAGF(this);
		}
		OOMDHFIMCPE = DPKKOIOBJKH == null && NNKJLPFEGCO != null;
		behaviours = transform.GetComponentsInChildren<BehaviourBase>();
		if (behaviours.Length == 0 && transform.parent != null)
		{
			behaviours = transform.parent.GetComponentsInChildren<BehaviourBase>();
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			muscles[i].DIJEBFFMCGA(muscles);
			if (behaviours.Length != 0)
			{
				muscles[i].broadcaster = muscles[i].joint.gameObject.GetComponent<MuscleCollisionBroadcaster>();
				if (muscles[i].broadcaster == null)
				{
					muscles[i].broadcaster = muscles[i].joint.gameObject.AddComponent<MuscleCollisionBroadcaster>();
				}
				muscles[i].broadcaster.puppetMaster = this;
				muscles[i].broadcaster.muscleIndex = i;
			}
			muscles[i].jointBreakBroadcaster = muscles[i].joint.gameObject.GetComponent<JointBreakBroadcaster>();
			if (muscles[i].jointBreakBroadcaster == null)
			{
				muscles[i].jointBreakBroadcaster = muscles[i].joint.gameObject.AddComponent<JointBreakBroadcaster>();
			}
			muscles[i].jointBreakBroadcaster.puppetMaster = this;
			muscles[i].jointBreakBroadcaster.muscleIndex = i;
		}
		OBIHMPIOOPO();
		PropMuscle[] array = propMuscles;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].DFFODAOPDON();
		}
		PMFFKIGLJHC = EOJBBFJEIKB();
		JCCAAGDJPLA();
		NCBIJIMNHEC();
		JOHCLJKEGLP = true;
		BehaviourBase[] array2 = behaviours;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].puppetMaster = this;
		}
		array2 = behaviours;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].DIJEBFFMCGA();
		}
		DGLHBDCOPAO();
		CDBKPEDPEPG();
		Muscle[] array3 = muscles;
		for (int j = 0; j < array3.Length; j++)
		{
			array3[j].DIIELFEDCEA();
		}
		FOIFDGCHHPL();
		if (Singleton<PuppetMasterSettings>.BJNGHCLFJAL != null)
		{
			Singleton<PuppetMasterSettings>.BJNGHCLFJAL.HBADCEFODGB(this);
		}
		bool flag = false;
		array2 = behaviours;
		foreach (BehaviourBase behaviourBase in array2)
		{
			if (behaviourBase is BehaviourPuppet && behaviourBase.enabled)
			{
				FGLNECFDJPJ(behaviourBase);
				flag = true;
				break;
			}
		}
		if (!flag && behaviours.Length != 0)
		{
			array2 = behaviours;
			foreach (BehaviourBase behaviourBase2 in array2)
			{
				if (behaviourBase2.enabled)
				{
					FGLNECFDJPJ(behaviourBase2);
					break;
				}
			}
		}
		DCCFECHJEEH = (Muscle[])muscles.Clone();
		if (OnPostInitiate != null)
		{
			OnPostInitiate();
		}
		if (!DEBMAFOLKGA)
		{
			enabled = false;
		}
	}

	public void FDCHEKJPFDJ()
	{
		CKBCHAEBALB = true;
	}

	public void BIAJCNLCOEC()
	{
		if (!DEGFPHPMEGM())
		{
			return;
		}
		MIHGCFKKJMG = true;
		if (!IDGDLDIPIBP)
		{
			MIHGCFKKJMG = true;
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i == 0)
			{
				muscles[i].targetSampledPosition = muscles[i].targetMappedPosition;
			}
			muscles[i].targetSampledRotation = muscles[i].targetMappedRotation;
		}
		CBIDFEICEGL = true;
	}

	public void CIJAGLDMLAI()
	{
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DPJNLBCDLNA(FEDOJEFPNCB);
		}
		if (muscles.Length == 0)
		{
			return;
		}
		if (JOHCLJKEGLP)
		{
			DGLHBDCOPAO();
			CDBKPEDPEPG();
			if (!HMHBMJMJJBJ)
			{
				mappingWeight = Mathf.Clamp(mappingWeight, 0f, 1f);
				float num = mappingWeight * HMHJJJNECNA;
				if (num > 0f)
				{
					if (JLDANEKNAAH)
					{
						for (int j = 0; j < muscles.Length; j++)
						{
							muscles[j].FFAHJOPCPBL(num);
						}
					}
				}
				else if (GCDMJNOIPGI == Mode.Kinematic)
				{
					MIJIAMFGIAD();
				}
				array = behaviours;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].KPNFEDAMEAH(FEDOJEFPNCB);
				}
				if (OnWrite != null)
				{
					OnWrite();
				}
				FOIFDGCHHPL();
				Muscle[] array2 = muscles;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].KDKBOLIJDJI();
				}
			}
			if (mapDisconnectedMuscles)
			{
				for (int k = 0; k < muscles.Length; k++)
				{
					muscles[k].JNPEAPINJBJ();
				}
			}
			if (LHOAJADLBKN)
			{
				ANOFLIOMIIA();
			}
		}
		if (JMNMMAMFIDM)
		{
			DCCFECHJEEH[0].target.position = NOFBBPDHHOP;
			DCCFECHJEEH[0].target.rotation = ONIBNKAEDJI;
			Muscle[] array2 = muscles;
			foreach (Muscle obj in array2)
			{
				obj.MIJIAMFGIAD();
				obj.PAGKNMNPGJP();
			}
			JMNMMAMFIDM = false;
		}
		if (OnPostLateUpdate != null)
		{
			OnPostLateUpdate();
		}
	}

	public Transform KFOFLJLLJMM(Transform GIANBBJADPH)
	{
		if (GIANBBJADPH.parent == null)
		{
			return null;
		}
		foreach (Transform item in GIANBBJADPH.parent)
		{
			if (item == transform)
			{
				return GIANBBJADPH;
			}
		}
		return KFOFLJLLJMM(GIANBBJADPH.parent);
	}

	public void AMMCMDLEJNC()
	{
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (muscle.joint != null && muscle.target != null)
			{
				muscle.joint.transform.position = muscle.target.position;
			}
		}
	}

	private void ADGNDOIMLHK()
	{
		Muscle[] array = muscles;
		foreach (Muscle muscle in array)
		{
			if (!muscle.state.OKOMGEOFHIP)
			{
				muscle.rigidbody.gameObject.SetActive(value: false);
			}
		}
		GCDMJNOIPGI = Mode.Disabled;
		LPNJIKILCKK = false;
	}

	public void OONADBGAAEP(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, bool BJLMHLMBNJC)
	{
		NNJJLHHLMCB = true;
		OAKBEGGINMF = OPADFCOKLIM;
		MAMLCCOPHLB = LLKOLAIIBDB;
		CAOLGKIHIMD = BJLMHLMBNJC;
		if (GCDMJNOIPGI == Mode.Disabled)
		{
			DIIELFEDCEA();
		}
	}

	public void FKDIINGDGJM(ConfigurableJoint KKACALCKBHA, bool HLLJKAGFILA, bool OPOLGJJIKPL = false, MuscleRemoveMode FHJNMPEKDCM = MuscleRemoveMode.Sever)
	{
		if (!DEGFPHPMEGM())
		{
			return;
		}
		if (KKACALCKBHA == null)
		{
			UnityEngine.Debug.LogWarning("RemoveMuscleRecursive was called with a null 'joint' reference.", transform);
			return;
		}
		if (!BENGCFPBJEI(KKACALCKBHA))
		{
			UnityEngine.Debug.LogWarning("No Muscle with the specified joint was found, can not remove muscle.", transform);
			return;
		}
		int num = DPIMAGJDGDC(KKACALCKBHA);
		Muscle[] array = new Muscle[muscles.Length - (muscles[num].childIndexes.Length + 1)];
		int num2 = 0;
		for (int i = 0; i < muscles.Length; i++)
		{
			if (i != num && !muscles[num].childFlags[i])
			{
				array[num2] = muscles[i];
				num2++;
				continue;
			}
			if (muscles[i].broadcaster != null)
			{
				muscles[i].broadcaster.enabled = false;
				UnityEngine.Object.Destroy(muscles[i].broadcaster);
			}
			if (muscles[i].jointBreakBroadcaster != null)
			{
				muscles[i].jointBreakBroadcaster.enabled = false;
				UnityEngine.Object.Destroy(muscles[i].jointBreakBroadcaster);
			}
		}
		switch (FHJNMPEKDCM)
		{
		case MuscleRemoveMode.Sever:
		{
			HCBHPHNPCFM(muscles[num].joint);
			for (int k = 0; k < muscles[num].childIndexes.Length; k++)
			{
				OOMLNACAKHB(muscles[muscles[num].childIndexes[k]].joint);
			}
			break;
		}
		case MuscleRemoveMode.Explode:
		{
			HCBHPHNPCFM(muscles[num].joint);
			for (int l = 0; l < muscles[num].childIndexes.Length; l++)
			{
				HCBHPHNPCFM(muscles[muscles[num].childIndexes[l]].joint);
			}
			break;
		}
		case MuscleRemoveMode.Numb:
		{
			OOMLNACAKHB(muscles[num].joint);
			for (int j = 0; j < muscles[num].childIndexes.Length; j++)
			{
				OOMLNACAKHB(muscles[muscles[num].childIndexes[j]].joint);
			}
			break;
		}
		}
		muscles[num].transform.parent = null;
		for (int m = 0; m < muscles[num].childIndexes.Length; m++)
		{
			if (FHJNMPEKDCM == MuscleRemoveMode.Explode || muscles[muscles[num].childIndexes[m]].transform.parent == transform)
			{
				muscles[muscles[num].childIndexes[m]].transform.parent = null;
			}
		}
		BehaviourBase[] array2 = behaviours;
		foreach (BehaviourBase behaviourBase in array2)
		{
			behaviourBase.AHLEJGHEMKM(muscles[num]);
			for (int num3 = 0; num3 < muscles[num].childIndexes.Length; num3++)
			{
				Muscle gGJHPICOAOI = muscles[muscles[num].childIndexes[num3]];
				behaviourBase.AHLEJGHEMKM(gGJHPICOAOI);
			}
		}
		if (HLLJKAGFILA)
		{
			muscles[num].target.parent = muscles[num].transform;
			muscles[num].target.position = muscles[num].transform.position;
			muscles[num].target.rotation = muscles[num].transform.rotation * muscles[num].targetRotationRelative;
			for (int num4 = 0; num4 < muscles[num].childIndexes.Length; num4++)
			{
				Muscle muscle = muscles[muscles[num].childIndexes[num4]];
				muscle.target.parent = muscle.transform;
				muscle.target.position = muscle.transform.position;
				muscle.target.rotation = muscle.transform.rotation;
			}
		}
		if (OPOLGJJIKPL)
		{
			if (muscles[num].target.gameObject.GetComponent<AnimationBlocker>() == null)
			{
				muscles[num].target.gameObject.AddComponent<AnimationBlocker>();
			}
			for (int num5 = 0; num5 < muscles[num].childIndexes.Length; num5++)
			{
				Muscle muscle2 = muscles[muscles[num].childIndexes[num5]];
				if (muscle2.target.gameObject.GetComponent<AnimationBlocker>() == null)
				{
					muscle2.target.gameObject.AddComponent<AnimationBlocker>();
				}
			}
		}
		if (OnMuscleRemoved != null)
		{
			OnMuscleRemoved(muscles[num]);
		}
		for (int num6 = 0; num6 < muscles[num].childIndexes.Length; num6++)
		{
			Muscle dOMHJPOHDJA = muscles[muscles[num].childIndexes[num6]];
			if (OnMuscleRemoved != null)
			{
				OnMuscleRemoved(dOMHJPOHDJA);
			}
		}
		if (!FAICKJIHGJL)
		{
			Muscle[] array3 = array;
			foreach (Muscle muscle3 in array3)
			{
				muscle3.DBBHABGFMCL(muscles[num], HKEDOGKOAGN: false);
				for (int num7 = 0; num7 < muscles[num].childIndexes.Length; num7++)
				{
					muscle3.DBBHABGFMCL(muscles[num7], HKEDOGKOAGN: false);
				}
			}
		}
		muscles = array;
		OBIHMPIOOPO();
	}

	public void PDEJHGJAKKO(StateSettings EFKCLLOECEK)
	{
		stateSettings = EFKCLLOECEK;
		state = State.Frozen;
	}

	protected virtual void CDBKPEDPEPG()
	{
		if (!JOHCLJKEGLP)
		{
			return;
		}
		if (GCLIJACBCMO)
		{
			mode = Mode.Active;
		}
		if (!CBEPJGGIKFO)
		{
			mode = Mode.Active;
		}
		BehaviourBase[] array = behaviours;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].APEGKGDLNBF)
			{
				mode = Mode.Active;
				break;
			}
		}
		if (mode == GLABHADDDGJ || LPNJIKILCKK || (GCLIJACBCMO && mode != Mode.Active) || (state != State.Alive && mode != Mode.Active))
		{
			return;
		}
		LPNJIKILCKK = true;
		if (GLABHADDDGJ == Mode.Disabled)
		{
			if (mode == Mode.Kinematic)
			{
				HGDFGCIKBAN();
			}
			else if (mode == Mode.Active)
			{
				StartCoroutine(JFPMEPONEHO());
			}
		}
		else if (GLABHADDDGJ == Mode.Kinematic)
		{
			if (mode == Mode.Disabled)
			{
				ADGNDOIMLHK();
			}
			else if (mode == Mode.Active)
			{
				StartCoroutine(IFHKGDFIODO());
			}
		}
		else if (GLABHADDDGJ == Mode.Active)
		{
			if (mode == Mode.Disabled)
			{
				StartCoroutine(DGGIELIGAIN());
			}
			else if (mode == Mode.Kinematic)
			{
				StartCoroutine(GNMHJMJHPCD());
			}
		}
		GLABHADDDGJ = mode;
	}

	public static PuppetMaster AGGLIEIAJPJ(Transform IEELGIJIDAL, Transform LAHHPFPFJOP, int COLAOMHEEPL, int MMAFGGGLNNG)
	{
		if (LAHHPFPFJOP != IEELGIJIDAL)
		{
			PuppetMaster puppetMaster = LAHHPFPFJOP.gameObject.AddComponent<PuppetMaster>();
			puppetMaster.GBGDPIFGPDB(IEELGIJIDAL, COLAOMHEEPL, MMAFGGGLNNG);
			return puppetMaster;
		}
		return AGGLIEIAJPJ(LAHHPFPFJOP, COLAOMHEEPL, MMAFGGGLNNG);
	}

	private void JAIMFJLNJLN(int JFDBEBMJNEE, ref int[] EADDBJIPOOH)
	{
		int num = EADDBJIPOOH.Length;
		Array.Resize(ref EADDBJIPOOH, EADDBJIPOOH.Length + 1 + muscles[JFDBEBMJNEE].childIndexes.Length);
		EADDBJIPOOH[num] = JFDBEBMJNEE;
		if (muscles[JFDBEBMJNEE].childIndexes.Length != 0)
		{
			for (int i = 0; i < muscles[JFDBEBMJNEE].childIndexes.Length; i++)
			{
				JAIMFJLNJLN(muscles[JFDBEBMJNEE].childIndexes[i], ref EADDBJIPOOH);
			}
		}
	}

	private void FPGCGNMLMFO()
	{
		if (!manualInternalCollisionControl && FAICKJIHGJL != internalCollisions)
		{
			if (internalCollisions)
			{
				DBBHABGFMCL();
			}
			else
			{
				CNFHLCMEMOJ();
			}
		}
	}
}
