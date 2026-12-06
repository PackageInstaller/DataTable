using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class APJIDFBGOHG : Singleton<APJIDFBGOHG>
{
	private Dictionary<int, Dictionary<uint, OJKLJBHFLLF>> ENJBHIMCLOE = new Dictionary<int, Dictionary<uint, OJKLJBHFLLF>>();

	private bool LKFJJLDMJGB;

	private Dictionary<int, bool> BDFENEIFABH = new Dictionary<int, bool>();

	public bool DPABLABMEJF
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public OJKLJBHFLLF DLAJGCFLCAK(uint IHCHOJFOAAJ, bool NOFFPLPFIDD = true)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null && ENJBHIMCLOE.TryGetValue(dataById.PAPJDGEPNMB, out var value) && value.TryGetValue(dataById.IHCHOJFOAAJ, out var value2))
		{
			return value2;
		}
		if (NOFFPLPFIDD)
		{
			return new OJKLJBHFLLF(IHCHOJFOAAJ);
		}
		return null;
	}

	public void GPAILKBFPNF(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(IHCHOJFOAAJ);
		if (ENJBHIMCLOE.ContainsKey(dataById.PAPJDGEPNMB) && ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).ContainsKey(dataById.IHCHOJFOAAJ))
		{
			JJKNCOLEFOO(-1000001);
			return;
		}
		HIEJOFOICAI hIEJOFOICAI = new HIEJOFOICAI();
		hIEJOFOICAI.GICFPAGICGE = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hIEJOFOICAI, JJKNCOLEFOO);
	}

	public void JMNIDONIJMN(BNJJPIHDBEO HBPIDIGCCAA)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HBPIDIGCCAA.GICFPAGICGE);
		if (dataById == null)
		{
			return;
		}
		if (ENJBHIMCLOE.ContainsKey(dataById.PAPJDGEPNMB))
		{
			if (ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).ContainsKey(dataById.IHCHOJFOAAJ))
			{
				ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).get_Item(dataById.IHCHOJFOAAJ).LLKHDFECHCA(HBPIDIGCCAA);
				return;
			}
			OJKLJBHFLLF value = new OJKLJBHFLLF(HBPIDIGCCAA);
			ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).Add(dataById.IHCHOJFOAAJ, value);
		}
		else
		{
			ENJBHIMCLOE.Add(dataById.PAPJDGEPNMB, new Dictionary<uint, OJKLJBHFLLF>());
			OJKLJBHFLLF value2 = new OJKLJBHFLLF(HBPIDIGCCAA);
			ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).Add(dataById.IHCHOJFOAAJ, value2);
		}
	}

	public void EPFKEMMFLII(IPJEBGDPLAL PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null, bool JCNILDGBKBO = false)
	{
		if (ENJBHIMCLOE.ContainsKey((int)PAPJDGEPNMB) && !JCNILDGBKBO)
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			return;
		}
		HIEJOFOICAI hIEJOFOICAI = new HIEJOFOICAI();
		hIEJOFOICAI.NLCEOGLCJCH = (int)PAPJDGEPNMB;
		if (BDFENEIFABH.ContainsKey((int)PAPJDGEPNMB))
		{
			BDFENEIFABH.set_Item((int)PAPJDGEPNMB, true);
		}
		else
		{
			BDFENEIFABH.Add((int)PAPJDGEPNMB, value: true);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hIEJOFOICAI, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		LPODCIIGHID.LAJFHCIHOJL<IDHJFLBNHIB>(AFKDMDMGOAJ.MsgScStageRecord, IPIHPBBBMDG);
		LPODCIIGHID.LAJFHCIHOJL<CNNAKDFHINB>(AFKDMDMGOAJ.MsgScStageRecordUpdate, DKDCCKFJNMM);
		LPODCIIGHID.LAJFHCIHOJL<HOFPFBLICCB>(AFKDMDMGOAJ.MsgScStageResultConfirm, OMMMBOBBDIF);
		LPODCIIGHID.LAJFHCIHOJL<NFGJFNGLNEI>(AFKDMDMGOAJ.MsgScStageRecordUpdateBatch, ACKNHLFKJKG);
	}

	public void HIEEPMPIBJD()
	{
		ENJBHIMCLOE.Clear();
	}

	private void OMMMBOBBDIF(HOFPFBLICCB FJIJPJEHALB)
	{
	}

	public void APKLJBPCBPD(uint PAPNJOHELJJ, bool KPCPKGBJDLD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ECKENPEPLMA eCKENPEPLMA = new ECKENPEPLMA();
		eCKENPEPLMA.GICFPAGICGE = PAPNJOHELJJ;
		eCKENPEPLMA.AFIECEDOFGO = KPCPKGBJDLD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eCKENPEPLMA, JJKNCOLEFOO);
	}

	public void DACBMJGCAPK()
	{
		LPODCIIGHID.GGBAEPMBPOH<IDHJFLBNHIB>(AFKDMDMGOAJ.MsgScStageRecord, IPIHPBBBMDG);
		LPODCIIGHID.GGBAEPMBPOH<CNNAKDFHINB>(AFKDMDMGOAJ.MsgScStageRecordUpdate, DKDCCKFJNMM);
		LPODCIIGHID.GGBAEPMBPOH<HOFPFBLICCB>(AFKDMDMGOAJ.MsgScStageResultConfirm, OMMMBOBBDIF);
		LPODCIIGHID.GGBAEPMBPOH<NFGJFNGLNEI>(AFKDMDMGOAJ.MsgScStageRecordUpdateBatch, ACKNHLFKJKG);
	}

	public bool NEAMEHPCFOI(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return false;
		}
		if (!ENJBHIMCLOE.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			return false;
		}
		return value.ContainsKey(PAPNJOHELJJ);
	}

	public bool CEHCLHKJDBE(int GIANBBJADPH)
	{
		if (BDFENEIFABH.ContainsKey(GIANBBJADPH))
		{
			return BDFENEIFABH.get_Item(GIANBBJADPH);
		}
		return false;
	}

	public List<OJKLJBHFLLF> MKICECEDECF(int PAPJDGEPNMB)
	{
		if (ENJBHIMCLOE.ContainsKey(PAPJDGEPNMB))
		{
			return new List<OJKLJBHFLLF>(ENJBHIMCLOE.get_Item(PAPJDGEPNMB).Values);
		}
		return null;
	}

	private void IPIHPBBBMDG(IDHJFLBNHIB HBPIDIGCCAA)
	{
		foreach (BNJJPIHDBEO value in HBPIDIGCCAA.NMDEIGADJOP.Values)
		{
			JMNIDONIJMN(value);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1174u, HBPIDIGCCAA.NMDEIGADJOP.Values);
		Singleton<MessageSystemEx>.Instance.SendMessage(CDFFBNJNBBC.OnRecordDataUpdate, null, null);
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
	}

	private void ACKNHLFKJKG(NFGJFNGLNEI DCAPJGFNDFA)
	{
		RepeatedField<BNJJPIHDBEO> repeatedField = DCAPJGFNDFA.CFAGEAGKLIM;
		foreach (BNJJPIHDBEO item in repeatedField)
		{
			JMNIDONIJMN(item);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1174u, repeatedField);
	}

	public bool MPJEKKKHKAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void DKDCCKFJNMM(CNNAKDFHINB FJIJPJEHALB)
	{
		if (ENJBHIMCLOE.ContainsKey(FJIJPJEHALB.NLCEOGLCJCH))
		{
			if (ENJBHIMCLOE.get_Item(FJIJPJEHALB.NLCEOGLCJCH).ContainsKey(FJIJPJEHALB.CFAGEAGKLIM.GICFPAGICGE))
			{
				ENJBHIMCLOE.get_Item(FJIJPJEHALB.NLCEOGLCJCH).get_Item(FJIJPJEHALB.CFAGEAGKLIM.GICFPAGICGE).LLKHDFECHCA(FJIJPJEHALB.CFAGEAGKLIM);
			}
			else
			{
				OJKLJBHFLLF value = new OJKLJBHFLLF(FJIJPJEHALB.CFAGEAGKLIM);
				ENJBHIMCLOE.get_Item(FJIJPJEHALB.NLCEOGLCJCH).Add(FJIJPJEHALB.CFAGEAGKLIM.GICFPAGICGE, value);
			}
		}
		else
		{
			ENJBHIMCLOE.Add(FJIJPJEHALB.NLCEOGLCJCH, new Dictionary<uint, OJKLJBHFLLF>());
			OJKLJBHFLLF value2 = new OJKLJBHFLLF(FJIJPJEHALB.CFAGEAGKLIM);
			ENJBHIMCLOE.get_Item(FJIJPJEHALB.NLCEOGLCJCH).Add(FJIJPJEHALB.CFAGEAGKLIM.GICFPAGICGE, value2);
		}
		if (FJIJPJEHALB.NLCEOGLCJCH == 11 && FJIJPJEHALB.CFAGEAGKLIM.KIEHGFOFOCH > 0 && LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(FJIJPJEHALB.CFAGEAGKLIM.GICFPAGICGE).OECMNJCCHKC == 3)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
		}
		if (FJIJPJEHALB.NLCEOGLCJCH == 11 && FJIJPJEHALB.CFAGEAGKLIM.KJGHMKPGLCE != 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "ChapterReward");
		}
		if (FJIJPJEHALB.NLCEOGLCJCH == 26 && FJIJPJEHALB.CFAGEAGKLIM.KIEHGFOFOCH > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "ChapterReward");
		}
		if (FJIJPJEHALB.CFAGEAGKLIM != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1175u, FJIJPJEHALB.CFAGEAGKLIM);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1147u, "ChapterReward");
		Singleton<JPNCPBHPNLA>.Instance.LCJFACMOJJA();
	}

	public List<uint> KBCFFJFFLJK(int PAPJDGEPNMB)
	{
		List<uint> list = new List<uint>();
		if (ENJBHIMCLOE.ContainsKey(PAPJDGEPNMB))
		{
			foreach (OJKLJBHFLLF value in ENJBHIMCLOE.get_Item(PAPJDGEPNMB).Values)
			{
				list.Add(value.PAPNJOHELJJ);
			}
		}
		return list;
	}

	public bool INDIOCIMEJN(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return false;
		}
		if (!ENJBHIMCLOE.TryGetValue(dataById.PAPJDGEPNMB, out var value))
		{
			return false;
		}
		if (value.TryGetValue(PAPNJOHELJJ, out var value2))
		{
			return value2.MOHBOENLPKG;
		}
		return false;
	}

	public void JMNIDONIJMN(OJKLJBHFLLF HBPIDIGCCAA)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HBPIDIGCCAA.PAPNJOHELJJ);
		if (ENJBHIMCLOE.ContainsKey(dataById.PAPJDGEPNMB))
		{
			if (ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).ContainsKey(dataById.IHCHOJFOAAJ))
			{
				ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).get_Item(dataById.IHCHOJFOAAJ).LLKHDFECHCA(HBPIDIGCCAA.MEFJMGAHFDG);
			}
			else
			{
				ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).Add(dataById.IHCHOJFOAAJ, HBPIDIGCCAA);
			}
		}
		else
		{
			ENJBHIMCLOE.Add(dataById.PAPJDGEPNMB, new Dictionary<uint, OJKLJBHFLLF>());
			ENJBHIMCLOE.get_Item(dataById.PAPJDGEPNMB).Add(dataById.IHCHOJFOAAJ, HBPIDIGCCAA);
		}
	}

	public bool DEBDBCBOPLA(int FHHHHHIMABG, uint PAPNJOHELJJ)
	{
		LKFJJLDMJGB = false;
		if (ENJBHIMCLOE.TryGetValue(FHHHHHIMABG, out var value))
		{
			LKFJJLDMJGB = value.ContainsKey(PAPNJOHELJJ);
		}
		return LKFJJLDMJGB;
	}

	public void OLPEAANMEOB()
	{
		LKFJJLDMJGB = true;
	}
}
