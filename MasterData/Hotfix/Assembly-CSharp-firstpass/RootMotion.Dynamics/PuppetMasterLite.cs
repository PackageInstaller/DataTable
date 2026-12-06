using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

public class PuppetMasterLite : MonoBehaviour
{
	public delegate void KAHLBPNLJCC();

	public enum IOLNAIIFNID
	{
		Normal,
		Fixed
	}

	[CompilerGenerated]
	private sealed class DMKHLCPACOL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMasterLite _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
				{
					throw new ArithmeticException();
				}
				/*Error near IL_0003: Read out of bounds.*/;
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
				if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
				{
					throw new ArithmeticException();
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public DMKHLCPACOL(int _003C_003E1__state)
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
			PuppetMasterLite puppetMasterLite = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (puppetMasterLite.blendTime <= 0f)
				{
					puppetMasterLite.mappingWeight = 1f;
					return false;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (puppetMasterLite.mappingWeight < 1f)
			{
				puppetMasterLite.mappingWeight = Mathf.MoveTowards(puppetMasterLite.mappingWeight, 1f, Time.deltaTime * (1f / puppetMasterLite.blendTime));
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

	[CompilerGenerated]
	private sealed class HINJPJADIDG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuppetMasterLite _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public HINJPJADIDG(int _003C_003E1__state)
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
			PuppetMasterLite puppetMasterLite = _003C_003E4__this;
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
				if (!(puppetMasterLite.blendTime > 0f))
				{
					goto IL_0079;
				}
			}
			if (puppetMasterLite.mappingWeight > 0f)
			{
				puppetMasterLite.mappingWeight = Mathf.MoveTowards(puppetMasterLite.mappingWeight, 0f, Time.deltaTime * (1f / puppetMasterLite.blendTime));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0079;
			IL_0079:
			if (puppetMasterLite.HPGOALLAJCC)
			{
				puppetMasterLite.DPKKOIOBJKH.enabled = true;
			}
			puppetMasterLite.HPGOALLAJCC = false;
			puppetMasterLite.gameObject.SetActive(value: false);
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

	public Transform targetRoot;

	public bool fixTargetTransforms = true;

	public float blendTime = 0.1f;

	[Range(0f, 1f)]
	public float mappingWeight = 1f;

	[Range(0f, 1f)]
	public float pinWeight = 1f;

	[Range(0f, 1f)]
	public float muscleWeight = 1f;

	public float muscleSpring = 1000f;

	public float muscleDamper = 100f;

	public bool updateJointAnchors = true;

	public bool angularPinning;

	[PCJDMNDKGFL("Individual Muscle Settings")]
	public MuscleLite[] muscles = new MuscleLite[0];

	public KAHLBPNLJCC OnRead;

	public KAHLBPNLJCC OnWrite;

	private Animator DPKKOIOBJKH;

	private bool HPGOALLAJCC;

	private bool NGKOODNEALI;

	private IOLNAIIFNID FLOCOKDOILD;

	private void LateUpdate()
	{
		if (HPGOALLAJCC)
		{
			DPKKOIOBJKH.enabled = true;
		}
		HPGOALLAJCC = false;
		IOLNAIIFNID fLOCOKDOILD = FLOCOKDOILD;
		if (fLOCOKDOILD == IOLNAIIFNID.Fixed)
		{
			if (NGKOODNEALI)
			{
				KKOFLOEDLCF();
			}
		}
		else
		{
			DIIELFEDCEA();
			KKOFLOEDLCF();
		}
		NGKOODNEALI = false;
	}

	private void Update()
	{
		FLOCOKDOILD = ((!(DPKKOIOBJKH == null) && DPKKOIOBJKH.updateMode == AnimatorUpdateMode.AnimatePhysics) ? IOLNAIIFNID.Fixed : IOLNAIIFNID.Normal);
		if (FLOCOKDOILD != IOLNAIIFNID.Fixed)
		{
			FEJDMCIHAPA();
		}
	}

	private void DIIELFEDCEA()
	{
		if (OnRead != null)
		{
			OnRead();
		}
		MuscleLite[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIIELFEDCEA();
		}
		if (updateJointAnchors)
		{
			array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].PGOHLNEPLMB(HFGEJJHGNJN: true);
			}
		}
	}

	[IteratorStateMachine(typeof(HINJPJADIDG))]
	private IEnumerator GHJAPCFJLHF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HINJPJADIDG(0)
		{
			_003C_003E4__this = this
		};
	}

	private void DIJEBFFMCGA()
	{
		if (targetRoot.gameObject.layer == gameObject.layer)
		{
			UnityEngine.Debug.LogError("Target Root is on the same layer as PuppetMasterLite! Please use different layers and make sure collisions between those layers are disabled in the Layer Collision Matrix.", transform);
		}
		DPKKOIOBJKH = targetRoot.GetComponentInChildren<Animator>();
		if (DPKKOIOBJKH != null && DPKKOIOBJKH.updateMode == AnimatorUpdateMode.AnimatePhysics)
		{
			FLOCOKDOILD = IOLNAIIFNID.Fixed;
		}
		MuscleLite[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIJEBFFMCGA(muscles);
		}
	}

	private void Start()
	{
		DIJEBFFMCGA();
	}

	public void ABJMOLEAPHG()
	{
		if (gameObject.activeInHierarchy)
		{
			StopAllCoroutines();
			StartCoroutine(GHJAPCFJLHF());
		}
	}

	[IteratorStateMachine(typeof(DMKHLCPACOL))]
	private IEnumerator MMPOODBFDHA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DMKHLCPACOL(0)
		{
			_003C_003E4__this = this
		};
	}

	private void KKOFLOEDLCF()
	{
		MuscleLite[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].FFAHJOPCPBL(mappingWeight);
		}
		if (OnWrite != null)
		{
			OnWrite();
		}
	}

	private void FEJDMCIHAPA()
	{
		if (fixTargetTransforms)
		{
			MuscleLite[] array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FEJDMCIHAPA();
			}
		}
	}

	private void FixedUpdate()
	{
		NGKOODNEALI = true;
		if (FLOCOKDOILD == IOLNAIIFNID.Fixed)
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
			DIIELFEDCEA();
		}
		MuscleLite[] array = muscles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Update(pinWeight, muscleWeight, muscleSpring, muscleDamper, angularPinning);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			for (int i = 0; i < muscles.Length; i++)
			{
				muscles[i].name = i + ": " + ((muscles[i].joint != null) ? muscles[i].joint.name : "Missing Joint reference!");
			}
		}
	}

	public void GPIJEPMACPH()
	{
		if (!gameObject.activeInHierarchy)
		{
			mappingWeight = 0f;
			MuscleLite[] array = muscles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GGMBBFPLMHH();
			}
			gameObject.SetActive(value: true);
			array = muscles;
			foreach (MuscleLite obj in array)
			{
				obj.rigidbody.WakeUp();
				obj.MIJIAMFGIAD();
				obj.PAGKNMNPGJP();
			}
			DIIELFEDCEA();
			StopAllCoroutines();
			StartCoroutine(MMPOODBFDHA());
		}
	}
}
