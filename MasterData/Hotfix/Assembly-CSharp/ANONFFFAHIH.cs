using System;
using System.Collections.Generic;
using System.Text;

public class ANONFFFAHIH : NNMDFGDHBIO
{
	private static readonly MBEJKDHHKPO[] BLFFHIPNMLM = new MBEJKDHHKPO[2]
	{
		MBEJKDHHKPO.ForbiddenAttack,
		MBEJKDHHKPO.ForbiddenRunAndRoll
	};

	private static readonly GAOIAFMJJNA[] JDIBOGCFMNM = new GAOIAFMJJNA[4]
	{
		GAOIAFMJJNA.UnitCharacter,
		GAOIAFMJJNA.EnemyEntity,
		GAOIAFMJJNA.NpcEntity,
		GAOIAFMJJNA.InterationEntity
	};

	private bool HKHBJNEDMAB;

	private readonly HashSet<CBDAOOCJGCJ> KBDHIHHKKDI = new HashSet<CBDAOOCJGCJ>();

	private readonly HashSet<CBDAOOCJGCJ> CPLDIMDNHLG = new HashSet<CBDAOOCJGCJ>();

	private readonly HashSet<NOIBENINIII> JDNDJMDHJPB = new HashSet<NOIBENINIII>();

	private HashSet<NOIBENINIII> IEPJCIIDHAG = new HashSet<NOIBENINIII>();

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(128);

	private int IDKOIMGADFB;

	private int EMGKINIGKNO;

	private long JLBKABKFKPA;

	private string GNHHABPBLLO = "ready";

	private readonly Action<EODAEGNPHMD> DDGFEJKLPJE = (EODAEGNPHMD c) =>
	{
		c.MNLAPFFEPKO();
	};

	private readonly Action<EODAEGNPHMD> EHEGJDBEGBD = (EODAEGNPHMD c) =>
	{
		c.FALEAEBMACA();
	};

