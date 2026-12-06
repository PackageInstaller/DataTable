using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BOGLKHOKKJO
{
	private class HFFDGDOECDB
	{
		public bool DNKINNAGKKE;

		public bool FLPDAMKHICE = true;
	}

	[CompilerGenerated]
	private bool HKIAMCKEKIO__BackingField;

	private PGGPCMNGCNA OPNMFNJGDBN;

	private HFFDGDOECDB[] GDLCGPDKJFH = new HFFDGDOECDB[3];

	private List<int> JJHGNFHJNDH = new List<int> { 1, 2 };

	public bool MKBACBHADCP
	{
		[CompilerGenerated]
		get
		{
			return HKIAMCKEKIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKIAMCKEKIO__BackingField = value;
		}
	}

	public bool PJINJLBBEKI()
	{
		int num = ENEOABBEOPN();
		bool flag = (num & 2) != 0;
		bool flag2 = (num & 4) != 0;
		return flag | flag2;
	}

	public bool BCKDCLMEBFA(KKGNCKOGBJP DCNCKLOKFJM)
	{
		return GDLCGPDKJFH[(int)DCNCKLOKFJM].DNKINNAGKKE;
	}

	public PGGPCMNGCNA EFPNBPBHJCG()
	{
		OPNMFNJGDBN.KLBABPAJKHI = ENEOABBEOPN();
		return OPNMFNJGDBN;
	}

	public void LPGHBBNLIFA()
	{
		MKBACBHADCP = true;
		OPNMFNJGDBN = new PGGPCMNGCNA();
		OPNMFNJGDBN.JHHHDCHKCDI = new Vector2(0f, 0f);
		OPNMFNJGDBN.HJPJCHFCFBJ = new Vector2(1f, 0f);
		OPNMFNJGDBN.KLBABPAJKHI = 1;
		OPCDLACOCLI();
	}

	public void GADAEMMGMDC(Vector2 NFCIPBMPPDE, Vector2 PEHFLCOLBON)
	{
		if (PEHFLCOLBON.x == 0f && PEHFLCOLBON.y == 0f)
		{
			PEHFLCOLBON = OPNMFNJGDBN.HJPJCHFCFBJ;
		}
		OPNMFNJGDBN.JHHHDCHKCDI = NFCIPBMPPDE;
		OPNMFNJGDBN.HJPJCHFCFBJ = PEHFLCOLBON;
		CGOHGBMEDLN(KKGNCKOGBJP.MoveAndFire, IMBDBDFDNLH: true);
	}

	public void CGOHGBMEDLN(KKGNCKOGBJP DCNCKLOKFJM, bool IMBDBDFDNLH)
	{
		MKBACBHADCP = true;
		GDLCGPDKJFH[(int)DCNCKLOKFJM].DNKINNAGKKE = IMBDBDFDNLH;
	}

	public void HPFGJLEAEAP()
	{
		MKBACBHADCP = false;
		MOJGNEMDEDB();
	}

	public bool BPPHOEHBHEO()
	{
		return (ENEOABBEOPN() & 2) != 0;
	}

	private void OPCDLACOCLI()
	{
		for (int i = 0; i < 3; i++)
		{
			HFFDGDOECDB hFFDGDOECDB = new HFFDGDOECDB();
			hFFDGDOECDB.DNKINNAGKKE = false;
			hFFDGDOECDB.FLPDAMKHICE = JJHGNFHJNDH.Contains(i);
			GDLCGPDKJFH[i] = hFFDGDOECDB;
		}
	}

	private int ENEOABBEOPN()
	{
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			if (GDLCGPDKJFH[i].DNKINNAGKKE)
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	private void MOJGNEMDEDB()
	{
		for (int i = 0; i < 3; i++)
		{
			if (!GDLCGPDKJFH[i].FLPDAMKHICE)
			{
				GDLCGPDKJFH[i].DNKINNAGKKE = false;
			}
		}
	}
}
