using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class INKLJKHHPFJ : Singleton<INKLJKHHPFJ>, ODNDGNACLCE
{
	private Dictionary<long, Queue<CIEPPHHPGIP>> ICFMBLGJCMH = new Dictionary<long, Queue<CIEPPHHPGIP>>();

	private Dictionary<long, Queue<CIEPPHHPGIP>> AJDCPPDNPMF = new Dictionary<long, Queue<CIEPPHHPGIP>>();

	private List<CIEPPHHPGIP> EBPONEGENNN = new List<CIEPPHHPGIP>();

	private long OBMINPEPNLK = 9999999L;

	[CompilerGenerated]
	private CIEPPHHPGIP GHBJCNBFCOD__BackingField;

	private bool EIJHGPFODBJ;

	public CIEPPHHPGIP GLAKPLBCGHD
	{
		[CompilerGenerated]
		get
		{
			return GHBJCNBFCOD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GHBJCNBFCOD__BackingField = value;
		}
	}

	private CIEPPHHPGIP KADIMAMAEFA(GEDOJPFMCMG FEDDJPKOJIM, uint AGFPDPOHBPP)
	{
		Queue<CIEPPHHPGIP> value = null;
		CIEPPHHPGIP cIEPPHHPGIP = null;
		if (!ICFMBLGJCMH.TryGetValue(FEDDJPKOJIM.MCGAGLHLLPG, out value) || value == null || value.Count == 0)
		{
			cIEPPHHPGIP = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BMDDJCLDBHA(OBMINPEPNLK, FEDDJPKOJIM.GPNEDNDNELJ, (int)FEDDJPKOJIM.MCGAGLHLLPG, AGFPDPOHBPP, KLFLCLAAAAC.eBeacon);
			OBMINPEPNLK++;
			return cIEPPHHPGIP;
		}
		cIEPPHHPGIP = value.Dequeue();
		cIEPPHHPGIP.BEPDNMEENHG(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(AGFPDPOHBPP));
		if (FEDDJPKOJIM is HCMEGELGGDA mJCGECFOFLP)
		{
			cIEPPHHPGIP.EKCDPJOJHND(mJCGECFOFLP);
		}
		return cIEPPHHPGIP;
	}

	public void Update()
	{
		foreach (CIEPPHHPGIP item in EBPONEGENNN)
		{
			item.Update();
		}
	}

	public void DOOEMMADFPP(CIEPPHHPGIP IOJPEFJHEJM)
	{
		if (GLAKPLBCGHD == IOJPEFJHEJM)
		{
			return;
		}
		IOJPEFJHEJM.FCHGPGONDMM(KGLHBNLBMMA: false);
		if (EBPONEGENNN.Contains(IOJPEFJHEJM))
		{
			EBPONEGENNN.Remove(IOJPEFJHEJM);
		}
		Queue<CIEPPHHPGIP> value = null;
		if (IOJPEFJHEJM.FEHMKCPJJBN == BDPHFBMEAPE.Premove)
		{
			if (!ICFMBLGJCMH.TryGetValue(IOJPEFJHEJM.MCGAGLHLLPG, out value))
			{
				value = new Queue<CIEPPHHPGIP>();
				ICFMBLGJCMH.Add(IOJPEFJHEJM.MCGAGLHLLPG, value);
			}
		}
		else if (IOJPEFJHEJM.FEHMKCPJJBN == BDPHFBMEAPE.Translate && !AJDCPPDNPMF.TryGetValue(IOJPEFJHEJM.MCGAGLHLLPG, out value))
		{
			value = new Queue<CIEPPHHPGIP>();
			AJDCPPDNPMF.Add(IOJPEFJHEJM.MCGAGLHLLPG, value);
		}
		Animator animator = IOJPEFJHEJM.JEMOHMDKCNI.HFDJAMHIMAA<Animator>();
		if (animator != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.GGMBBFPLMHH(animator);
		}
		if (!value.Contains(IOJPEFJHEJM))
		{
			value.Enqueue(IOJPEFJHEJM);
		}
		if (IOJPEFJHEJM.FEHMKCPJJBN == BDPHFBMEAPE.Translate)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101120u, IOJPEFJHEJM, false);
		}
	}

	public void BMKMIBILAKP(GEDOJPFMCMG FEDDJPKOJIM, NCNLJOAEJGK NHOFIIGBPBN, Vector3 ACCPPFCJFKG)
	{
		if (GLAKPLBCGHD == null)
		{
			GLAKPLBCGHD = KADIMAMAEFA(FEDDJPKOJIM, NHOFIIGBPBN.GPNEDNDNELJ);
			GLAKPLBCGHD.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		else
		{
			if (object.Equals(NHOFIIGBPBN, GLAKPLBCGHD.BHHDFGNPJGE))
			{
				return;
			}
			GLAKPLBCGHD.OHKDNFGBAFH();
			GLAKPLBCGHD = KADIMAMAEFA(FEDDJPKOJIM, NHOFIIGBPBN.GPNEDNDNELJ);
			GLAKPLBCGHD.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101059u, true, GLAKPLBCGHD);
		GLAKPLBCGHD.KJIDEDGHIHD(NHOFIIGBPBN);
		GLAKPLBCGHD.OCPKGKBCACO(ACCPPFCJFKG);
		EBPONEGENNN.Add(GLAKPLBCGHD);
	}

	public void BCFPBHNMAOC()
	{
		if (!EIJHGPFODBJ)
		{
			EIJHGPFODBJ = true;
			PJAFOJCKOAC();
		}
	}

	public void NEBPJGNACPL()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101059u, false, GLAKPLBCGHD);
		GLAKPLBCGHD = null;
		for (int num = EBPONEGENNN.Count - 1; num >= 0; num--)
		{
			DOOEMMADFPP(EBPONEGENNN.get_Item(num));
		}
	}

	public void AGOCBNJKFCJ()
	{
		PJAFOJCKOAC();
	}

	private CIEPPHHPGIP OCDAHNBHJPK(HCMEGELGGDA FEDDJPKOJIM, uint AGFPDPOHBPP)
	{
		Queue<CIEPPHHPGIP> value = null;
		CIEPPHHPGIP cIEPPHHPGIP = null;
		if (!AJDCPPDNPMF.TryGetValue(FEDDJPKOJIM.MCGAGLHLLPG, out value) || value == null || value.Count == 0)
		{
			cIEPPHHPGIP = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BMDDJCLDBHA(OBMINPEPNLK, FEDDJPKOJIM.GPNEDNDNELJ, (int)FEDDJPKOJIM.MCGAGLHLLPG, AGFPDPOHBPP, KLFLCLAAAAC.eTranslate);
			OBMINPEPNLK++;
			return cIEPPHHPGIP;
		}
		cIEPPHHPGIP = value.Dequeue();
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(AGFPDPOHBPP);
		cIEPPHHPGIP.BEPDNMEENHG(nCNLJOAEJGK);
		cIEPPHHPGIP.DIFFLAMCCHH(nCNLJOAEJGK);
		HCMEGELGGDA mJCGECFOFLP;
		if ((mJCGECFOFLP = FEDDJPKOJIM) != null)
		{
			cIEPPHHPGIP.EKCDPJOJHND(mJCGECFOFLP);
		}
		return cIEPPHHPGIP;
	}

	public void LPGHBBNLIFA()
	{
		EIJHGPFODBJ = false;
	}

	private void PJAFOJCKOAC()
	{
		GLAKPLBCGHD = null;
		if (EBPONEGENNN.Count != 0)
		{
			for (int num = EBPONEGENNN.Count - 1; num > -1; num--)
			{
				EBPONEGENNN.get_Item(num).GCOIBHGFMOC();
			}
		}
		EBPONEGENNN.Clear();
		foreach (KeyValuePair<long, Queue<CIEPPHHPGIP>> item in ICFMBLGJCMH)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (CIEPPHHPGIP item2 in item.Value)
			{
				item2.GCOIBHGFMOC();
			}
		}
		ICFMBLGJCMH.Clear();
		foreach (KeyValuePair<long, Queue<CIEPPHHPGIP>> item3 in AJDCPPDNPMF)
		{
			if (item3.Value == null)
			{
				continue;
			}
			foreach (CIEPPHHPGIP item4 in item3.Value)
			{
				item4.GCOIBHGFMOC();
			}
		}
		AJDCPPDNPMF.Clear();
	}

	public void DNPHAIBEIIB()
	{
		for (int num = EBPONEGENNN.Count - 1; num >= 0; num--)
		{
			CIEPPHHPGIP cIEPPHHPGIP = EBPONEGENNN.get_Item(num);
			if (cIEPPHHPGIP.FEHMKCPJJBN == BDPHFBMEAPE.Translate)
			{
				CIEPPHHPGIP sender = EBPONEGENNN.get_Item(num);
				Singleton<MessageSystemEx>.Instance.SendMessage(101120u, sender, false);
				DOOEMMADFPP(cIEPPHHPGIP);
				Singleton<BACPBJAAMDE>.Instance.DOKHDKMDEAB(cIEPPHHPGIP.BHHDFGNPJGE.GPNEDNDNELJ);
			}
		}
	}

	public CIEPPHHPGIP IPBCFMEGKFP(HCMEGELGGDA FEDDJPKOJIM, NCNLJOAEJGK NHOFIIGBPBN, Vector3 ACCPPFCJFKG)
	{
		CIEPPHHPGIP cIEPPHHPGIP = OCDAHNBHJPK(FEDDJPKOJIM, NHOFIIGBPBN.GPNEDNDNELJ);
		cIEPPHHPGIP.FCHGPGONDMM(KGLHBNLBMMA: true);
		cIEPPHHPGIP.JHPBKCFMKMF(BDPHFBMEAPE.Translate);
		cIEPPHHPGIP.NBFJAKOOHBL(Color.red);
		cIEPPHHPGIP.OCPKGKBCACO(ACCPPFCJFKG);
		EBPONEGENNN.Add(cIEPPHHPGIP);
		Singleton<MessageSystemEx>.Instance.SendMessage(101120u, cIEPPHHPGIP, true);
		return cIEPPHHPGIP;
	}
}
