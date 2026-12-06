using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class BBFGJIIADLF : Singleton<BBFGJIIADLF>
{
	private Dictionary<BEJMBFAHACM, Dictionary<string, Object>> GEBFEBABHGI = new Dictionary<BEJMBFAHACM, Dictionary<string, Object>>();

	private Dictionary<uint, List<string>> EAKPKKENBNG = new Dictionary<uint, List<string>>();

	private List<uint> PIDILOLMFKA = new List<uint>();

	private List<uint> MBJACHPKKHP = new List<uint>();

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<BEJMBFAHACM, Dictionary<string, Object>> item in GEBFEBABHGI)
		{
			BDGPJLGNGPG(item.Key, JAFJDFKPBJH: false);
		}
		GEBFEBABHGI.Clear();
		EAKPKKENBNG.Clear();
		PIDILOLMFKA.Clear();
		MBJACHPKKHP.Clear();
	}

	public void BDGPJLGNGPG(BEJMBFAHACM PAPJDGEPNMB, bool JAFJDFKPBJH = true)
	{
		if (!GEBFEBABHGI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return;
		}
		foreach (Object value2 in value.Values)
		{
			if (value2 != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value2);
			}
		}
		if (JAFJDFKPBJH)
		{
			GEBFEBABHGI.Remove(PAPJDGEPNMB);
		}
		if (PAPJDGEPNMB == BEJMBFAHACM.Barrack)
		{
			EAKPKKENBNG.Clear();
		}
	}

	public void OMIJNGJADDG(string CLPIBAHMDDP, BEJMBFAHACM PAPJDGEPNMB)
	{
		if (GEBFEBABHGI.TryGetValue(PAPJDGEPNMB, out var value) && value.TryGetValue(CLPIBAHMDDP, out var value2) && value2 != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value2);
			value.Remove(CLPIBAHMDDP);
		}
	}

	private void IDJLLAONGIH(string PEEPMPDOIEH, BEJMBFAHACM PAPJDGEPNMB, IJALKGEAAJM IMCGBHIPOIO)
	{
		if (!string.IsNullOrEmpty(PEEPMPDOIEH))
		{
			if (!GEBFEBABHGI.TryGetValue(PAPJDGEPNMB, out var value))
			{
				value = new Dictionary<string, Object>();
				GEBFEBABHGI.Add(PAPJDGEPNMB, value);
			}
			else if (value.ContainsKey(PEEPMPDOIEH))
			{
				return;
			}
			GMJFKMCHAIH lCHDHKPOFMB = new GMJFKMCHAIH
			{
				PEEPMPDOIEH = PEEPMPDOIEH,
				PAPJDGEPNMB = PAPJDGEPNMB
			};
			value.Add(PEEPMPDOIEH, null);
			switch (IMCGBHIPOIO)
			{
			case IJALKGEAAJM.Character:
				Singleton<JIHMNDGPNMF>.Instance.KDCMMAIAAKP(PEEPMPDOIEH, OGELGHBDDGK, lCHDHKPOFMB);
				break;
			case IJALKGEAAJM.Weapon:
				Singleton<JIHMNDGPNMF>.Instance.INNDJOJIBMC(PEEPMPDOIEH, OGELGHBDDGK, lCHDHKPOFMB);
				break;
			case IJALKGEAAJM.Effect:
				Singleton<JIHMNDGPNMF>.Instance.NFBFCDMMJBO(PEEPMPDOIEH, OGELGHBDDGK, lCHDHKPOFMB);
				break;
			case IJALKGEAAJM.AnimationClip:
				Singleton<JIHMNDGPNMF>.Instance.PGOJGKJKKLL(PEEPMPDOIEH, OGELGHBDDGK, lCHDHKPOFMB);
				break;
			}
		}
	}

	private void DIANELCEEAG(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK == null || EAKPKKENBNG.ContainsKey(HFFBNOLPGEK.OMPKIALFHKL))
		{
			return;
		}
		List<string> list = new List<string>();
		EAKPKKENBNG.Add(HFFBNOLPGEK.OMPKIALFHKL, list);
		HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(HFFBNOLPGEK.OMPKIALFHKL);
		if (hBNAENDIDKG != null)
		{
			MPLHKGBFPKE(hBNAENDIDKG.OIHEGFCFBPG, BEJMBFAHACM.Barrack);
			list.Add(hBNAENDIDKG.OIHEGFCFBPG);
			RepeatedField<uint> repeatedField = HFFBNOLPGEK.KHPNDKKKENF.AIDMFFPFLEH;
			for (int i = 0; i < repeatedField.Length; i++)
			{
				BDFHLHEJMNG dataById = LKPKEOCIFAI.NCAKCIHMPKG.GetDataById(repeatedField[i]);
				if (dataById != null)
				{
					LNEPCFAEHEC(dataById.FGKOPCBALLI, BEJMBFAHACM.Barrack);
					list.Add(dataById.FGKOPCBALLI);
				}
			}
			_ = HFFBNOLPGEK.KHPNDKKKENF.KDOFGHLOOCC + "01";
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HFFBNOLPGEK.BOHJCMEPBHO);
			if (dataById2 == null)
			{
				return;
			}
			LHADPNKPPBN dataById3 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById2.DHHOFLAJEIH);
			if (HFFBNOLPGEK.AEHJFOBNOHA())
			{
				_ = dataById3.HKKHJJNADCI;
			}
			else if (HFFBNOLPGEK.GKPPPLJANMI())
			{
				_ = dataById3.HBGMBMIGKIO;
			}
			else
			{
				_ = dataById3.LAOKHEIKIHM;
			}
			string text = string.Format("{0}/c_{0}_BarrackEntrance_Normal", dataById2.KLDKNABOGDF);
			string text2 = string.Format("{0}/c_{0}_BarrackIdle", dataById2.HACANAMJBIG);
			PGOJGKJKKLL(text);
			PGOJGKJKKLL(text2);
			list.Add(text);
			list.Add(text2);
		}
		if (HFFBNOLPGEK.GOOJKACKHMK != null)
		{
			string text3 = HFFBNOLPGEK.GOOJKACKHMK.ADKHNIMFJMC();
			HHOCBOKCDBE(text3, BEJMBFAHACM.Barrack);
			list.Add(text3);
		}
	}

	public void HHOCBOKCDBE(string NAGFLLICFPB, BEJMBFAHACM PAPJDGEPNMB)
	{
		IDJLLAONGIH(NAGFLLICFPB, PAPJDGEPNMB, IJALKGEAAJM.Weapon);
	}

	public void LNEPCFAEHEC(string PMJNOBKECCA, BEJMBFAHACM PAPJDGEPNMB)
	{
		IDJLLAONGIH(PMJNOBKECCA, PAPJDGEPNMB, IJALKGEAAJM.Effect);
	}

	public void PGOJGKJKKLL(string PEEPMPDOIEH)
	{
		IDJLLAONGIH(PEEPMPDOIEH, BEJMBFAHACM.Barrack, IJALKGEAAJM.AnimationClip);
	}

	private void OGELGHBDDGK(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			GMJFKMCHAIH obj = LCHDHKPOFMB as GMJFKMCHAIH;
			string pEEPMPDOIEH = obj.PEEPMPDOIEH;
			BEJMBFAHACM pAPJDGEPNMB = obj.PAPJDGEPNMB;
			if (GEBFEBABHGI.TryGetValue(pAPJDGEPNMB, out var value) && value.ContainsKey(pEEPMPDOIEH))
			{
				value.set_Item(pEEPMPDOIEH, BPNAMLNEDMJ);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
	}

	public void LBKFGAEBHME(EOICOPLMKAL KJFAMHBNHNH)
	{
		if (KJFAMHBNHNH == null)
		{
			return;
		}
		PIDILOLMFKA.Clear();
		MBJACHPKKHP.Clear();
		PIDILOLMFKA.Add(KJFAMHBNHNH.OMPKIALFHKL);
		if (!EAKPKKENBNG.ContainsKey(KJFAMHBNHNH.OMPKIALFHKL))
		{
			DIANELCEEAG(KJFAMHBNHNH);
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DFGCLCEBKAC(KJFAMHBNHNH.OMPKIALFHKL, GNNMPHMIFFF: false);
		if (eOICOPLMKAL != null)
		{
			PIDILOLMFKA.Add(eOICOPLMKAL.OMPKIALFHKL);
			if (!EAKPKKENBNG.ContainsKey(eOICOPLMKAL.OMPKIALFHKL))
			{
				DIANELCEEAG(eOICOPLMKAL);
			}
		}
		EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.DFGCLCEBKAC(KJFAMHBNHNH.OMPKIALFHKL);
		if (eOICOPLMKAL2 != null)
		{
			PIDILOLMFKA.Add(eOICOPLMKAL2.OMPKIALFHKL);
			if (!EAKPKKENBNG.ContainsKey(eOICOPLMKAL2.OMPKIALFHKL))
			{
				DIANELCEEAG(eOICOPLMKAL2);
			}
		}
		foreach (uint key in EAKPKKENBNG.Keys)
		{
			if (PIDILOLMFKA.Contains(key) || !EAKPKKENBNG.TryGetValue(key, out var value))
			{
				continue;
			}
			foreach (string item in value)
			{
				OMIJNGJADDG(item, BEJMBFAHACM.Barrack);
			}
			MBJACHPKKHP.Add(key);
		}
		foreach (uint item2 in MBJACHPKKHP)
		{
			EAKPKKENBNG.Remove(item2);
		}
	}

	public void MPLHKGBFPKE(string OOKGNBFPDCP, BEJMBFAHACM PAPJDGEPNMB)
	{
		IDJLLAONGIH(OOKGNBFPDCP, PAPJDGEPNMB, IJALKGEAAJM.Character);
	}
}
