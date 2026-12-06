using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KGFKFIJOIJO : LKALIAGIFDE, LDGCKGJGEMN
{
	private const string PDMMFFNAJFN = "One shot audio";

	private Dictionary<string, LAGDGNCMIGP> FDHAKJMAHMA = new Dictionary<string, LAGDGNCMIGP>();

	[CompilerGenerated]
	private IBPDGJENPAO HMFMAAEHCCN__BackingField;

	private Dictionary<string, LAGDGNCMIGP> JBPDIDKHCFN => FDHAKJMAHMA;

	internal IBPDGJENPAO EEIOAOJHJIA
	{
		[CompilerGenerated]
		get
		{
			return HMFMAAEHCCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMFMAAEHCCN__BackingField = value;
		}
	}

	public bool CEGLHPJPGDC
	{
		get
		{
			foreach (KeyValuePair<string, LAGDGNCMIGP> item in JBPDIDKHCFN)
			{
				if (item.Value.CEGLHPJPGDC)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void EEPKLDJGCIO(string MHCLLDKNEPE)
	{
		HJPGIEPEENB(MHCLLDKNEPE)?.HNCPBCJFBKI();
	}

	public float FMJJOHHFOOK(string MHCLLDKNEPE)
	{
		LAGDGNCMIGP lAGDGNCMIGP = HJPGIEPEENB(MHCLLDKNEPE);
		if (lAGDGNCMIGP == null)
		{
			Debug.LogError(MHCLLDKNEPE + " is not created");
			return 1f;
		}
		return lAGDGNCMIGP.CLIBLLMFLJM;
	}

	public bool AFBBIMHJJCF(string MHCLLDKNEPE)
	{
		LAGDGNCMIGP lAGDGNCMIGP = HJPGIEPEENB(MHCLLDKNEPE);
		if (lAGDGNCMIGP == null)
		{
			Debug.LogError(MHCLLDKNEPE + " is not created");
			return false;
		}
		return lAGDGNCMIGP.BJJPADIPFIL;
	}

	public LAGDGNCMIGP HJPGIEPEENB(string LOFOELMBDBM)
	{
		if (!JBPDIDKHCFN.TryGetValue(LOFOELMBDBM, out var value))
		{
			return null;
		}
		return value;
	}

	public void CDCMPFFIDFL(string MHCLLDKNEPE)
	{
		HJPGIEPEENB(MHCLLDKNEPE)?.PFKIDBMGDED();
	}

	public void KIANKENPLNH(string MHCLLDKNEPE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		HJPGIEPEENB(MHCLLDKNEPE)?.MBPIIOJFANE(CCKHCDELPPB);
	}

	public bool HFPDBGLJOMM(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return BLCHKFAPHBM(MHCLLDKNEPE).DCPOFKMFLNL(NKBLLIDEIHL);
	}

	public AudioSource BABJFBCIHHD(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return HJPGIEPEENB(MHCLLDKNEPE)?.BABJFBCIHHD(NKBLLIDEIHL);
	}

	public void JPBLGBOBBFJ(string MHCLLDKNEPE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		HJPGIEPEENB(MHCLLDKNEPE)?.HHBIKEHCDKD(CCKHCDELPPB);
	}

	public void PADJHECFOCO(string MHCLLDKNEPE, string NKBLLIDEIHL, ADODONOFJMM DMLAAAJAFLL, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		BLCHKFAPHBM(MHCLLDKNEPE).PADJHECFOCO(NKBLLIDEIHL, DMLAAAJAFLL, GHPNFLGBKDD, MKNABCFNJPM);
	}

	public void HHBIKEHCDKD(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, LAGDGNCMIGP> item in JBPDIDKHCFN)
		{
			item.Value.HHBIKEHCDKD(CCKHCDELPPB);
		}
	}

	public bool GCKEKIHDCJN(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return HJPGIEPEENB(MHCLLDKNEPE)?.GCKEKIHDCJN(NKBLLIDEIHL) ?? false;
	}

	private LAGDGNCMIGP BLCHKFAPHBM(string LOFOELMBDBM)
	{
		return HJPGIEPEENB(LOFOELMBDBM);
	}

	public void OFCHJEBIIKP(string MHCLLDKNEPE, string NKBLLIDEIHL, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		HJPGIEPEENB(MHCLLDKNEPE)?.OFCHJEBIIKP(NKBLLIDEIHL, CCKHCDELPPB);
	}

	public void LPGHBBNLIFA(IBPDGJENPAO JKGJEPINPPH, List<string> GAIJLAECPEJ)
	{
		EEIOAOJHJIA = JKGJEPINPPH;
	}

	public float LNNPDPEIKBE(string MHCLLDKNEPE)
	{
		LAGDGNCMIGP lAGDGNCMIGP = HJPGIEPEENB(MHCLLDKNEPE);
		if (lAGDGNCMIGP == null)
		{
			Debug.LogError(MHCLLDKNEPE + " is not created");
			return 1f;
		}
		return lAGDGNCMIGP.IPJIKGHPDKK;
	}

	public void FLJKKDKPDPB(string MHCLLDKNEPE, float NGIIIJKBPKB, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		LAGDGNCMIGP lAGDGNCMIGP = BLCHKFAPHBM(MHCLLDKNEPE);
		lAGDGNCMIGP.CLIBLLMFLJM = NGIIIJKBPKB;
		lAGDGNCMIGP.JINLCONFANH = CCKHCDELPPB;
	}

	public void DMMOAJKCDHA(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		BLCHKFAPHBM(MHCLLDKNEPE).DMMOAJKCDHA(NKBLLIDEIHL);
	}

	public void DMLEOFBFDDO(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, LAGDGNCMIGP> item in JBPDIDKHCFN)
		{
			item.Value.DMLEOFBFDDO(CCKHCDELPPB);
		}
	}

	public void DKINKHBIMJB(string MHCLLDKNEPE, float NGIIIJKBPKB)
	{
		BLCHKFAPHBM(MHCLLDKNEPE).IPJIKGHPDKK = NGIIIJKBPKB;
	}

	public bool GCKEKIHDCJN(string MHCLLDKNEPE)
	{
		return HJPGIEPEENB(MHCLLDKNEPE)?.GCKEKIHDCJN() ?? false;
	}

	public float DELKICJBCGD(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return HJPGIEPEENB(MHCLLDKNEPE)?.DELKICJBCGD(NKBLLIDEIHL) ?? 0f;
	}

	public void CHBOHNLGCLH(string MHCLLDKNEPE, bool NEAFPBPFDMG)
	{
		BLCHKFAPHBM(MHCLLDKNEPE).BJJPADIPFIL = NEAFPBPFDMG;
	}
}
