using System.Threading.Tasks;

public class JJMAHENPPAJ : CKDBPNGOEDK
{
	protected virtual async Task<JIOHDAJHPIN> FCGGHFDONJD()
	{
		MLNLDKKCBGJ oGCBNKODAJE = LBAGFFMFJLC.OGCBNKODAJE;
		IDHPNPALDKG iDHPNPALDKG = new IDHPNPALDKG();
		if (oGCBNKODAJE.PJBBFJBCHIC != null)
		{
			uint[] pJBBFJBCHIC = oGCBNKODAJE.PJBBFJBCHIC;
			foreach (uint item in pJBBFJBCHIC)
			{
				iDHPNPALDKG.NNLNCDFHMCM.Add(item);
			}
		}
		if (iDHPNPALDKG.NNLNCDFHMCM.Count == 0)
		{
			iDHPNPALDKG.NNLNCDFHMCM.Add(1017u);
		}
		iDHPNPALDKG.OBABGIKACIM = oGCBNKODAJE.OBABGIKACIM;
		iDHPNPALDKG.JCBJDOENKDJ = oGCBNKODAJE.JCBJDOENKDJ;
		if (oGCBNKODAJE.FBLDDIDCHFE != null)
		{
			iDHPNPALDKG.DCPIBFHOHJJ.Add(oGCBNKODAJE.FBLDDIDCHFE);
		}
		global::NBJLOGKMIIH<KFPFAEPCABK> nBJLOGKMIIH = await OGFHOPDKPGI<KFPFAEPCABK, IDHPNPALDKG>(iDHPNPALDKG, FPDPCLKGMJF.Main);
		if (!nBJLOGKMIIH.MBMAABPMKGO())
		{
			return JIOHDAJHPIN.Failed;
		}
		KFPFAEPCABK dCAPJGFNDFA = nBJLOGKMIIH.DCAPJGFNDFA;
		if (dCAPJGFNDFA == null)
		{
			return JIOHDAJHPIN.Failed;
		}
		LBAGFFMFJLC.COOIPINJLOH(dCAPJGFNDFA);
		LBAGFFMFJLC.DPOLKCMDGBF(JLDANEKNAAH: true);
		return JIOHDAJHPIN.Success;
	}

	protected override async void IAEAODFINFO()
	{
		KJFBKFFEHOJ(await FCGGHFDONJD());
	}

	public JJMAHENPPAJ()
	{
		//IL_0004: Expected I8, but got Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (long)((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
