using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class JKKJNAHBGNJ : Singleton<JKKJNAHBGNJ>
{
	protected Stack<GameObject> KBFPGDPJBAJ = new Stack<GameObject>(8);

	protected Transform AMNJKLANMEI;

	protected Stack<HLIHDKEAEEM> LCJMPFNCNMM = new Stack<HLIHDKEAEEM>(4);

	protected Stack<DJLDNAJPCDN> LPIKPHCEHJH = new Stack<DJLDNAJPCDN>(4);

	[CompilerGenerated]
	private bool MMMNKHKOIGB__BackingField;

	public bool IDBBPELFAFD
	{
		[CompilerGenerated]
		get
		{
			return MMMNKHKOIGB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MMMNKHKOIGB__BackingField = value;
		}
	}

	public void EMGPPKIIOCB(DJLDNAJPCDN BPNAMLNEDMJ)
	{
		Stack<DJLDNAJPCDN> lPIKPHCEHJH = LPIKPHCEHJH;
		BPNAMLNEDMJ.CDGBJPIFIIN(PJAAFIACCHN());
		lPIKPHCEHJH.Push(BPNAMLNEDMJ);
	}

	public HLIHDKEAEEM NHOJKAIJNAL()
	{
		HLIHDKEAEEM hLIHDKEAEEM = null;
		Stack<HLIHDKEAEEM> lCJMPFNCNMM = LCJMPFNCNMM;
		if (LCJMPFNCNMM.Count > 0)
		{
			hLIHDKEAEEM = lCJMPFNCNMM.Pop();
			if (hLIHDKEAEEM == null || !hLIHDKEAEEM.KFLNGOJDEFP())
			{
				NKPCJIMOOLG.NHADPLDNKPF("缓存池中CombatElementTips为空， 已做容错");
				return new HLIHDKEAEEM();
			}
			return hLIHDKEAEEM;
		}
		return new HLIHDKEAEEM();
	}

	public void LPGHBBNLIFA()
	{
		HLIHDKEAEEM bPNAMLNEDMJ = NHOJKAIJNAL();
		HLIHDKEAEEM bPNAMLNEDMJ2 = NHOJKAIJNAL();
		PGPOCHKNHLD(bPNAMLNEDMJ);
		PGPOCHKNHLD(bPNAMLNEDMJ2);
	}

	public Transform PJAAFIACCHN()
	{
		if (AMNJKLANMEI == null)
		{
			GameObject gameObject = GameObject.Find("PrefabPoolRoot");
			AMNJKLANMEI = gameObject.transform;
		}
		return AMNJKLANMEI;
	}

	public void BCFPBHNMAOC()
	{
		if (KBFPGDPJBAJ != null)
		{
			foreach (GameObject item in KBFPGDPJBAJ)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
			KBFPGDPJBAJ.Clear();
		}
		if (LCJMPFNCNMM != null)
		{
			foreach (HLIHDKEAEEM item2 in LCJMPFNCNMM)
			{
				item2?.GCOIBHGFMOC();
			}
			LCJMPFNCNMM.Clear();
		}
		if (LPIKPHCEHJH == null)
		{
			return;
		}
		foreach (DJLDNAJPCDN item3 in LPIKPHCEHJH)
		{
			item3?.MHEEICBDOEE();
		}
		LPIKPHCEHJH.Clear();
	}

	public DJLDNAJPCDN CGOIPHCHAKI()
	{
		DJLDNAJPCDN dJLDNAJPCDN = null;
		Stack<DJLDNAJPCDN> lPIKPHCEHJH = LPIKPHCEHJH;
		if (LPIKPHCEHJH.Count > 0)
		{
			dJLDNAJPCDN = lPIKPHCEHJH.Pop();
			if (dJLDNAJPCDN == null || !dJLDNAJPCDN.KFLNGOJDEFP())
			{
				NKPCJIMOOLG.NHADPLDNKPF("缓存池中ComBatElementItemTips为空， 已做容错");
				return new DJLDNAJPCDN();
			}
			return dJLDNAJPCDN;
		}
		return new DJLDNAJPCDN();
	}

	public void PGPOCHKNHLD(HLIHDKEAEEM BPNAMLNEDMJ)
	{
		Stack<HLIHDKEAEEM> lCJMPFNCNMM = LCJMPFNCNMM;
		BPNAMLNEDMJ.CDGBJPIFIIN(PJAAFIACCHN());
		lCJMPFNCNMM.Push(BPNAMLNEDMJ);
	}
}
