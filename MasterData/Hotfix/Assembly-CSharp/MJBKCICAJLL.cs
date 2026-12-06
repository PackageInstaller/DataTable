using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Animations;

public abstract class MJBKCICAJLL : global::LKIEDBJHDOG<EJGDHNKAFLA>
{
	protected NMBNGJHBDEM MCOADFPCHJP;

	protected GameObject HPNEGFGKGCA;

	[CompilerGenerated]
	private CinemachineVirtualCamera GNEJPPLFBNJ__BackingField;

	protected global::HNKLHDJFJJL<EJGDHNKAFLA> INEKKKBCCKI;

	public float HIJDLPDOIBN = 200f;

	private float NGICJILIONC;

	public CinemachineVirtualCamera BDBNOABOLEK
	{
		[CompilerGenerated]
		get
		{
			return GNEJPPLFBNJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			GNEJPPLFBNJ__BackingField = value;
		}
	}

	public float PCALPBONCLB => NGICJILIONC;

	protected unsafe PositionConstraint KINLHOPGGPC(Transform NMMILDIJDLE, string LOFOELMBDBM, Transform OFMLLOIPFCD)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and F8
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_006b: Invalid comparison between Unknown and I8
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF0*/;
		}
		if (/*Error near IL_0039: Stack underflow*/ == /*Error near IL_0039: Stack underflow*/)
		{
			if ((double)/*Error near IL_0044: Stack underflow*/ == 1.4755792120706528E-148)
			{
				if (/*Error near IL_0046: Stack underflow*/ != /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0046: Unknown opcode: 0xB1*/;
			}
			if (/*Error near IL_005c: Stack underflow*/ >= /*Error near IL_005c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_005f: Stack underflow*/ <= /*Error near IL_005d: Stack underflow*/% /*Error near IL_005d: Stack underflow*/)
			{
				/*Error near IL_0036: Unknown opcode: 0x24*/;
			}
			if ((int)/*Error near IL_0064: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_006a: Stack underflow*/ >= (int)(*(short*)(nint)/*Error near IL_0065: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_006d: Stack underflow*/ < checked((long)/*Error near IL_006b: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0072: Stack underflow*/ == /*Error near IL_0072: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0074: Stack underflow*/ >= /*Error near IL_0074: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0075: Stack underflow*// /*Error near IL_0075: Stack underflow*/;
			/*Error near IL_0075: Unknown opcode: 0xE6*/;
		}
		if (/*Error near IL_0073: Stack underflow*/ > /*Error near IL_0073: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0078: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0079: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0079: Read out of bounds.*/;
	}

	protected void NIMAJCCANDJ(uint EBIKBKEKOHI, global::MKDDICDOMJM<EJGDHNKAFLA> HDHFMFLADDJ)
	{
		MCOADFPCHJP.NIMAJCCANDJ(EBIKBKEKOHI);
		HGJBCKELKPO((int)EBIKBKEKOHI, HDHFMFLADDJ);
	}

	private void GCCHOKFHAOF()
	{
	}

	protected void POKNMPLHGLK(uint EBIKBKEKOHI, global::MKDDICDOMJM<EJGDHNKAFLA> HDHFMFLADDJ)
	{
		MCOADFPCHJP.POKNMPLHGLK(EBIKBKEKOHI);
		base.POKNMPLHGLK((int)EBIKBKEKOHI, HDHFMFLADDJ);
	}

	public override void OONPKLNIDAK(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		if (HPNEGFGKGCA != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HPNEGFGKGCA);
			HPNEGFGKGCA = null;
		}
	}

	protected void CFKGNJFCCFB(GameObject BJNGHCLFJAL)
	{
		HPNEGFGKGCA = BJNGHCLFJAL;
		BDBNOABOLEK = HPNEGFGKGCA.GetComponentInChildren<CinemachineVirtualCamera>();
		HPNEGFGKGCA.SetActive(value: true);
	}

	protected void GEMNPCKGAIA(string GILEJMNNJDD, string AIAFJJENNMK, int CCFNJIAIHMB)
	{
		MCOADFPCHJP.DHPDMKAFCOD.GEMNPCKGAIA(GILEJMNNJDD, AIAFJJENNMK, CCFNJIAIHMB);
	}

	protected new void POKNMPLHGLK<E>(E FJLCJIEGCKC, global::MKDDICDOMJM<EJGDHNKAFLA> HDHFMFLADDJ) where E : Enum
	{
		int hashCode = FJLCJIEGCKC.GetHashCode();
		MCOADFPCHJP.POKNMPLHGLK((uint)hashCode);
		base.POKNMPLHGLK(hashCode, HDHFMFLADDJ);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP)
	{
		INEKKKBCCKI = FFFGAJGEOLP;
		MCOADFPCHJP = FFFGAJGEOLP.GIHKAGKCKEL.PFPOILLOMNO;
		base.FAGHHFMMNLH(FFFGAJGEOLP);
	}

	protected void OBOONDNMPED<TState>(object LCHDHKPOFMB = null) where TState : global::LKIEDBJHDOG<EJGDHNKAFLA>
	{
		TState val = INEKKKBCCKI.OBOONDNMPED<TState>(LCHDHKPOFMB);
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog);
		MPMHOBJJMGN(val as MJBKCICAJLL);
	}

	protected virtual void MPMHOBJJMGN(MJBKCICAJLL PPDCFMMNJGJ)
	{
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, global::LKIEDBJHDOG<EJGDHNKAFLA> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (PPDCFMMNJGJ != null)
		{
			if (BDBNOABOLEK != null)
			{
				FFFGAJGEOLP.PKBKGFGNFBL("LastCameraPosition", BDBNOABOLEK.transform.position);
				FFFGAJGEOLP.PKBKGFGNFBL("FocusCameraTarget", BDBNOABOLEK.Follow);
				_ = BDBNOABOLEK.GetCinemachineComponent<CinemachineFramingTransposer>() != null;
			}
			if (HPNEGFGKGCA != null)
			{
				MKPIHHGMKLH(HPNEGFGKGCA);
				HPNEGFGKGCA = null;
			}
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		NGICJILIONC = 0f;
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		GCCHOKFHAOF();
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		NGICJILIONC += LPEDLCHNPJK;
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
	}

	protected GameObject MKJAGHBNNEC(string GILEJMNNJDD, string AIAFJJENNMK, int KLJHBFBJJOE)
	{
		GameObject gameObject = MCOADFPCHJP.DHPDMKAFCOD.MKJAGHBNNEC(GILEJMNNJDD, AIAFJJENNMK, KLJHBFBJJOE);
		gameObject.GetComponentInChildren<CinemachineVirtualCamera>().m_Lens.FarClipPlane = HIJDLPDOIBN;
		return gameObject;
	}

	protected void MKPIHHGMKLH(GameObject BPNAMLNEDMJ)
	{
		MCOADFPCHJP.DHPDMKAFCOD.MKPIHHGMKLH(BPNAMLNEDMJ);
	}
}