	private static ANONFFFAHIH DNGJAMEIHDN
	{
		get
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: ldloca 31 (out-of-bounds)*/;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static bool EJCBMNDMHIE => DNGJAMEIHDN?.HKHBJNEDMAB ?? false;

	public static bool IJPHMELIOHJ
	{
		get
		{
			ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
			if (ACICDLHOIDK.MPECJJEOJEI == 0)
			{
				if (aNONFFFAHIH != null)
				{
					if (!aNONFFFAHIH.HKHBJNEDMAB)
					{
						return aNONFFFAHIH.KBDHIHHKKDI.Count > 0;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public static int NGLDMHBFJIJ => DNGJAMEIHDN?.JDNDJMDHJPB.Count ?? 0;

	public static int EBHGLLLHAHL => DNGJAMEIHDN?.IDKOIMGADFB ?? 0;

	public static int HDKAODMFOFB => DNGJAMEIHDN?.EMGKINIGKNO ?? 0;

	public static string BJMJDOENLFM
	{
		get
		{
			ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
			if (aNONFFFAHIH == null)
			{
				return "TimeStop 未运行(局外)";
			}
			return aNONFFFAHIH.KBDOGMLBANG();
		}
	}

	public static void GCOIBHGFMOC(CBDAOOCJGCJ IMJEPJKHLDA)
	{
		ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
		if (aNONFFFAHIH != null)
		{
			aNONFFFAHIH.KBDHIHHKKDI.Remove(IMJEPJKHLDA);
			aNONFFFAHIH.GNHHABPBLLO = "release:" + EEONDHPKNNN(IMJEPJKHLDA);
		}
	}

	private void BLLDDCBCLJF()
	{
		foreach (NOIBENINIII item in JDNDJMDHJPB)
		{
			if (item != null && !item.PCEENLDJAOB)
			{
				PLEOBOCBDMP lJLGPNJMHOH = item.LJLGPNJMHOH;
				if (lJLGPNJMHOH != null)
				{
					lJLGPNJMHOH.MEPGPMCLDPI(MBEJKDHHKPO.ForbiddenMove, BLFFHIPNMLM);
					item.LGEIODCKPEC?.DJGIEFHKCNL(EHEGJDBEGBD);
				}
			}
		}
		JDNDJMDHJPB.Clear();
		JNINCFLONHN();
		foreach (NOIBENINIII item2 in IEPJCIIDHAG)
		{
			if (item2 != null)
			{
				CMJHCHAJBLE(item2, LFPOKKAEMHH: false);
			}
		}
		IDKOIMGADFB = 0;
	}

	private void LIPECKKJHFO(HashSet<CBDAOOCJGCJ> NAIJCLKMPEF)
	{
		if (NAIJCLKMPEF.Count == 0)
		{
			FIMGJFKPPOO.Append("none");
			return;
		}
		bool flag = true;
		foreach (CBDAOOCJGCJ item in NAIJCLKMPEF)
		{
			if (!flag)
			{
				FIMGJFKPPOO.Append('|');
			}
			FIMGJFKPPOO.Append(EEONDHPKNNN(item));
			flag = false;
		}
	}

	private void HEBEMOFOJCP(float PHLIBECGKMO)
	{
		bool flag = KBDHIHHKKDI.Count > 0;
		KMEFBFAGILD();
		if (flag != HKHBJNEDMAB)
		{
			HKHBJNEDMAB = flag;
			if (flag)
			{
				OKEIPHALFBG();
				GNHHABPBLLO = "freeze";
			}
			else
			{
				BLLDDCBCLJF();
				GNHHABPBLLO = "unfreeze";
			}
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
		}
		else if (HKHBJNEDMAB)
		{
			OKEIPHALFBG();
		}
	}

	private void JNINCFLONHN()
	{
		IEPJCIIDHAG.Clear();
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL != null)
		{
			for (int i = 0; i < JDIBOGCFMNM.Length; i++)
			{
				gMHPHGGHCAL.CNLPBBCAOFO(JDIBOGCFMNM[i], ref IEPJCIIDHAG, GBDIEGOIIHH: false);
			}
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			IEPJCIIDHAG.Add(nOIBENINIII);
		}
	}

	public static void KNENHEMPCIB(CBDAOOCJGCJ IMJEPJKHLDA)
	{
		ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
		if (aNONFFFAHIH != null)
		{
			aNONFFFAHIH.KBDHIHHKKDI.Add(IMJEPJKHLDA);
			aNONFFFAHIH.GNHHABPBLLO = "request:" + EEONDHPKNNN(IMJEPJKHLDA);
		}
	}

	private static string EEONDHPKNNN(CBDAOOCJGCJ IMJEPJKHLDA)
	{
		return IMJEPJKHLDA switch
		{
			CBDAOOCJGCJ.Debug => "Debug", 
			CBDAOOCJGCJ.Server => "Server", 
			CBDAOOCJGCJ.Setting => "Setting", 
			CBDAOOCJGCJ.Guide => "Guide", 
			CBDAOOCJGCJ.GuideAlbum => "GuideAlbum", 
			CBDAOOCJGCJ.Settlement => "Settlement", 
			CBDAOOCJGCJ.Cutscene => "Cutscene", 
			_ => "Unknown", 
		};
	}

	public static void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		DNGJAMEIHDN?.HEBEMOFOJCP(PHLIBECGKMO);
	}

	private void OKEIPHALFBG()
	{
		JNINCFLONHN();
		int num = 0;
		foreach (NOIBENINIII item in IEPJCIIDHAG)
		{
			if (item != null && !item.PCEENLDJAOB)
			{
				PLEOBOCBDMP lJLGPNJMHOH = item.LJLGPNJMHOH;
				if (lJLGPNJMHOH != null && !JDNDJMDHJPB.Contains(item))
				{
					lJLGPNJMHOH.IBNNNEKFGEB(MBEJKDHHKPO.ForbiddenMove, BLFFHIPNMLM);
					JDNDJMDHJPB.Add(item);
					item.LGEIODCKPEC?.DJGIEFHKCNL(DDGFEJKLPJE);
				}
				if (CMJHCHAJBLE(item, LFPOKKAEMHH: true))
				{
					num++;
				}
			}
		}
		IDKOIMGADFB = num;
	}

	public static void OGKCMMOJGPC(bool ECACABAAFDJ, long JKLLLBIGAEJ)
	{
		ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
		if (aNONFFFAHIH != null)
		{
			aNONFFFAHIH.JLBKABKFKPA = JKLLLBIGAEJ;
			if (ECACABAAFDJ)
			{
				aNONFFFAHIH.KBDHIHHKKDI.Add(CBDAOOCJGCJ.Server);
			}
			else
			{
				aNONFFFAHIH.KBDHIHHKKDI.Remove(CBDAOOCJGCJ.Server);
			}
			aNONFFFAHIH.GNHHABPBLLO = (ECACABAAFDJ ? "serverNotify:on" : "serverNotify:off");
		}
	}

	public static void GIMOAIABDEF(CJPBKHCEOHB MEOJCIHJJNN)
	{
		ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
		if (aNONFFFAHIH != null)
		{
			aNONFFFAHIH.EMGKINIGKNO++;
			aNONFFFAHIH.GNHHABPBLLO = "damageOpBlocked";
			ICGIBJMKKJL.JDBICMFCDPD($"[TimeStop] damageOpBlocked op={MEOJCIHJJNN?.GetType().Name} count={aNONFFFAHIH.EMGKINIGKNO}");
		}
	}

	public override void DMACILDKJIL()
	{
	}

	private void KMEFBFAGILD()
	{
		CPLDIMDNHLG.Clear();
		if (KBDHIHHKKDI.Count == 0)
		{
			return;
		}
		foreach (CBDAOOCJGCJ item in KBDHIHHKKDI)
		{
			CPLDIMDNHLG.Add(item);
		}
	}

	private bool CMJHCHAJBLE(NOIBENINIII DKCCIKDMMLJ, bool LFPOKKAEMHH)
	{
		BAGDELDIAIK bAGDELDIAIK = DKCCIKDMMLJ?.NKGLAKNLJJM?.DIMLPEDMIBI?.KEKHHLLMHOM;
		if (bAGDELDIAIK == null)
		{
			return false;
		}
		bAGDELDIAIK.EFFLDGHDCDD(LFPOKKAEMHH);
		return true;
	}

	public static bool CEAMMALAAJH(CBDAOOCJGCJ IMJEPJKHLDA)
	{
		return DNGJAMEIHDN?.CPLDIMDNHLG.Contains(IMJEPJKHLDA) ?? false;
	}

	private string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		FIMGJFKPPOO.Append("frozen=").Append(HKHBJNEDMAB);
		FIMGJFKPPOO.Append(" active=");
		LIPECKKJHFO(CPLDIMDNHLG);
		FIMGJFKPPOO.Append(" pending=");
		LIPECKKJHFO(KBDHIHHKKDI);
		FIMGJFKPPOO.Append(" flagged=").Append(JDNDJMDHJPB.Count);
		FIMGJFKPPOO.Append(" paused=").Append(IDKOIMGADFB);
		FIMGJFKPPOO.Append(" opBlocked=").Append(EMGKINIGKNO);
		FIMGJFKPPOO.Append(" serverMs=").Append(JLBKABKFKPA);
		FIMGJFKPPOO.Append(" last=").Append(GNHHABPBLLO);
		return FIMGJFKPPOO.ToString();
	}

	public static void BOIMKFOAOOM(uint PKKBABBBPAA)
	{
		ANONFFFAHIH aNONFFFAHIH = DNGJAMEIHDN;
		if (aNONFFFAHIH != null)
		{
			if (PKKBABBBPAA != 0)
			{
				aNONFFFAHIH.KBDHIHHKKDI.Add(CBDAOOCJGCJ.Server);
			}
			else
			{
				aNONFFFAHIH.KBDHIHHKKDI.Remove(CBDAOOCJGCJ.Server);
			}
			aNONFFFAHIH.GNHHABPBLLO = "serverFreezeMask:" + PKKBABBBPAA;
		}
	}

	public static bool PIGFPGOIMDG(CBDAOOCJGCJ IMJEPJKHLDA)
	{
		return DNGJAMEIHDN?.KBDHIHHKKDI.Contains(IMJEPJKHLDA) ?? false;
	}

	public override void HFDIIEGCJFF()
	{
		if (HKHBJNEDMAB)
		{
			BLLDDCBCLJF();
			HKHBJNEDMAB = false;
		}
		KBDHIHHKKDI.Clear();
	}

	public override void BIAFEHHDHEF()
	{
	}
}
