using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class HCMPGNPAIFP
{
	private class GEAPPEKONDB
	{
		private GameObject CLBMIMOJANI;

		private List<GEDOJPFMCMG> JCFIPMHANFN = new List<GEDOJPFMCMG>();

		private NCNLJOAEJGK LDOEBMPJPHG;

		public void ENAKHJKHBLB(GEDOJPFMCMG IOJPEFJHEJM, bool EMPDMOGNHBG = true)
		{
			if (!JCFIPMHANFN.Contains(IOJPEFJHEJM))
			{
				JCFIPMHANFN.Add(IOJPEFJHEJM);
			}
			if (EMPDMOGNHBG)
			{
				MKCJJLNHIGG();
			}
		}

		public void FGFLBLOGMKG(GEDOJPFMCMG IOJPEFJHEJM, bool EMPDMOGNHBG = true)
		{
			if (JCFIPMHANFN.Contains(IOJPEFJHEJM))
			{
				JCFIPMHANFN.Remove(IOJPEFJHEJM);
			}
			if (EMPDMOGNHBG)
			{
				MKCJJLNHIGG();
			}
		}

		private void NJOICDJDPAO()
		{
			MCKPPIFHLGM mCKPPIFHLGM = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM;
			if (mCKPPIFHLGM != null && LDOEBMPJPHG != null)
			{
				long nCBFACLCOGC = mCKPPIFHLGM.LFKIFOKMGKK(LDOEBMPJPHG.GPNEDNDNELJ);
				IPCDJEOIKLI iPCDJEOIKLI = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.GIBOGLIBHNJ.BNDHOGCGPEB(nCBFACLCOGC);
				if (iPCDJEOIKLI != null && iPCDJEOIKLI.AEMIODFJKKJ != null && iPCDJEOIKLI.AEMIODFJKKJ.CLMHKIKNFKA && iPCDJEOIKLI is GNAAAIAHIPG)
				{
					Vector3 position = CLBMIMOJANI.transform.position;
					position.y += 0.1f;
					CLBMIMOJANI.transform.position = position;
				}
			}
		}

		private void MKCJJLNHIGG()
		{
			bool active = JCFIPMHANFN != null && JCFIPMHANFN.Count > 0;
			CLBMIMOJANI?.SetActive(active);
		}

		public GEAPPEKONDB(string OBPFFNOFNIO, NCNLJOAEJGK AHPBDLGGLLM)
		{
			Object obj = Singleton<JIHMNDGPNMF>.Instance.HLPDICOGDCG(OBPFFNOFNIO);
			if (obj != null)
			{
				CLBMIMOJANI = Object.Instantiate(obj) as GameObject;
				if (CLBMIMOJANI != null)
				{
					CLBMIMOJANI.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
				}
			}
			LDOEBMPJPHG = AHPBDLGGLLM;
			CLBMIMOJANI.SetActive(value: true);
			if (LDOEBMPJPHG != null)
			{
				Vector3 zero = Vector3.zero;
				zero.y = 0.05f;
				CLBMIMOJANI.transform.position = LDOEBMPJPHG.DNDDFBCEICN + zero;
			}
			NJOICDJDPAO();
		}

		public void MDNBIIAEJED(bool JMIBAFKJDJF)
		{
			CLBMIMOJANI?.SetActive(JMIBAFKJDJF);
		}

		public void GCOIBHGFMOC()
		{
			JCFIPMHANFN?.Clear();
			JCFIPMHANFN = null;
			if (CLBMIMOJANI != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CLBMIMOJANI);
				CLBMIMOJANI = null;
			}
		}
	}

	private NCNLJOAEJGK MFLDJBIDJIF;

	private Dictionary<string, GEAPPEKONDB> ACKGIINFJDI = new Dictionary<string, GEAPPEKONDB>();

	public void GCOIBHGFMOC()
	{
		if (ACKGIINFJDI != null)
		{
			foreach (KeyValuePair<string, GEAPPEKONDB> item in ACKGIINFJDI)
			{
				item.Value?.GCOIBHGFMOC();
			}
		}
		ACKGIINFJDI = null;
	}

	public void FFGCDNAKHJI(NCNLJOAEJGK AHPBDLGGLLM, GEDOJPFMCMG IOJPEFJHEJM, bool EMPDMOGNHBG = true)
	{
		MFLDJBIDJIF = AHPBDLGGLLM;
		foreach (KeyValuePair<string, GEAPPEKONDB> item in ACKGIINFJDI)
		{
			item.Value.FGFLBLOGMKG(IOJPEFJHEJM, EMPDMOGNHBG);
		}
	}

	public void KPCBIGPMEIM(NCNLJOAEJGK AHPBDLGGLLM, string OBPFFNOFNIO, GEDOJPFMCMG IOJPEFJHEJM, bool EMPDMOGNHBG = true)
	{
		MFLDJBIDJIF = AHPBDLGGLLM;
		if (!ACKGIINFJDI.TryGetValue(OBPFFNOFNIO, out var value))
		{
			value = new GEAPPEKONDB(OBPFFNOFNIO, AHPBDLGGLLM);
			ACKGIINFJDI.set_Item(OBPFFNOFNIO, value);
		}
		value?.ENAKHJKHBLB(IOJPEFJHEJM, EMPDMOGNHBG);
	}

	public void MDNBIIAEJED(string OBPFFNOFNIO, bool JMIBAFKJDJF)
	{
		if (ACKGIINFJDI.TryGetValue(OBPFFNOFNIO, out var value))
		{
			value.MDNBIIAEJED(JMIBAFKJDJF);
		}
	}

	public void OLHFJCKFJBL(NCNLJOAEJGK AHPBDLGGLLM, string OBPFFNOFNIO, GEDOJPFMCMG IOJPEFJHEJM, bool EMPDMOGNHBG = true)
	{
		MFLDJBIDJIF = AHPBDLGGLLM;
		if (ACKGIINFJDI.TryGetValue(OBPFFNOFNIO, out var value))
		{
			value.FGFLBLOGMKG(IOJPEFJHEJM, EMPDMOGNHBG);
		}
	}
}
