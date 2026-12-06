using System.Collections.Generic;

public sealed class PHHGIIMAEMF : AKHIBLOHJJK
{
	private HEPNKCKNDMA OLMHLIKNIMH;

	private readonly List<GHCJGELIJML> AAAAMGPNPMJ = new List<GHCJGELIJML>();

	private readonly HashSet<uint> BPMHMPCONGB = new HashSet<uint>();

	private uint EBGHHMIKNKK;

	private uint BIHLEKAIAKH;

	private bool PLPOHJPFCAG;

	private bool PCPPGFGPKBG;

	public override string OIMGENJLJHB => "End";

	public override OEJACKPCJAB FKCKMFIFDGD
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void GCOIBHGFMOC()
	{
		PLPOHJPFCAG = false;
		LDHMMHCOMHN();
		OLMHLIKNIMH?.MHEEICBDOEE();
		OLMHLIKNIMH = null;
		EBGHHMIKNKK = 0u;
		BIHLEKAIAKH = 0u;
		AAAAMGPNPMJ.Clear();
		BPMHMPCONGB.Clear();
	}

	private void FLIBPHLPPHE()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	private void LCACMNIMPHK(uint MBEJEOAELJK)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	private void DIIAMIMGOEO(uint MBEJEOAELJK, PABGMDOBDPM DCNCKLOKFJM)
	{
		LCACMNIMPHK(MBEJEOAELJK);
	}

	public override void LPGHBBNLIFA()
	{
		IMGJCKONECM.KKGKLEDJADN.PNIJEOPHBEE();
		OLMHLIKNIMH = new HEPNKCKNDMA(IMGJCKONECM.KKGKLEDJADN.JBJILGPFMHJ());
		OLMHLIKNIMH.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public override void FJCKNDEFDKB()
	{
		PLPOHJPFCAG = true;
		BAOGBLMPPNN();
		OLMHLIKNIMH?.AGHHMENBCAK(IDJOLHPECMD: true);
		OOBMAFNFHCM();
	}

	private void LPJIEGCBCAN(uint MBEJEOAELJK, uint MDGKPNMCALN)
	{
		if (PLPOHJPFCAG && BPMHMPCONGB.Contains(MBEJEOAELJK))
		{
			CEIDPIABHMF();
		}
	}

	private void BAOGBLMPPNN()
	{
		if (!PCPPGFGPKBG)
		{
			FGBKLDGJDIJ.ADKHCFAPJPD.BKLNOBHICGJ(FLIBPHLPPHE);
			FGBKLDGJDIJ.MCAAPOJMLBO.BKLNOBHICGJ(LCACMNIMPHK);
			FGBKLDGJDIJ.MMEHPMAGGFH.BKLNOBHICGJ(DIIAMIMGOEO);
			FGBKLDGJDIJ.FFCJICPOAHM.BKLNOBHICGJ(LPJIEGCBCAN);
			PCPPGFGPKBG = true;
		}
	}

	private bool PJGKEMEAPGO(GHCJGELIJML NLNIODAMACF)
	{
		if (NLNIODAMACF == null || NLNIODAMACF.NLCEOGLCJCH != KLHLNPFLBCH.Endgame || (NLNIODAMACF.BFNMHCFDELN != PABGMDOBDPM.Doing && NLNIODAMACF.BFNMHCFDELN != PABGMDOBDPM.CanFinish))
		{
			return false;
		}
		IReadOnlyList<BAFGDOHJGHK> readOnlyList = NLNIODAMACF.EHOMLJOEPPB();
		if (NLNIODAMACF.NIGNAOPNOIE == BIHLEKAIAKH)
		{
			return true;
		}
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i).KMHBDPOLGBA == EBGHHMIKNKK)
			{
				return true;
			}
		}
		return false;
	}

	public override void BNMIMODLHDJ()
	{
		PLPOHJPFCAG = false;
		LDHMMHCOMHN();
		OLMHLIKNIMH?.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void LDHMMHCOMHN()
	{
		if (PCPPGFGPKBG)
		{
			FGBKLDGJDIJ.ADKHCFAPJPD.MODICEEOPPK(FLIBPHLPPHE);
			FGBKLDGJDIJ.MCAAPOJMLBO.MODICEEOPPK(LCACMNIMPHK);
			FGBKLDGJDIJ.MMEHPMAGGFH.MODICEEOPPK(DIIAMIMGOEO);
			FGBKLDGJDIJ.FFCJICPOAHM.MODICEEOPPK(LPJIEGCBCAN);
			PCPPGFGPKBG = false;
		}
	}

	private void CEIDPIABHMF()
	{
		AAAAMGPNPMJ.Clear();
		BPMHMPCONGB.Clear();
		List<GHCJGELIJML> list = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF?.CELHLAAMEDA();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				GHCJGELIJML gHCJGELIJML = list.get_Item(i);
				if (PJGKEMEAPGO(gHCJGELIJML))
				{
					AAAAMGPNPMJ.Add(gHCJGELIJML);
					BPMHMPCONGB.Add(gHCJGELIJML.NIGNAOPNOIE);
				}
			}
		}
		AAAAMGPNPMJ.Sort((GHCJGELIJML left, GHCJGELIJML right) => left.NIGNAOPNOIE.CompareTo(right.NIGNAOPNOIE));
		OLMHLIKNIMH?.CEIDPIABHMF(AAAAMGPNPMJ, EBGHHMIKNKK);
	}

	public override void OOBMAFNFHCM()
	{
		if (OLMHLIKNIMH != null)
		{
			if (!ADKPGAJEHNF.EJFKOLNJNDA(out var DMLAAAJAFLL) || DMLAAAJAFLL.BHHGAOODPKH == null)
			{
				EBGHHMIKNKK = 0u;
				BIHLEKAIAKH = 0u;
				AAAAMGPNPMJ.Clear();
				BPMHMPCONGB.Clear();
				OLMHLIKNIMH.NIJCKENBIHJ();
			}
			else
			{
				EBGHHMIKNKK = DMLAAAJAFLL.BHHGAOODPKH.GICFPAGICGE;
				BIHLEKAIAKH = DMLAAAJAFLL.BHHGAOODPKH.BJJDGJBHGNC;
				OLMHLIKNIMH.PKBKGFGNFBL(DMLAAAJAFLL);
				CEIDPIABHMF();
			}
		}
	}
}
