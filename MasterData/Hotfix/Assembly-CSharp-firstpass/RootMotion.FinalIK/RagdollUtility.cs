using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public class RagdollUtility : MonoBehaviour
{
	public class EHAKLPADNAC
	{
		public Rigidbody JEOBKKJDPFE;

		public Transform GIANBBJADPH;

		public Collider KILFPECINGN;

		public Joint KKACALCKBHA;

		public Rigidbody EPCMFJADIGC;

		public bool CCOEIPIGOGI;

		public Vector3 APFNHKFLFMG;

		public Quaternion KNAPLIAGEJJ;

		public float PHLIBECGKMO;

		public Vector3 HOIOOMJHBJL;

		public Quaternion FIJGKDJFAMF;

		public void BFOEKDJABKH()
		{
			APFNHKFLFMG = GIANBBJADPH.position - HOIOOMJHBJL;
			HOIOOMJHBJL = GIANBBJADPH.position;
			KNAPLIAGEJJ = KHMMPHLJJLJ.BOBLJGPKCMG(FIJGKDJFAMF, GIANBBJADPH.rotation);
			FIJGKDJFAMF = GIANBBJADPH.rotation;
			PHLIBECGKMO = Time.deltaTime;
		}

		public EHAKLPADNAC(Rigidbody JEOBKKJDPFE)
		{
			this.JEOBKKJDPFE = JEOBKKJDPFE;
			GIANBBJADPH = JEOBKKJDPFE.transform;
			KKACALCKBHA = GIANBBJADPH.GetComponent<Joint>();
			KILFPECINGN = GIANBBJADPH.GetComponent<Collider>();
			if (KKACALCKBHA != null)
			{
				EPCMFJADIGC = KKACALCKBHA.connectedBody;
				CCOEIPIGOGI = EPCMFJADIGC != null;
			}
			HOIOOMJHBJL = GIANBBJADPH.position;
			FIJGKDJFAMF = GIANBBJADPH.rotation;
		}

		public void LPOCJENGHDH(float GOCKKKKODFL, float HEBOLAJLFHP)
		{
			if (CCOEIPIGOGI)
			{
				KKACALCKBHA.connectedAnchor = GIANBBJADPH.InverseTransformPoint(EPCMFJADIGC.position);
			}
			JEOBKKJDPFE.isKinematic = false;
			if (GOCKKKKODFL != 0f)
			{
				JEOBKKJDPFE.velocity = APFNHKFLFMG / PHLIBECGKMO * GOCKKKKODFL;
			}
			if (HEBOLAJLFHP != 0f)
			{
				float angle = 0f;
				Vector3 axis = Vector3.zero;
				KNAPLIAGEJJ.ToAngleAxis(out angle, out axis);
				angle *= (float)Math.PI / 180f;
				angle /= PHLIBECGKMO;
				axis *= angle * HEBOLAJLFHP;
				JEOBKKJDPFE.angularVelocity = Vector3.ClampMagnitude(axis, JEOBKKJDPFE.maxAngularVelocity);
			}
			JEOBKKJDPFE.WakeUp();
		}
	}

	public class LEDLALLLDDA
	{
		public Transform GIANBBJADPH;

		public Vector3 ANDDEMIPBPJ;

		public Quaternion GOKLEPHMCJB;

		public LEDLALLLDDA(Transform PPJGFEAOAKE)
		{
			GIANBBJADPH = PPJGFEAOAKE;
			ANDDEMIPBPJ = GIANBBJADPH.localPosition;
			GOKLEPHMCJB = GIANBBJADPH.localRotation;
		}

		public void KCBOLLNCLLC()
		{
			ANDDEMIPBPJ = GIANBBJADPH.localPosition;
			GOKLEPHMCJB = GIANBBJADPH.localRotation;
		}

		public void KLCJMLOLBAG(float HKBKMKOIBMD)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				if (HKBKMKOIBMD >= 1f)
				{
					GIANBBJADPH.localPosition = ANDDEMIPBPJ;
					GIANBBJADPH.localRotation = GOKLEPHMCJB;
				}
				else
				{
					GIANBBJADPH.localPosition = Vector3.Lerp(GIANBBJADPH.localPosition, ANDDEMIPBPJ, HKBKMKOIBMD);
					GIANBBJADPH.localRotation = Quaternion.Lerp(GIANBBJADPH.localRotation, GOKLEPHMCJB, HKBKMKOIBMD);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class BLILAEJPKJF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RagdollUtility _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC8*/;
			}
		}

		[DebuggerHidden]
		public BLILAEJPKJF(int _003C_003E1__state)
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
			RagdollUtility ragdollUtility = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				for (int i = 0; i < ragdollUtility.NHLECHMPDPO.Length; i++)
				{
					ragdollUtility.NHLECHMPDPO[i].JEOBKKJDPFE.isKinematic = true;
				}
				for (int j = 0; j < ragdollUtility.ECLJAFEPEPO.Length; j++)
				{
					ragdollUtility.ECLJAFEPEPO[j].fixTransforms = ragdollUtility.HIDKPCFLLKI[j];
					if (ragdollUtility.HPNPGOHFFMO[j])
					{
						ragdollUtility.ECLJAFEPEPO[j].enabled = true;
					}
				}
				ragdollUtility.JODIKCJCEIP.updateMode = ragdollUtility.AKLCOHCGKOG;
				ragdollUtility.JODIKCJCEIP.enabled = true;
				goto IL_00ff;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00ff;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00ff:
				if (ragdollUtility.ILKKEIDAAJA > 0f)
				{
					ragdollUtility.ILKKEIDAAJA = Mathf.SmoothDamp(ragdollUtility.ILKKEIDAAJA, 0f, ref ragdollUtility.HBOGBFILGOM, ragdollUtility.ragdollToAnimationTime);
					if (ragdollUtility.ILKKEIDAAJA < 0.001f)
					{
						ragdollUtility.ILKKEIDAAJA = 0f;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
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

	[Tooltip("If you have multiple IK components, then this should be the one that solves last each frame.")]
	public IK ik;

	[Tooltip("How long does it take to blend from ragdoll to animation?")]
	public float ragdollToAnimationTime = 0.2f;

	[Tooltip("If true, IK can be used on top of physical ragdoll simulation.")]
	public bool applyIkOnRagdoll;

	[Tooltip("How much velocity transfer from animation to ragdoll?")]
	public float applyVelocity = 1f;

	[Tooltip("How much angular velocity to transfer from animation to ragdoll?")]
	public float applyAngularVelocity = 1f;

	private Animator JODIKCJCEIP;

	private EHAKLPADNAC[] NHLECHMPDPO = new EHAKLPADNAC[0];

	private LEDLALLLDDA[] CAAMAFJCLDL = new LEDLALLLDDA[0];

	private bool PJDLMFDHJNO;

	private AnimatorUpdateMode AKLCOHCGKOG;

	private IK[] ECLJAFEPEPO = new IK[0];

	private bool[] HIDKPCFLLKI = new bool[0];

	private float ILKKEIDAAJA;

	private float HBOGBFILGOM;

	private bool NGKOODNEALI;

	private bool[] HPNPGOHFFMO = new bool[0];

	private bool BGKPMPALNML
	{
		get
		{
			if (!NHLECHMPDPO[0].JEOBKKJDPFE.isKinematic)
			{
				return !JODIKCJCEIP.enabled;
			}
			return false;
		}
	}

	private bool BMMGPLFKNDE
	{
		get
		{
			if (ik == null)
			{
				return false;
			}
			if (ik.enabled && ik.DHGJKKAFHDN().IKPositionWeight > 0f)
			{
				return true;
			}
			IK[] eCLJAFEPEPO = ECLJAFEPEPO;
			foreach (IK iK in eCLJAFEPEPO)
			{
				if (iK.enabled && iK.DHGJKKAFHDN().IKPositionWeight > 0f)
				{
					return true;
				}
			}
			return false;
		}
	}

	private void OnDestroy()
	{
		if (ik != null)
		{
			IKSolver iKSolver = ik.DHGJKKAFHDN();
			iKSolver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(iKSolver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(KCDHMNKEODI));
		}
	}

	private void Update()
	{
		if (!BGKPMPALNML)
		{
			return;
		}
		if (!applyIkOnRagdoll)
		{
			bool flag = false;
			for (int i = 0; i < ECLJAFEPEPO.Length; i++)
			{
				if (ECLJAFEPEPO[i].enabled)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				for (int j = 0; j < ECLJAFEPEPO.Length; j++)
				{
					HPNPGOHFFMO[j] = false;
				}
			}
			for (int k = 0; k < ECLJAFEPEPO.Length; k++)
			{
				if (ECLJAFEPEPO[k].enabled)
				{
					ECLJAFEPEPO[k].enabled = false;
					HPNPGOHFFMO[k] = true;
				}
			}
			return;
		}
		bool flag2 = false;
		for (int l = 0; l < ECLJAFEPEPO.Length; l++)
		{
			if (HPNPGOHFFMO[l])
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			return;
		}
		for (int m = 0; m < ECLJAFEPEPO.Length; m++)
		{
			if (HPNPGOHFFMO[m])
			{
				ECLJAFEPEPO[m].enabled = true;
			}
		}
		for (int n = 0; n < ECLJAFEPEPO.Length; n++)
		{
			HPNPGOHFFMO[n] = false;
		}
	}

	private void KCDHMNKEODI()
	{
		if (BMMGPLFKNDE)
		{
			FLBFMPJLCHC();
		}
	}

	private void JNFBAFEGMMK()
	{
		EHAKLPADNAC[] nHLECHMPDPO = NHLECHMPDPO;
		for (int i = 0; i < nHLECHMPDPO.Length; i++)
		{
			nHLECHMPDPO[i].BFOEKDJABKH();
		}
	}

	[IteratorStateMachine(typeof(BLILAEJPKJF))]
	private IEnumerator FHCPNJEBBIH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BLILAEJPKJF(0)
		{
			_003C_003E4__this = this
		};
	}

	private void NGCGHLBJAOP()
	{
		if (BGKPMPALNML)
		{
			KCBOLLNCLLC();
		}
		else
		{
			KGADBPEOJDC(ILKKEIDAAJA);
		}
	}

	private void KCBOLLNCLLC()
	{
		LEDLALLLDDA[] cAAMAFJCLDL = CAAMAFJCLDL;
		for (int i = 0; i < cAAMAFJCLDL.Length; i++)
		{
			cAAMAFJCLDL[i].KCBOLLNCLLC();
		}
	}

	private void LateUpdate()
	{
		if (JODIKCJCEIP.updateMode != AnimatorUpdateMode.AnimatePhysics || (JODIKCJCEIP.updateMode == AnimatorUpdateMode.AnimatePhysics && NGKOODNEALI))
		{
			NGCGHLBJAOP();
		}
		NGKOODNEALI = false;
		if (!BMMGPLFKNDE)
		{
			FLBFMPJLCHC();
		}
	}

	public void JFKMMAPBIKK()
	{
		if (BGKPMPALNML)
		{
			KCBOLLNCLLC();
			StopAllCoroutines();
			StartCoroutine(FHCPNJEBBIH());
		}
	}

	public void BNKCFMIGGLI()
	{
		if (!BGKPMPALNML)
		{
			StopAllCoroutines();
			PJDLMFDHJNO = true;
		}
	}

	private void KGADBPEOJDC(float HKBKMKOIBMD)
	{
		LEDLALLLDDA[] cAAMAFJCLDL = CAAMAFJCLDL;
		for (int i = 0; i < cAAMAFJCLDL.Length; i++)
		{
			cAAMAFJCLDL[i].KLCJMLOLBAG(HKBKMKOIBMD);
		}
	}

	private void JOCGHNBNGLN()
	{
		KCBOLLNCLLC();
		for (int i = 0; i < ECLJAFEPEPO.Length; i++)
		{
			HPNPGOHFFMO[i] = false;
		}
		if (!applyIkOnRagdoll)
		{
			for (int j = 0; j < ECLJAFEPEPO.Length; j++)
			{
				if (ECLJAFEPEPO[j].enabled)
				{
					ECLJAFEPEPO[j].enabled = false;
					HPNPGOHFFMO[j] = true;
				}
			}
		}
		AKLCOHCGKOG = JODIKCJCEIP.updateMode;
		JODIKCJCEIP.updateMode = AnimatorUpdateMode.AnimatePhysics;
		JODIKCJCEIP.enabled = false;
		for (int k = 0; k < NHLECHMPDPO.Length; k++)
		{
			NHLECHMPDPO[k].LPOCJENGHDH(applyVelocity, applyAngularVelocity);
		}
		for (int l = 0; l < HIDKPCFLLKI.Length; l++)
		{
			HIDKPCFLLKI[l] = ECLJAFEPEPO[l].fixTransforms;
			ECLJAFEPEPO[l].fixTransforms = false;
		}
		ILKKEIDAAJA = 1f;
		HBOGBFILGOM = 0f;
		PJDLMFDHJNO = false;
	}

	public void Start()
	{
		JODIKCJCEIP = GetComponent<Animator>();
		ECLJAFEPEPO = GetComponentsInChildren<IK>();
		HPNPGOHFFMO = new bool[ECLJAFEPEPO.Length];
		HIDKPCFLLKI = new bool[ECLJAFEPEPO.Length];
		if (ik != null)
		{
			IKSolver iKSolver = ik.DHGJKKAFHDN();
			iKSolver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(KCDHMNKEODI));
		}
		Rigidbody[] componentsInChildren = GetComponentsInChildren<Rigidbody>();
		int num = ((componentsInChildren[0].gameObject == gameObject) ? 1 : 0);
		NHLECHMPDPO = new EHAKLPADNAC[(num == 0) ? componentsInChildren.Length : (componentsInChildren.Length - 1)];
		for (int i = 0; i < NHLECHMPDPO.Length; i++)
		{
			NHLECHMPDPO[i] = new EHAKLPADNAC(componentsInChildren[i + num]);
		}
		Transform[] componentsInChildren2 = GetComponentsInChildren<Transform>();
		CAAMAFJCLDL = new LEDLALLLDDA[componentsInChildren2.Length - 1];
		for (int j = 0; j < CAAMAFJCLDL.Length; j++)
		{
			CAAMAFJCLDL[j] = new LEDLALLLDDA(componentsInChildren2[j + 1]);
		}
	}

	private void FixedUpdate()
	{
		if (BGKPMPALNML && applyIkOnRagdoll)
		{
			KGADBPEOJDC(1f);
		}
		NGKOODNEALI = true;
	}

	private void FLBFMPJLCHC()
	{
		if (!BGKPMPALNML)
		{
			JNFBAFEGMMK();
		}
		if (PJDLMFDHJNO)
		{
			JOCGHNBNGLN();
		}
	}
}
