using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class LMKIDGKIIJK : Singleton<LMKIDGKIIJK>
{
	public class NLBFBLBNICM
	{
		public uint PHFCPKNENHD;

		public uint BMEIDPOBFAE;

		public NLBFBLBNICM()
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
	}

	public class GIMPBLEILCE
	{
		public uint LMCKFHOGJDO;

		public List<NLBFBLBNICM> DMBKKKNJHJG = new List<NLBFBLBNICM>();

		public uint PFINJNBFBFG;
	}

	public uint LMCKFHOGJDO = 1u;

	public uint JKOFKNOABDG = 40u;

	public uint DEBEOJOJCBJ = 18u;

	private int GBCPOHOGCBP;

	private List<GIMPBLEILCE> CAHJFFPMHKE = new List<GIMPBLEILCE>();

	public List<GIMPBLEILCE> MAAMFKBJMNO = new List<GIMPBLEILCE>();

	private Dictionary<int, uint> MBFGKALLLLP = new Dictionary<int, uint>();

	private void JEHADEPBBCI(GFNKNGFEAIL CBJNHMPKKCN)
	{
		CAHJFFPMHKE.Clear();
		foreach (MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC item in CBJNHMPKKCN.CPBCCELOMJJ)
		{
			GIMPBLEILCE gIMPBLEILCE = new GIMPBLEILCE();
			gIMPBLEILCE.LMCKFHOGJDO = item.LMCKFHOGJDO;
			gIMPBLEILCE.PFINJNBFBFG = item.PFINJNBFBFG;
			gIMPBLEILCE.DMBKKKNJHJG.Clear();
			foreach (MIKPAJLPGAL.NHBMOLLDOMK.PAFGOMEODLO item2 in item.DMBKKKNJHJG)
			{
				NLBFBLBNICM nLBFBLBNICM = new NLBFBLBNICM();
				nLBFBLBNICM.PHFCPKNENHD = item2.PHFCPKNENHD;
				nLBFBLBNICM.BMEIDPOBFAE = item2.BMEIDPOBFAE;
				gIMPBLEILCE.DMBKKKNJHJG.Add(nLBFBLBNICM);
			}
			CAHJFFPMHKE.Add(gIMPBLEILCE);
			LMCKFHOGJDO = gIMPBLEILCE.LMCKFHOGJDO;
		}
	}

	public void DGGPAJPINCL(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GIDEDBIOMNA dKMPBDOFJNA = new GIDEDBIOMNA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int NMJCGKEIJAF()
	{
		return GBCPOHOGCBP;
	}

	public int KEMCBHIADKE(uint EMOAEIIAJCD)
	{
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(EMOAEIIAJCD);
		if (dataById == null)
		{
			return (int)JKOFKNOABDG;
		}
		int num = 0;
		for (int i = 0; i < dataById.LNACJKKBFCK.Count; i++)
		{
			NMBNLIDCPBE dataById2 = LKPKEOCIFAI.OBJIMDGIGKH.GetDataById(dataById.LNACJKKBFCK[i]);
			int num2 = 0;
			for (int j = 0; j < dataById2.OBADNIKPGMD.Count; j++)
			{
				MBDIDLLOBNH dataById3 = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(dataById2.OBADNIKPGMD[j]);
				if (num2 < dataById3.CBLHHMLLKCE)
				{
					num2 = (int)dataById3.CBLHHMLLKCE;
				}
			}
			num += num2;
		}
		return num;
	}

	private void KLAPKMBDGEO(IGNJIBPJAAF CBJNHMPKKCN)
	{
		foreach (GIMPBLEILCE item in CAHJFFPMHKE)
		{
			if (item.LMCKFHOGJDO != CBJNHMPKKCN.LMCKFHOGJDO)
			{
				continue;
			}
			bool flag = false;
			foreach (NLBFBLBNICM item2 in item.DMBKKKNJHJG)
			{
				uint num = CBJNHMPKKCN.GNFCOGGNDKE.PHFCPKNENHD;
				if (item2.PHFCPKNENHD == num)
				{
					item2.BMEIDPOBFAE = CBJNHMPKKCN.GNFCOGGNDKE.BMEIDPOBFAE;
					flag = true;
				}
			}
			if (!flag)
			{
				NLBFBLBNICM nLBFBLBNICM = new NLBFBLBNICM();
				nLBFBLBNICM.PHFCPKNENHD = CBJNHMPKKCN.GNFCOGGNDKE.PHFCPKNENHD;
				nLBFBLBNICM.BMEIDPOBFAE = CBJNHMPKKCN.GNFCOGGNDKE.BMEIDPOBFAE;
				item.DMBKKKNJHJG.Add(nLBFBLBNICM);
			}
		}
	}

	public void CDBMFLNGDCK(int GBNDHJNMCMF)
	{
		GBCPOHOGCBP = GBNDHJNMCMF;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GFNKNGFEAIL>(AFKDMDMGOAJ.MsgScSimCombatMythicHardInfo, JEHADEPBBCI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IGNJIBPJAAF>(AFKDMDMGOAJ.MsgScSimCombatMythicHardUpdate, KLAPKMBDGEO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NLJPNEBGLJL>(AFKDMDMGOAJ.MsgScSimCombatMythicHardHistory, NCLENHAHLLM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HAOKKCHFLJP>(AFKDMDMGOAJ.MsgScSimCombatMythicHardWeeklyRefresh, HDKECLPFJMK);
	}

	public uint MPPHKMCJMAF(uint EMOAEIIAJCD)
	{
		foreach (GIMPBLEILCE item in CAHJFFPMHKE)
		{
			foreach (NLBFBLBNICM item2 in item.DMBKKKNJHJG)
			{
				if (item2.PHFCPKNENHD == EMOAEIIAJCD)
				{
					return item2.BMEIDPOBFAE;
				}
			}
		}
		return 0u;
	}

	public uint HBMKKOPEIJP()
	{
		for (int i = 0; i < CAHJFFPMHKE.Count; i++)
		{
			uint lMCKFHOGJDO = CAHJFFPMHKE.get_Item(i).LMCKFHOGJDO;
			if (CMNAKKAGEJG(lMCKFHOGJDO) == 0)
			{
				return lMCKFHOGJDO;
			}
		}
		return 0u;
	}

	public bool AKKGCIHLJPM(uint EMOAEIIAJCD, Dictionary<int, uint> OENLKIHIJPB)
	{
		string key = EPEGLGICADH(EMOAEIIAJCD);
		string text = "";
		foreach (KeyValuePair<int, uint> item in OENLKIHIJPB)
		{
			if (item.Value != 0)
			{
				text = ((!string.IsNullOrEmpty(text)) ? (text + "," + item.Key + ":" + item.Value) : (text + item.Key + ":" + item.Value));
			}
		}
		PlayerPrefs.SetString(key, text);
		return true;
	}

	public string GKAKKFBHHDO()
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OPCKGEOCIDD(), ignoreEmpty: true);
		if (dataById != null)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(560001), NJLJGIPKOMP.DPNHHMCGAOC(dataById.DPNEGCDHJHI));
		}
		return "";
	}

	public void HIEEPMPIBJD()
	{
		CAHJFFPMHKE?.Clear();
		MAAMFKBJMNO?.Clear();
		GBCPOHOGCBP = 0;
	}

	public uint CLAMAMILAMP()
	{
		uint num = 0u;
		foreach (GIMPBLEILCE item in CAHJFFPMHKE)
		{
			if (item.LMCKFHOGJDO != HBMKKOPEIJP())
			{
				continue;
			}
			foreach (NLBFBLBNICM item2 in item.DMBKKKNJHJG)
			{
				num += item2.BMEIDPOBFAE;
			}
		}
		return num;
	}

	public bool GKEMKIKHKPO(uint OAENJCJJELG)
	{
		return PlayerPrefs.GetInt(GBOFGHFHDDL(), 0) == (int)OAENJCJJELG;
	}

	private void NCLENHAHLLM(NLJPNEBGLJL CBJNHMPKKCN)
	{
		MAAMFKBJMNO.Clear();
		foreach (MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC item in CBJNHMPKKCN.OAEKDPPHBAH)
		{
			GIMPBLEILCE gIMPBLEILCE = new GIMPBLEILCE();
			gIMPBLEILCE.LMCKFHOGJDO = item.LMCKFHOGJDO;
			gIMPBLEILCE.PFINJNBFBFG = item.PFINJNBFBFG;
			gIMPBLEILCE.DMBKKKNJHJG.Clear();
			foreach (MIKPAJLPGAL.NHBMOLLDOMK.PAFGOMEODLO item2 in item.DMBKKKNJHJG)
			{
				NLBFBLBNICM nLBFBLBNICM = new NLBFBLBNICM();
				nLBFBLBNICM.PHFCPKNENHD = item2.PHFCPKNENHD;
				nLBFBLBNICM.BMEIDPOBFAE = item2.BMEIDPOBFAE;
				gIMPBLEILCE.DMBKKKNJHJG.Add(nLBFBLBNICM);
			}
			MAAMFKBJMNO.Add(gIMPBLEILCE);
			LMCKFHOGJDO = gIMPBLEILCE.LMCKFHOGJDO;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1858u, null);
	}

	private void HDKECLPFJMK(HAOKKCHFLJP CBJNHMPKKCN)
	{
		CAHJFFPMHKE.Clear();
		foreach (MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC item in CBJNHMPKKCN.CPBCCELOMJJ)
		{
			GIMPBLEILCE gIMPBLEILCE = new GIMPBLEILCE();
			gIMPBLEILCE.LMCKFHOGJDO = item.LMCKFHOGJDO;
			gIMPBLEILCE.PFINJNBFBFG = item.PFINJNBFBFG;
			gIMPBLEILCE.DMBKKKNJHJG.Clear();
			foreach (MIKPAJLPGAL.NHBMOLLDOMK.PAFGOMEODLO item2 in item.DMBKKKNJHJG)
			{
				NLBFBLBNICM nLBFBLBNICM = new NLBFBLBNICM();
				nLBFBLBNICM.PHFCPKNENHD = item2.PHFCPKNENHD;
				nLBFBLBNICM.BMEIDPOBFAE = item2.BMEIDPOBFAE;
				gIMPBLEILCE.DMBKKKNJHJG.Add(nLBFBLBNICM);
			}
			CAHJFFPMHKE.Add(gIMPBLEILCE);
			LMCKFHOGJDO = gIMPBLEILCE.LMCKFHOGJDO;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1857u, null);
		Singleton<LMKIDGKIIJK>.Instance.DNENHIDFDLO();
	}

	public int CMNAKKAGEJG(uint BDEGDFOMCGA)
	{
		foreach (GIMPBLEILCE item in CAHJFFPMHKE)
		{
			if (item.LMCKFHOGJDO != BDEGDFOMCGA)
			{
				continue;
			}
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item.PFINJNBFBFG);
			if (dataById != null)
			{
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < dataById.PJGLDKEOBNI)
				{
					return -1;
				}
				if (num >= dataById.INGKKACELNO && num <= dataById.ONICPOLHFEP)
				{
					return 0;
				}
				if (num > dataById.ONICPOLHFEP)
				{
					return 1;
				}
			}
		}
		return -1;
	}

	public bool IDNFEINJKLP(uint EMOAEIIAJCD)
	{
		PlayerPrefs.SetString(EPEGLGICADH(EMOAEIIAJCD), "");
		return true;
	}

	public void DNENHIDFDLO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GJGOJKJJJNF dKMPBDOFJNA = new GJGOJKJJJNF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void PEFCEEMMHFG()
	{
		LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(HBMKKOPEIJP(), ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById.NMCLPAKMMLC;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				IDNFEINJKLP(repeatedField[i]);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		LMCKFHOGJDO = 1u;
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GFNKNGFEAIL>(AFKDMDMGOAJ.MsgScSimCombatMythicHardInfo, JEHADEPBBCI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IGNJIBPJAAF>(AFKDMDMGOAJ.MsgScSimCombatMythicHardUpdate, KLAPKMBDGEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NLJPNEBGLJL>(AFKDMDMGOAJ.MsgScSimCombatMythicHardHistory, NCLENHAHLLM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HAOKKCHFLJP>(AFKDMDMGOAJ.MsgScSimCombatMythicHardWeeklyRefresh, HDKECLPFJMK);
	}

	public bool AMEPILAAIAB()
	{
		if (EKFAAIENOBO())
		{
			LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP(), ignoreEmpty: true);
			if (dataById == null)
			{
				return false;
			}
			RepeatedField<uint> repeatedField = dataById.NMCLPAKMMLC;
			if (repeatedField != null)
			{
				int num = 0;
				for (int i = 0; i < repeatedField.Count; i++)
				{
					HOALBBIDICP dataById2 = LKPKEOCIFAI.PFANBALMIKP.GetDataById(repeatedField[i]);
					if (dataById2 != null && Singleton<LMKIDGKIIJK>.Instance.NJKCHEDCHIL(repeatedField[i]) && Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]) >= dataById2.ACAPCNCFILK)
					{
						num++;
					}
				}
				if (num >= repeatedField.Count)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IGEOKNILOCF(uint EMOAEIIAJCD)
	{
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(EMOAEIIAJCD);
		if (dataById.GPFBGNHDHIB == 0)
		{
			return true;
		}
		if (NJKCHEDCHIL(dataById.GPFBGNHDHIB))
		{
			return true;
		}
		return false;
	}

	public bool BIJEDLEMBHF()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100056) == 1)
		{
			return true;
		}
		return false;
	}

	public uint JJOCIIEIDHM()
	{
		uint num = 0u;
		if (EKFAAIENOBO())
		{
			LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP(), ignoreEmpty: true);
			if (dataById == null)
			{
				return num;
			}
			RepeatedField<uint> repeatedField = dataById.NMCLPAKMMLC;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					if (LKPKEOCIFAI.PFANBALMIKP.GetDataById(repeatedField[i]) != null)
					{
						num += (uint)KEMCBHIADKE(repeatedField[i]);
					}
				}
			}
		}
		return num;
	}

	public void IFHIHDJKAKN(uint OAENJCJJELG)
	{
		PlayerPrefs.SetInt(GBOFGHFHDDL(), (int)OAENJCJJELG);
	}

	public string BAOGOHIFNCF(uint EMOAEIIAJCD)
	{
		return PlayerPrefs.GetString(EPEGLGICADH(EMOAEIIAJCD), "");
	}

	public string EPEGLGICADH(uint EMOAEIIAJCD)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_MythicHardBuffs_{EMOAEIIAJCD}";
	}

	public void FLLFPIGEOOJ()
	{
		GBCPOHOGCBP = 0;
	}

	public bool EKFAAIENOBO()
	{
		if (HBMKKOPEIJP() != 0)
		{
			return BIJEDLEMBHF();
		}
		return false;
	}

	public uint OPCKGEOCIDD()
	{
		for (int i = 0; i < CAHJFFPMHKE.Count; i++)
		{
			if (CMNAKKAGEJG(CAHJFFPMHKE.get_Item(i).LMCKFHOGJDO) == 0)
			{
				return CAHJFFPMHKE.get_Item(i).PFINJNBFBFG;
			}
		}
		return 0u;
	}

	public bool NJDMPAIDLJC()
	{
		if (EKFAAIENOBO() && OPCKGEOCIDD() != 0 && !GKEMKIKHKPO(OPCKGEOCIDD()))
		{
			return true;
		}
		return false;
	}

	public string GBOFGHFHDDL()
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_MythicHardPlanId";
	}

	public bool NJKCHEDCHIL(uint EMOAEIIAJCD)
	{
		foreach (GIMPBLEILCE item in CAHJFFPMHKE)
		{
			foreach (NLBFBLBNICM item2 in item.DMBKKKNJHJG)
			{
				if (item2.PHFCPKNENHD == EMOAEIIAJCD)
				{
					return true;
				}
			}
		}
		return false;
	}

	public uint NHLIKHGNNGH(uint JGCHJNDCACB)
	{
		foreach (GIMPBLEILCE item in CAHJFFPMHKE)
		{
			if (item.LMCKFHOGJDO == JGCHJNDCACB)
			{
				return item.PFINJNBFBFG;
			}
		}
		return 0u;
	}

	public Dictionary<int, uint> HJCHIBKHPEG(uint EMOAEIIAJCD)
	{
		string text = BAOGOHIFNCF(EMOAEIIAJCD);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		MBFGKALLLLP.Clear();
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(':');
				if (array2.Length >= 2)
				{
					int key = int.Parse(array2[0]);
					MBFGKALLLLP.set_Item(key, uint.Parse(array2[1]));
				}
			}
		}
		return MBFGKALLLLP;
	}
}
