using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Behaviours/BehaviourFall")]
[HelpURL("http://root-motion.com/puppetmasterdox/html/page11.html")]
public class BehaviourFall : BehaviourBase
{
	[CompilerGenerated]
	private sealed class NNBLJOBNMHK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BehaviourFall _003C_003E4__this;

		private float _003Cfader_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 50 (out-of-bounds)*/)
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
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 50 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NNBLJOBNMHK(int _003C_003E1__state)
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
			BehaviourFall behaviourFall = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				behaviourFall.IGGJIGCDGHA = 0f;
				behaviourFall.KDDBBOANGCB = false;
				behaviourFall.puppetMaster.DPKKOIOBJKH.CrossFadeInFixedTime(behaviourFall.stateName, behaviourFall.transitionDuration, behaviourFall.layer, behaviourFall.fixedTime);
				Muscle[] muscles = behaviourFall.puppetMaster.muscles;
				foreach (Muscle muscle in muscles)
				{
					muscle.state.NKBIPFFAAFI = 0f;
					muscle.rigidbody.velocity = muscle.mappedVelocity;
					muscle.rigidbody.angularVelocity = muscle.mappedAngularVelocity;
				}
				_003Cfader_003E5__2 = 0f;
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Cfader_003E5__2 < 1f)
			{
				_003Cfader_003E5__2 += Time.deltaTime;
				Muscle[] muscles = behaviourFall.puppetMaster.muscles;
				foreach (Muscle obj in muscles)
				{
					obj.state.NKBIPFFAAFI -= Time.deltaTime;
					obj.state.KGJIDPEBCLK += Time.deltaTime * behaviourFall.blendMappingSpeed;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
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

	private const string IBHODKNHAPH = "BehaviourFall";

	[PCJDMNDKGFL("Animation State")]
	[Tooltip("Animation State to crossfade to when this behaviour is activated.")]
	public string stateName = "Falling";

	[Tooltip("The duration of crossfading to 'State Name'. Value is in seconds.")]
	public float transitionDuration = 0.4f;

	[Tooltip("Layer index containing the destination state. If no layer is specified or layer is -1, the first state that is found with the given name or hash will be played.")]
	public int layer;

	[Tooltip("Start time of the current destination state. Value is in seconds. If no explicit fixedTime is specified or fixedTime value is float.NegativeInfinity, the state will either be played from the start if it's not already playing, or will continue playing from its current time and no transition will happen.")]
	public float fixedTime;

	[PCJDMNDKGFL("Blending")]
	[Tooltip("The layers that will be raycasted against to find colliding objects.")]
	public LayerMask raycastLayers;

	[Tooltip("The parameter in the Animator that blends between catch fall and writhe animations.")]
	public string blendParameter = "FallBlend";

	[Tooltip("The height of the pelvis from the ground at which will blend to writhe animation.")]
	public float writheHeight = 4f;

	[Tooltip("The vertical velocity of the pelvis at which will blend to writhe animation.")]
	public float writheYVelocity = 1f;

	[Tooltip("The speed of blendig between the two falling animations.")]
	public float blendSpeed = 3f;

	[Tooltip("The speed of blending in mapping on activation.")]
	public float blendMappingSpeed = 1f;

	[Tooltip("If false, this behaviour will never end.")]
	[PCJDMNDKGFL("Ending")]
	public bool canEnd;

	[Tooltip("The minimum time since this behaviour activated before it can end.")]
	public float minTime = 1.5f;

	[Tooltip("If the velocity of the pelvis falls below this value, can end the behaviour.")]
	public float maxEndVelocity = 0.5f;

	[Tooltip("Event triggered when all end conditions are met.")]
	public PuppetEvent onEnd;

	private float IGGJIGCDGHA;

	private bool KDDBBOANGCB;

	protected override string KGNDJEHCNCC()
	{
		return "BehaviourFall";
	}

	protected override void HJBGILGCHND()
	{
		APEGKGDLNBF = true;
		StopAllCoroutines();
		StartCoroutine(HPPHOGFJHOG());
	}

	[IteratorStateMachine(typeof(NNBLJOBNMHK))]
	private IEnumerator HPPHOGFJHOG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NNBLJOBNMHK(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void EFECIMHADGC()
	{
		APEGKGDLNBF = false;
	}

	protected override void PAEMALJELEO(float PHLIBECGKMO)
	{
		if ((int)raycastLayers == -1)
		{
			UnityEngine.Debug.LogWarning("BehaviourFall has no layers to raycast to.", transform);
		}
		float target = BBHCLDGCFCH(MKKKEPGPOIB());
		float value = Mathf.MoveTowards(puppetMaster.DPKKOIOBJKH.GetFloat(blendParameter), target, PHLIBECGKMO * blendSpeed);
		puppetMaster.DPKKOIOBJKH.SetFloat(blendParameter, value);
		IGGJIGCDGHA += PHLIBECGKMO;
		if (!KDDBBOANGCB && canEnd && IGGJIGCDGHA >= minTime && !puppetMaster.CNCHJCGJPNG && puppetMaster.muscles[0].rigidbody.velocity.magnitude < maxEndVelocity)
		{
			KDDBBOANGCB = true;
			onEnd.BHJJHABHLIL(puppetMaster);
		}
	}

	protected override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (!(puppetMaster.muscles[0].state.KGJIDPEBCLK < 1f) && !puppetMaster.muscles[0].rigidbody.isKinematic && !puppetMaster.CNCHJCGJPNG)
		{
			puppetMaster.targetRoot.position += puppetMaster.muscles[0].transform.position - puppetMaster.muscles[0].target.position;
			BBFLGPDAIAP(raycastLayers);
		}
	}

	private void IAJOOEPBCPK()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/page11.html");
	}

	public override void JECFPPBGIOL(Muscle GGJHPICOAOI)
	{
		base.JECFPPBGIOL(GGJHPICOAOI);
		GGJHPICOAOI.state.NKBIPFFAAFI = 0f;
		GGJHPICOAOI.state.IKEEMGOLNHB = 1f;
		GGJHPICOAOI.state.MBGALDIPGEM = 1f;
		GGJHPICOAOI.state.CEPBEACNMEN = 1f;
		GGJHPICOAOI.state.KGJIDPEBCLK = 1f;
	}

	private float MKKKEPGPOIB()
	{
		RaycastHit hitInfo = default;
		if (Physics.Raycast(puppetMaster.muscles[0].rigidbody.position, -puppetMaster.targetRoot.up, out hitInfo, 100f, raycastLayers))
		{
			return hitInfo.distance;
		}
		return float.PositiveInfinity;
	}

	private float BBHCLDGCFCH(float PDGDAIIOOBO)
	{
		if (PDGDAIIOOBO > writheHeight)
		{
			return 1f;
		}
		Vector3 lhs = GABLKEBLHNF.KGPBPOKPDNF(puppetMaster.muscles[0].rigidbody.velocity, puppetMaster.targetRoot.up, 1f);
		float num = lhs.magnitude;
		if (Vector3.Dot(lhs, puppetMaster.targetRoot.up) < 0f)
		{
			num = 0f - num;
		}
		if (num > writheYVelocity)
		{
			return 1f;
		}
		return 0f;
	}

	public override void ICECPBCCPFM()
	{
		IGGJIGCDGHA = 0f;
		KDDBBOANGCB = false;
	}

	public override void KFKADENNJKO()
	{
		Muscle[] muscles = puppetMaster.muscles;
		for (int i = 0; i < muscles.Length; i++)
		{
			muscles[i].state.NKBIPFFAAFI = 0f;
		}
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://root-motion.com/puppetmasterdox/html/class_root_motion_1_1_dynamics_1_1_behaviour_fall.html");
	}
}
