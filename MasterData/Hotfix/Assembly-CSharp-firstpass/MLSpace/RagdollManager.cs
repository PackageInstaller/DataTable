using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Animancer;
using UnityEngine;

namespace MLSpace;

public abstract class RagdollManager : MonoBehaviour
{
	public enum IBBEAELBGDP
	{
		Ragdoll,
		Blend,
		GettingUpAnim,
		Animated
	}

	public class OIHCHGAKNOG
	{
		public int JFDBEBMJNEE = -1;

		public Transform PPJGFEAOAKE;

		public Transform BFJKMKFBOPO;

		public Collider[] HCPEGCJLEOB;

		public Rigidbody HCMFBIAELAO;

		public Vector3 IAGNDIADCOM = Vector3.zero;

		public Quaternion PDIIFCPGHAG = Quaternion.identity;

		public ConfigurableJoint ICKDBIADJMJ;

		public Vector3 AAPMPABDPBF = Vector3.zero;
	}

	public class EECCHKNFHEC
	{
		public int JFDBEBMJNEE = -1;

		public Transform PPJGFEAOAKE;

		public Rigidbody HCMFBIAELAO;

		public Collider[] HCPEGCJLEOB;
	}

	[CompilerGenerated]
	private sealed class ENBPBCHDAND : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RagdollManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > (int)/*Error near IL_0003: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > (int)/*Error near IL_0003: Stack underflow*/)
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
		public ENBPBCHDAND(int _003C_003E1__state)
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
			RagdollManager ragdollManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				ragdollManager.ELPMCABNGHD[0].PPJGFEAOAKE.gameObject.SetActive(value: false);
				ragdollManager.ELPMCABNGHD[0].PPJGFEAOAKE.gameObject.SetActive(value: true);
				return false;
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

	[CompilerGenerated]
	private sealed class GICAJJCOHPB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RagdollManager _003C_003E4__this;

		private Vector3[] _003ClastPosition_003E5__2;

		private float _003CinitTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ > (double)/*Error near IL_0003: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ > (double)/*Error near IL_0003: Stack underflow*/)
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
		public GICAJJCOHPB(int _003C_003E1__state)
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
			RagdollManager ragdollManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003ClastPosition_003E5__2 = new Vector3[ragdollManager.weaponPartCount];
				_003CinitTime_003E5__3 = Time.time;
				for (int j = 0; j < ragdollManager.weaponPartCount; j++)
				{
					_003ClastPosition_003E5__2[j] = ragdollManager.m_WeaponParts[j].PPJGFEAOAKE.position;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
			{
				_003C_003E1__state = -1;
				for (int i = 0; i < ragdollManager.weaponPartCount; i++)
				{
					ragdollManager.m_WeaponParts[i].HCMFBIAELAO.useGravity = true;
					ragdollManager.m_WeaponParts[i].HCMFBIAELAO.isKinematic = false;
					Vector3 lhs = (ragdollManager.WeaponBones[i].transform.position - _003ClastPosition_003E5__2[i]) / (Time.time - _003CinitTime_003E5__3);
					float num2 = Vector3.Dot(lhs, ragdollManager.CLOPIMFMBDH);
					if (num2 < 0f)
					{
						lhs -= 2f * (num2 / ragdollManager.CLOPIMFMBDH.magnitude) * ragdollManager.CLOPIMFMBDH.normalized;
					}
					Vector3 velocity = Vector3.Normalize(lhs.normalized + ragdollManager.CLOPIMFMBDH.normalized) * Mathf.Min(lhs.magnitude, ragdollManager.CLOPIMFMBDH.magnitude * 0.5f);
					ragdollManager.m_WeaponParts[i].HCMFBIAELAO.velocity = velocity;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
			case 3:
				_003C_003E1__state = -1;
				return false;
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

	public Transform[] RagdollBones;

	public Transform[] WeaponBones;

	public string activeColLayerName = "Hit";

	public string inactiveColLayerName = "Ragdoll";

	public float blendTime = 0.4f;

	public float hitTimeInterval = 0.25f;

	public float hitReactionTimeModifier = 120f;

	[Tooltip("受击力度低于此阈值时忽略（原值1.0过高，小力度全被拦截）")]
	public float hitReactionForceThreshold = 1f;

	protected float GKFGMFIKDKF = 6f;

	protected float DJPOIFBKNGN;

	protected float LNCIHOPGJIP;

	protected OIHCHGAKNOG[] ELPMCABNGHD;

	protected int KJCGMDMHJFE;

	[HideInInspector]
	public EECCHKNFHEC[] m_WeaponParts;

	[HideInInspector]
	public int weaponPartCount;

	protected Animator OKFLJFIDGIM;

	protected AnimancerComponent FKLPPHNNLBD;

	protected bool BFLJFICABMI = true;

	protected AnimatorUpdateMode IAOFOGONCKK;

	protected bool ONNCKKCCMMG;

	protected bool ONCCKLOGHFD;

	protected Vector3? PMHLAFIENLN;

	protected bool JGOBKOKGLHG;

	protected bool LKEKBOHBHGD;

	protected bool CGFLBOPOMHI;

	protected float FGOBOEGBBBB;

	protected IBBEAELBGDP GHOLFLPHOCB = IBBEAELBGDP.Animated;

	protected bool HLICBFKMHPF;

	protected int NDOEIOAHDBO;

	protected int BNAGJMKMEJD;

	protected Transform NPJKLBCCGFL;

	protected Vector3 ELJIHCIEGNA = Vector3.zero;

	protected Quaternion[] MJIFPGLFEJN;

	protected Vector3[] MFLBMFFJKDC;

	protected float MLFADEJDKJA;

	protected float BKAMCJAHPHL;

	protected bool NJPGMFDMIPO;

	protected bool GJLNOBLGNII = true;

	protected bool LDALIPDOIHJ;

	protected int[] MHADFOPBLAB;

	public HFDNOOBDJMH InternalOnHit;

	public HFDNOOBDJMH OnTimeEnd;

	private Vector3 CLOPIMFMBDH;

	public IBBEAELBGDP LNIBOOHEIAD => GHOLFLPHOCB;

	public float GBHGFLMFCNK
	{
		get
		{
			return GKFGMFIKDKF;
		}
		set
		{
			GKFGMFIKDKF = value;
		}
	}

	public virtual void PHPGGFCBMDD()
	{
		try
		{
			int num = LayerMask.NameToLayer(activeColLayerName);
			int num2 = LayerMask.NameToLayer(inactiveColLayerName);
			string text = "[" + gameObject.name + "]: ";
			if (num == -1)
			{
				throw new Exception(text + "Cannot find " + activeColLayerName + " layer. Does it exist.");
			}
			if (num2 == -1)
			{
				throw new Exception(text + "Cannot find " + inactiveColLayerName + " layer. Does it exist.");
			}
			NDOEIOAHDBO = num;
			BNAGJMKMEJD = num2;
			OKFLJFIDGIM = GetComponent<Animator>();
			FKLPPHNNLBD = GetComponent<AnimancerComponent>();
			if (RagdollBones == null || RagdollBones.Length == 0)
			{
				return;
			}
			ELPMCABNGHD = new OIHCHGAKNOG[RagdollBones.Length];
			MJIFPGLFEJN = new Quaternion[RagdollBones.Length];
			MFLBMFFJKDC = new Vector3[RagdollBones.Length];
			KJCGMDMHJFE = ELPMCABNGHD.Length;
			for (int i = 0; i < ELPMCABNGHD.Length; i++)
			{
				Rigidbody component = RagdollBones[i].GetComponent<Rigidbody>();
				Collider[] components = RagdollBones[i].GetComponents<Collider>();
				BodyColliderScript component2 = RagdollBones[i].GetComponent<BodyColliderScript>();
				if (component == null || components == null)
				{
					throw new Exception(text + "Rigidbody or collider is missing on " + RagdollBones[i].name);
				}
				ELPMCABNGHD[i] = new OIHCHGAKNOG();
				ELPMCABNGHD[i].PPJGFEAOAKE = RagdollBones[i];
				ELPMCABNGHD[i].HCMFBIAELAO = component;
				ELPMCABNGHD[i].HCPEGCJLEOB = components;
				ELPMCABNGHD[i].JFDBEBMJNEE = component2.index;
				ELPMCABNGHD[i].BFJKMKFBOPO = RagdollBones[i].parent;
			}
			m_WeaponParts = new EECCHKNFHEC[WeaponBones.Length];
			weaponPartCount = m_WeaponParts.Length;
			for (int j = 0; j < weaponPartCount; j++)
			{
				Rigidbody component3 = WeaponBones[j].GetComponent<Rigidbody>();
				component3.isKinematic = true;
				Collider[] components2 = WeaponBones[j].GetComponents<Collider>();
				if (component3 == null || components2 == null)
				{
					throw new Exception(text + "Rigidbody or collider is missing on " + RagdollBones[j].name);
				}
				m_WeaponParts[j] = new EECCHKNFHEC();
				m_WeaponParts[j].PPJGFEAOAKE = WeaponBones[j];
				m_WeaponParts[j].JFDBEBMJNEE = j;
				m_WeaponParts[j].HCMFBIAELAO = component3;
				m_WeaponParts[j].HCPEGCJLEOB = components2;
			}
			for (int k = 0; k < ELPMCABNGHD.Length; k++)
			{
				MFLBMFFJKDC[k] = ELPMCABNGHD[k].PPJGFEAOAKE.localPosition;
			}
			if (OKFLJFIDGIM != null)
			{
				IAOFOGONCKK = OKFLJFIDGIM.updateMode;
				ONNCKKCCMMG = OKFLJFIDGIM.applyRootMotion;
			}
			NPJKLBCCGFL = ELPMCABNGHD[0].PPJGFEAOAKE;
			DJPOIFBKNGN = hitTimeInterval;
			StartCoroutine(GGFCOBFAJJK());
			HJGBJDPNJFM(CLGKHNLMNDH: false);
			HLICBFKMHPF = true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
			HLICBFKMHPF = false;
		}
	}

	private void Update()
	{
		if (GHOLFLPHOCB == IBBEAELBGDP.Blend)
		{
			ELPMCABNGHD[0].PPJGFEAOAKE.localPosition = new Vector3(0f, 0f, 0f);
		}
	}

	protected virtual void HJGBJDPNJFM(bool CLGKHNLMNDH = true)
	{
		if (!BFLJFICABMI)
		{
			return;
		}
		for (int i = 0; i < ELPMCABNGHD.Length; i++)
		{
			if (ELPMCABNGHD[i] == null)
			{
				continue;
			}
			if (CLGKHNLMNDH && (ELPMCABNGHD[i].HCPEGCJLEOB != null || ELPMCABNGHD[i].HCPEGCJLEOB.Length != 0))
			{
				for (int j = 0; j < ELPMCABNGHD[i].HCPEGCJLEOB.Length; j++)
				{
					ELPMCABNGHD[i].HCPEGCJLEOB[j].isTrigger = true;
				}
			}
			if ((bool)ELPMCABNGHD[i].HCMFBIAELAO)
			{
				ELPMCABNGHD[i].HCMFBIAELAO.useGravity = false;
				ELPMCABNGHD[i].HCMFBIAELAO.isKinematic = true;
			}
			ELPMCABNGHD[i].PPJGFEAOAKE.gameObject.layer = BNAGJMKMEJD;
		}
		BFLJFICABMI = false;
	}

	protected void PIOLIDKIHPH()
	{
		if (FKLPPHNNLBD != null && FKLPPHNNLBD.IsPlayableInitialized)
		{
			FKLPPHNNLBD.Playable.UnpauseGraph();
		}
		else if (OKFLJFIDGIM != null)
		{
			OKFLJFIDGIM.enabled = true;
			OKFLJFIDGIM.updateMode = AnimatorUpdateMode.Normal;
			OKFLJFIDGIM.applyRootMotion = true;
		}
	}

	[CompilerGenerated]
	private void OPNFFALKNGF()
	{
		JGOBKOKGLHG = true;
		InternalOnHit = null;
	}

	[IteratorStateMachine(typeof(GICAJJCOHPB))]
	private IEnumerator LMKCMJFOOJD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GICAJJCOHPB(0)
		{
			_003C_003E4__this = this
		};
	}

	protected void EKHBOCKPACE()
	{
		if (NJPGMFDMIPO)
		{
			MLFADEJDKJA += Time.deltaTime;
			if (MLFADEJDKJA >= BKAMCJAHPHL)
			{
				NJPGMFDMIPO = false;
				if (InternalOnHit != null)
				{
					InternalOnHit();
				}
			}
		}
		else
		{
			FGOBOEGBBBB += Time.deltaTime;
			_ = FGOBOEGBBBB;
			_ = GKFGMFIKDKF;
		}
	}

	protected virtual void FDLOGBOJGND(bool GKLIAEHJENM = true)
	{
		if (BFLJFICABMI)
		{
			return;
		}
		for (int i = 0; i < ELPMCABNGHD.Length; i++)
		{
			if (ELPMCABNGHD[i] == null)
			{
				continue;
			}
			if (ELPMCABNGHD[i].HCPEGCJLEOB != null || ELPMCABNGHD[i].HCPEGCJLEOB.Length != 0)
			{
				for (int j = 0; j < ELPMCABNGHD[i].HCPEGCJLEOB.Length; j++)
				{
					ELPMCABNGHD[i].HCPEGCJLEOB[j].isTrigger = false;
				}
			}
			if ((bool)ELPMCABNGHD[i].HCMFBIAELAO)
			{
				ELPMCABNGHD[i].HCMFBIAELAO.useGravity = GKLIAEHJENM;
				ELPMCABNGHD[i].HCMFBIAELAO.isKinematic = false;
			}
			ELPMCABNGHD[i].PPJGFEAOAKE.gameObject.layer = NDOEIOAHDBO;
		}
		LNCIHOPGJIP = 0f;
		BFLJFICABMI = true;
	}

	public void FAOPDMGEFMB(int[] OOPOJIGOBDJ = null, Vector3? LJHLBMEAABP = null, bool NNDILBNDIKK = false)
	{
		FGOBOEGBBBB = 0f;
		MHADFOPBLAB = OOPOJIGOBDJ;
		PMHLAFIENLN = LJHLBMEAABP;
		LDALIPDOIHJ = NNDILBNDIKK;
		LKEKBOHBHGD = true;
		for (int i = 0; i < weaponPartCount; i++)
		{
			m_WeaponParts[i].HCMFBIAELAO.isKinematic = false;
			m_WeaponParts[i].PPJGFEAOAKE.gameObject.layer = NDOEIOAHDBO;
		}
	}

	protected void EGEFIFEEPPE()
	{
		LNCIHOPGJIP += Time.deltaTime;
		float value = LNCIHOPGJIP / blendTime;
		value = Mathf.Clamp01(value);
		ELJIHCIEGNA = ELPMCABNGHD[0].PPJGFEAOAKE.localPosition;
		for (int i = 0; i < MJIFPGLFEJN.Length; i++)
		{
			MJIFPGLFEJN[i] = ELPMCABNGHD[i].PPJGFEAOAKE.rotation;
		}
		OIHCHGAKNOG oIHCHGAKNOG = ELPMCABNGHD[0];
		oIHCHGAKNOG.PPJGFEAOAKE.localPosition = Vector3.Lerp(oIHCHGAKNOG.IAGNDIADCOM, ELJIHCIEGNA, value);
		oIHCHGAKNOG.PPJGFEAOAKE.rotation = Quaternion.Slerp(oIHCHGAKNOG.PDIIFCPGHAG, MJIFPGLFEJN[0], value);
		for (int j = 1; j < ELPMCABNGHD.Length; j++)
		{
			OIHCHGAKNOG oIHCHGAKNOG2 = ELPMCABNGHD[j];
			oIHCHGAKNOG2.PPJGFEAOAKE.localPosition = Vector3.Lerp(oIHCHGAKNOG2.PPJGFEAOAKE.localPosition, MFLBMFFJKDC[j], value);
			oIHCHGAKNOG2.PPJGFEAOAKE.rotation = Quaternion.Slerp(oIHCHGAKNOG2.PDIIFCPGHAG, MJIFPGLFEJN[j], value);
		}
		if (LNCIHOPGJIP >= blendTime)
		{
			NMJKIHLNDFJ();
			GHOLFLPHOCB = IBBEAELBGDP.Animated;
		}
	}

	[IteratorStateMachine(typeof(ENBPBCHDAND))]
	private IEnumerator GGFCOBFAJJK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ENBPBCHDAND(0)
		{
			_003C_003E4__this = this
		};
	}

	protected void GHAAFICIKPI()
	{
		if (FKLPPHNNLBD != null && FKLPPHNNLBD.IsPlayableInitialized)
		{
			FKLPPHNNLBD.Playable.PauseGraph();
		}
		else if (OKFLJFIDGIM != null)
		{
			OKFLJFIDGIM.enabled = false;
		}
	}

	public void GAAKHNOLOFK(int[] OOPOJIGOBDJ = null, Vector3? LJHLBMEAABP = null, bool FDOCFIFMIOE = false)
	{
		MHADFOPBLAB = OOPOJIGOBDJ;
		PMHLAFIENLN = LJHLBMEAABP;
		LDALIPDOIHJ = FDOCFIFMIOE;
		ONCCKLOGHFD = true;
	}

	private void LateUpdate()
	{
		GJLNOBLGNII = true;
		DJPOIFBKNGN += Time.deltaTime;
		if (!LDALIPDOIHJ && DJPOIFBKNGN <= hitTimeInterval)
		{
			ONCCKLOGHFD = false;
		}
		if (ONCCKLOGHFD)
		{
			EGPPLBEIDOD();
			ONCCKLOGHFD = false;
		}
		if (LKEKBOHBHGD)
		{
			KJIBEGGMKML();
			LKEKBOHBHGD = false;
		}
		if (JGOBKOKGLHG)
		{
			FJGLLNJOEKN();
			JGOBKOKGLHG = false;
		}
		switch (GHOLFLPHOCB)
		{
		case IBBEAELBGDP.Ragdoll:
			EKHBOCKPACE();
			break;
		case IBBEAELBGDP.Blend:
			EGEFIFEEPPE();
			break;
		}
	}

	protected virtual void FJGLLNJOEKN()
	{
		if (GHOLFLPHOCB == IBBEAELBGDP.Ragdoll)
		{
			HJGBJDPNJFM(CLGKHNLMNDH: false);
			_ = NPJKLBCCGFL.position;
			OIHCHGAKNOG[] eLPMCABNGHD = ELPMCABNGHD;
			foreach (OIHCHGAKNOG obj in eLPMCABNGHD)
			{
				obj.PDIIFCPGHAG = obj.PPJGFEAOAKE.rotation;
				obj.IAGNDIADCOM = obj.PPJGFEAOAKE.localPosition;
			}
			LNCIHOPGJIP = 0f;
			PIOLIDKIHPH();
			GHOLFLPHOCB = IBBEAELBGDP.Blend;
		}
	}

	protected void EGPPLBEIDOD()
	{
		if (MHADFOPBLAB == null || !GJLNOBLGNII)
		{
			return;
		}
		if (GHOLFLPHOCB == IBBEAELBGDP.Blend)
		{
			EGEFIFEEPPE();
		}
		if (GHOLFLPHOCB == IBBEAELBGDP.Ragdoll)
		{
			if (MHADFOPBLAB != null && PMHLAFIENLN.HasValue)
			{
				for (int i = 0; i < MHADFOPBLAB.Length; i++)
				{
					ELPMCABNGHD[MHADFOPBLAB[i]].HCMFBIAELAO.velocity = PMHLAFIENLN.Value;
				}
			}
			MHADFOPBLAB = null;
			PMHLAFIENLN = null;
			LDALIPDOIHJ = false;
			return;
		}
		Vector3 value = PMHLAFIENLN.Value;
		if (!(value.magnitude < hitReactionForceThreshold))
		{
			CGFLBOPOMHI = false;
			GHAAFICIKPI();
			GHOLFLPHOCB = IBBEAELBGDP.Ragdoll;
			MLFADEJDKJA = 0f;
			DJPOIFBKNGN = 0f;
			float magnitude = value.magnitude;
			BKAMCJAHPHL = magnitude / hitReactionTimeModifier;
			NJPGMFDMIPO = true;
			FDLOGBOJGND();
			InternalOnHit = () =>
			{
				JGOBKOKGLHG = true;
				InternalOnHit = null;
			};
			for (int num = 0; num < MHADFOPBLAB.Length; num++)
			{
				ELPMCABNGHD[MHADFOPBLAB[num]].HCMFBIAELAO.velocity = value;
			}
			LDALIPDOIHJ = false;
			PMHLAFIENLN = null;
			MHADFOPBLAB = null;
		}
	}

	protected void KJIBEGGMKML()
	{
		if (!GJLNOBLGNII)
		{
			return;
		}
		FDLOGBOJGND();
		GHAAFICIKPI();
		GHOLFLPHOCB = IBBEAELBGDP.Ragdoll;
		CGFLBOPOMHI = true;
		DJPOIFBKNGN = 0f;
		JGOBKOKGLHG = false;
		if (NJPGMFDMIPO)
		{
			for (int i = 1; i < KJCGMDMHJFE; i++)
			{
				OIHCHGAKNOG oIHCHGAKNOG = ELPMCABNGHD[i];
				oIHCHGAKNOG.PPJGFEAOAKE.SetParent(oIHCHGAKNOG.BFJKMKFBOPO);
			}
		}
		NJPGMFDMIPO = false;
		if (MHADFOPBLAB != null && PMHLAFIENLN.HasValue)
		{
			for (int j = 0; j < MHADFOPBLAB.Length; j++)
			{
				ELPMCABNGHD[MHADFOPBLAB[j]].HCMFBIAELAO.velocity = PMHLAFIENLN.Value;
			}
		}
		MHADFOPBLAB = null;
		PMHLAFIENLN = null;
		LDALIPDOIHJ = false;
		StopAllCoroutines();
		StartCoroutine(LMKCMJFOOJD());
	}

	protected void NMJKIHLNDFJ()
	{
		if (!(FKLPPHNNLBD != null) && OKFLJFIDGIM != null)
		{
			OKFLJFIDGIM.updateMode = IAOFOGONCKK;
			OKFLJFIDGIM.applyRootMotion = ONNCKKCCMMG;
		}
	}
}
