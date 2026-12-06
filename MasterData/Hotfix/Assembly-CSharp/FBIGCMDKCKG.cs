using CommonFrameWork;
using DarkSpace;
using GF2.FixedMath;
using UnityEngine;

public class FBIGCMDKCKG
{
	private DarkLinePathCtrl DKPEKINMMKB;

	private GameObject OLNNLLENAPJ;

	private HNDLGGLPIJP DHIMBBAECIA;

	public void JFGKGBCMFHM()
	{
		if ((bool)OLNNLLENAPJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OLNNLLENAPJ);
			OLNNLLENAPJ = null;
		}
		if ((bool)DKPEKINMMKB)
		{
			DKPEKINMMKB?.BNMIMODLHDJ();
			if ((bool)DKPEKINMMKB.gameObject)
			{
				Object.Destroy(DKPEKINMMKB.gameObject);
			}
			DKPEKINMMKB = null;
		}
	}

	private void INOMJMFDGCF(KJJCLNLJNEK AGJGOOADFOB)
	{
		OLNNLLENAPJ.gameObject.transform.position = AGJGOOADFOB.HIBJHKBGELE;
		DHIMBBAECIA.BHBFPPOLDFG(PJLBEMJEBEL.NormalPrepareMove);
	}

	public void BBHEAEBNPCB(fixV3 IELCECJECBE, LKLOCECGHBK PDDNCBMGJHJ)
	{
		JPPKBHJFFKH();
		if (PDDNCBMGJHJ == null)
		{
			return;
		}
		int num = IELCECJECBE.x.MOKLNBFLMFP();
		int num2 = IELCECJECBE.z.MOKLNBFLMFP();
		ushort num3 = (ushort)PDDNCBMGJHJ.GFDIOAFKKNF.FABHKIENPEK;
		ushort num4 = (ushort)PDDNCBMGJHJ.GFDIOAFKKNF.FLEKCGFLJIA;
		if (num3 == num && num4 == num2)
		{
			INOMJMFDGCF(PDDNCBMGJHJ.GFDIOAFKKNF);
		}
		else if (DMAIBPDOCDD.GHHPFGOKCEM.MGHEJEIOLDA(num, num2, num3, num4))
		{
			DMAIBPDOCDD.GHHPFGOKCEM.PEHDIGANDBI(out var AHPBDLGGLLM);
			if (AHPBDLGGLLM != null && AHPBDLGGLLM.Count > 0)
			{
				INOMJMFDGCF(PDDNCBMGJHJ.GFDIOAFKKNF);
				DKPEKINMMKB.FJCKNDEFDKB(AHPBDLGGLLM);
			}
		}
	}

	public void JPPKBHJFFKH()
	{
		DHIMBBAECIA.BHBFPPOLDFG(PJLBEMJEBEL.NormalPrepareMove, LIGNEHLDCCF: false);
		DKPEKINMMKB?.BNMIMODLHDJ();
	}

	public FBIGCMDKCKG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void CBBBACEDFIK()
	{
		DKPEKINMMKB = DarkGameRoot.Ins.EffectRoot.GGIKAPJFCNL<DarkLinePathCtrl>();
		OLNNLLENAPJ = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/CombatGrid");
		OLNNLLENAPJ.SetActive(value: true);
		DHIMBBAECIA = new HNDLGGLPIJP();
		DHIMBBAECIA.LPGHBBNLIFA(OLNNLLENAPJ, PJLBEMJEBEL.NormalPrepareMove, LELAAMKKANP: true, CAGPDHGMGEG: false, JJOADGHFLBG.None, Vector3.zero);
	}
}
