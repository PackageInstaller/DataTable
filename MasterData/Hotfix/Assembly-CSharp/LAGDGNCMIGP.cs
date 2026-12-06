using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LAGDGNCMIGP
{
	[CompilerGenerated]
	private readonly IBPDGJENPAO HMFMAAEHCCN__BackingField;

	[CompilerGenerated]
	private KGFKFIJOIJO NPFPOFDCOPE__BackingField;

	private bool NEAFPBPFDMG;

	[SerializeField]
	private bool autoDestoryPlayer;

	[SerializeField]
	[Range(0f, 1f)]
	private float masterVolume = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float groupVolume = 1f;

	private float LLHJALFOCKI = 1f;

	private float BKJNKIJLGHI;

	[CompilerGenerated]
	private float MCLHCLJOEOF__BackingField;

	private float MNBFCBMGJKL = 1f;

	private List<LAGDGNCMIGP> DLBJLNPHKDO = new List<LAGDGNCMIGP>();

	[CompilerGenerated]
	private float DNGBMFGIJPP__BackingField;

	private float CNJKMCDFKHG = 1f;

	private float OOOEKPAHGPP;

	internal IBPDGJENPAO EEIOAOJHJIA
	{
		[CompilerGenerated]
		get
		{
			return HMFMAAEHCCN__BackingField;
		}
	}

	internal KGFKFIJOIJO EGEIOOFBADO
	{
		[CompilerGenerated]
		get
		{
			return NPFPOFDCOPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPFPOFDCOPE__BackingField = value;
		}
	}

	public string MJCCJIAMGLI => string.Empty;

	public bool BJJPADIPFIL
	{
		get
		{
			return NEAFPBPFDMG;
		}
		set
		{
			NEAFPBPFDMG = value;
		}
	}

	public bool NBCBMNIBGHP
	{
		get
		{
			return autoDestoryPlayer;
		}
		set
		{
			autoDestoryPlayer = value;
		}
	}

	public float IPJIKGHPDKK
	{
		get
		{
			return masterVolume;
		}
		set
		{
			masterVolume = value;
		}
	}

	public float CLIBLLMFLJM
	{
		get
		{
			return groupVolume;
		}
		set
		{
			groupVolume = value;
		}
	}

	public float JINLCONFANH
	{
		get
		{
			return LLHJALFOCKI;
		}
		set
		{
			LLHJALFOCKI = value;
		}
	}

	public float DALMFBNCJNJ
	{
		get
		{
			return BKJNKIJLGHI;
		}
		set
		{
			BKJNKIJLGHI = value;
		}
	}

	public float BDIPMLLOPCN
	{
		[CompilerGenerated]
		get
		{
			return MCLHCLJOEOF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MCLHCLJOEOF__BackingField = value;
		}
	}

	public List<LAGDGNCMIGP> PHMNMEJENPF => DLBJLNPHKDO;

	private float EAHELMADKNF
	{
		[CompilerGenerated]
		get
		{
			return DNGBMFGIJPP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DNGBMFGIJPP__BackingField = value;
		}
	}

	public bool CEGLHPJPGDC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	internal AudioSource BABJFBCIHHD(string NKBLLIDEIHL)
	{
		/*Error: Read out of bounds.*/;
	}

	internal void OFCHJEBIIKP(string NKBLLIDEIHL, float CCKHCDELPPB)
	{
	}

	internal void DMMOAJKCDHA(string NKBLLIDEIHL)
	{
	}

	internal float DELKICJBCGD(string NKBLLIDEIHL)
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	internal void MBPIIOJFANE(float CCKHCDELPPB)
	{
	}

	internal bool GCKEKIHDCJN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	internal float PBIPNFIGHIA(string LCHEENAAGGA)
	{
		float num = BDIPMLLOPCN * IPJIKGHPDKK * EEIOAOJHJIA.IPJIKGHPDKK;
		foreach (IBPDGJENPAO.JAEFEOEILGL item in EEIOAOJHJIA.IAONNNANLOC)
		{
			if (item.OBMPCABEPHF == LCHEENAAGGA)
			{
				num *= item.EHMDIDANIGG;
			}
		}
		return num * EAHELMADKNF;
	}

	internal void LPGHBBNLIFA(KGFKFIJOIJO HJECMEBFPNO)
	{
		EGEIOOFBADO = HJECMEBFPNO;
		BDIPMLLOPCN = CLIBLLMFLJM;
		MNBFCBMGJKL = 1f;
		EAHELMADKNF = 1f;
		CNJKMCDFKHG = 1f;
	}

	public void HNCPBCJFBKI()
	{
	}

	internal bool OKFDBJHGNAO(string NKBLLIDEIHL)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		EFLGOFBGFFH();
		BDIPMLLOPCN = KFMMBLOANJP(BDIPMLLOPCN, CLIBLLMFLJM, JINLCONFANH, ref BKJNKIJLGHI, ref MNBFCBMGJKL);
	}

	internal bool GCKEKIHDCJN(string NKBLLIDEIHL)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void EFLGOFBGFFH()
	{
		if (Mathf.Approximately(1f, EEIOAOJHJIA.EAHELMADKNF))
		{
			EAHELMADKNF = 1f;
			return;
		}
		if (PHMNMEJENPF.Count <= 0)
		{
			EAHELMADKNF = 1f;
			return;
		}
		float bHPNAHLMIHE = (PHMNMEJENPF.Exists((LAGDGNCMIGP x) => x.GCKEKIHDCJN()) ? EEIOAOJHJIA.EAHELMADKNF : 1f);
		EAHELMADKNF = KFMMBLOANJP(EAHELMADKNF, bHPNAHLMIHE, EEIOAOJHJIA.AIPPAENEMDO, ref OOOEKPAHGPP, ref CNJKMCDFKHG);
	}

	internal void BPHECINOEEH(string NKBLLIDEIHL)
	{
	}

	internal bool DCPOFKMFLNL(string NKBLLIDEIHL)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private float KFMMBLOANJP(float FEJNILNCPEL, float BHPNAHLMIHE, float CCKHCDELPPB, ref float LDFDKFBCNIF, ref float BIMLBBMNGDF)
	{
		if (LDFDKFBCNIF > 0f)
		{
			LDFDKFBCNIF -= 0.02f;
		}
		if (CCKHCDELPPB <= 0f)
		{
			BIMLBBMNGDF = 0f;
			return BHPNAHLMIHE;
		}
		if (Mathf.Abs(BHPNAHLMIHE - FEJNILNCPEL) < 0.001f)
		{
			BIMLBBMNGDF = 0f;
			return BHPNAHLMIHE;
		}
		return Mathf.SmoothDamp(FEJNILNCPEL, BHPNAHLMIHE, ref BIMLBBMNGDF, CCKHCDELPPB);
	}

	internal void DMLEOFBFDDO(float CCKHCDELPPB)
	{
	}

	internal void HHBIKEHCDKD(float CCKHCDELPPB)
	{
	}

	internal void PADJHECFOCO(string NKBLLIDEIHL, ADODONOFJMM DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM)
	{
	}

	public void PFKIDBMGDED()
	{
	}
}
