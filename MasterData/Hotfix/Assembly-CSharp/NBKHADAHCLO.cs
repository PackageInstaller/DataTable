using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class NBKHADAHCLO : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

	private BDMBBEEBBJP GDLEOKDBOJD;

	protected float LPJPJAJLDOK;

	protected Vector3 PAEKIIOAMHO;

	protected Vector3 DBKKOHPFFGI;

	protected fixV3 PMGNONIMOAB;

	public bool KIINJDJJPCF => true;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
	}

	public IGGNGIGKCGC BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public float FJGEBJEBPJG
	{
		[CompilerGenerated]
		get
		{
			return OGIKMMLFLHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGIKMMLFLHP__BackingField = value;
		}
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return LKKLICGMOFE;
	}

	public NBKHADAHCLO(BDMBBEEBBJP IEELGIJIDAL, Vector3 BHPNAHLMIHE, float LMPKNNDBFFF, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		GDLEOKDBOJD = IEELGIJIDAL;
		LKKLICGMOFE.Add(GDLEOKDBOJD);
		PAEKIIOAMHO = GDLEOKDBOJD.DIMLPEDMIBI.FMFKPIGFEJD.position;
		PMGNONIMOAB = fixV3.EPKDOJLJKKD(BHPNAHLMIHE.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB);
		DBKKOHPFFGI = BHPNAHLMIHE;
		LPJPJAJLDOK = LMPKNNDBFFF;
		GDLEOKDBOJD.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
		if (GDLEOKDBOJD.KFBECIBMOEF != null)
		{
			GDLEOKDBOJD.KFBECIBMOEF.GBNOEHEOHOI = true;
		}
	}

	protected unsafe virtual Vector3 DIGBPALPCIE()
	{
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000f: Invalid comparison between Unknown and I
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0004: Stack underflow*/ > /*Error: ldloc 51 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: ldarga 53 (out-of-bounds)*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		nuint num;
		checked
		{
			num = (nuint)(*unchecked((short*)(nint)/*Error near IL_000d: Stack underflow*/));
		}
		if ((nint)/*Error near IL_0011: Stack underflow*/ > (nint)num)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0018: Stack underflow*/ <= (int)(uint)(double)/*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001a: Stack underflow*/ != /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = checked(/*Error near IL_001d: Stack underflow*/ * /*Error near IL_001d: Stack underflow*/);
		if (Unsafe.As<_003F, UIntPtr>(ref val) >= Unsafe.As<NBKHADAHCLO, UIntPtr>(ref this))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0026: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0026: Read out of bounds.*/;
	}

	public NBKHADAHCLO(DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(CBJNHMPKKCN.BJHIGAPDGBP, out var PLJIMODMACH))
		{
			GDLEOKDBOJD = PLJIMODMACH;
			LKKLICGMOFE.Add(GDLEOKDBOJD);
			PAEKIIOAMHO = GDLEOKDBOJD.DIMLPEDMIBI.FMFKPIGFEJD.position;
			PMGNONIMOAB = CBJNHMPKKCN.FEEJPOONKEC.COLDJCAAFOG.HLOMMDLCDJI();
			DBKKOHPFFGI = PMGNONIMOAB.AOGEIEMALKN();
			int num = Mathf.RoundToInt((PAEKIIOAMHO - DBKKOHPFFGI).magnitude / 1.8f);
			LPJPJAJLDOK = 0.1f * (float)num;
		}
		GDLEOKDBOJD.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
		if (GDLEOKDBOJD.KFBECIBMOEF != null)
		{
			GDLEOKDBOJD.KFBECIBMOEF.GBNOEHEOHOI = true;
		}
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public void BCAPDAOGDPO()
	{
		if (GDLEOKDBOJD == null)
		{
			BFNMHCFDELN = IGGNGIGKCGC.End;
			return;
		}
		FJGEBJEBPJG = LPJPJAJLDOK;
		BFNMHCFDELN = IGGNGIGKCGC.Running;
		GDLEOKDBOJD.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.MoveEventBegin));
	}

	public void Update(float PHLIBECGKMO)
	{
		if (!(FJGEBJEBPJG > 0f))
		{
			return;
		}
		FJGEBJEBPJG -= PHLIBECGKMO;
		if (FJGEBJEBPJG <= 0f)
		{
			GDLEOKDBOJD.EDIEEOPCNLN(PMGNONIMOAB);
			GDLEOKDBOJD.DIMLPEDMIBI.FMFKPIGFEJD.position = DBKKOHPFFGI;
			if (GDLEOKDBOJD.KFBECIBMOEF != null)
			{
				GDLEOKDBOJD.KFBECIBMOEF.GBNOEHEOHOI = false;
			}
			BFNMHCFDELN = IGGNGIGKCGC.End;
			GDLEOKDBOJD.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.MoveEventEnd));
		}
		else
		{
			GDLEOKDBOJD.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(DIGBPALPCIE().NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB));
			GDLEOKDBOJD.DIMLPEDMIBI.FMFKPIGFEJD.position = DIGBPALPCIE();
		}
	}
}
