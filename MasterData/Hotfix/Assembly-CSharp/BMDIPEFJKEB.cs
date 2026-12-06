using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class BMDIPEFJKEB : Singleton<BMDIPEFJKEB>
{
	[CompilerGenerated]
	private uint JIMMPHJMNPP__BackingField;

	[CompilerGenerated]
	private RepeatedField<uint> ODPGFGMAHKD__BackingField;

	[CompilerGenerated]
	private uint CFDJAGEIFIM__BackingField;

	public Dictionary<GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL, RepeatedField<DEPHOBFOHLE>> HDMOJMJNJHN = new Dictionary<GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL, RepeatedField<DEPHOBFOHLE>>();

	public static uint HALKIJFLACK = 999u;

	[CompilerGenerated]
	private uint JBPNOHGPIIF__BackingField;

	[CompilerGenerated]
	private uint BLIKAICOLOE__BackingField;

	private DPDENFIDFMB CKHDCDNGFME;

	private HPJNFGMEJMD MJBJNKKFFNP;

	private DANBANMBJHL LJJHIEGJBCM;

	private bool CCLOEAJJHFB;

	public DPDENFIDFMB DGJMLDHGJFL
	{
		get
		{
			return CKHDCDNGFME;
		}
		set
		{
			CKHDCDNGFME = value;
			MJBJNKKFFNP = CKHDCDNGFME.MNEKJLJMGKH;
			if (MJBJNKKFFNP != null)
			{
				GHOBGBKMLDG = MJBJNKKFFNP.NNLNCDFHMCM;
				NIENJIALLPO();
			}
		}
	}

	public uint MNNBGECKPMN
	{
		[CompilerGenerated]
		get
		{
			return JIMMPHJMNPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JIMMPHJMNPP__BackingField = value;
		}
	}

	public RepeatedField<uint> GHOBGBKMLDG
	{
		[CompilerGenerated]
		get
		{
			return ODPGFGMAHKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODPGFGMAHKD__BackingField = value;
		}
	}

	public uint CNOHJEEMEFI
	{
		[CompilerGenerated]
		get
		{
			return CFDJAGEIFIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CFDJAGEIFIM__BackingField = value;
		}
	}

	public HPJNFGMEJMD ONINMDFOHNK => MJBJNKKFFNP;

	public MapField<uint, CAGJJEPHEDN> LGGKHPABJAB => MJBJNKKFFNP.MHAAEOLCGCK;

	public DANBANMBJHL DFDPHAEAPJB => LJJHIEGJBCM;

	public uint JPHBINHCMEL
	{
		[CompilerGenerated]
		get
		{
			return JBPNOHGPIIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBPNOHGPIIF__BackingField = value;
		}
	}

	public uint DHJGDEJOFCP
	{
		[CompilerGenerated]
		get
		{
			return BLIKAICOLOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLIKAICOLOE__BackingField = value;
		}
	}

	private void NIENJIALLPO()
	{
		MNNBGECKPMN = 0u;
		for (int i = 0; i < LJJHIEGJBCM.OLDCFFCHHMK.Count; i++)
		{
			MJBJNKKFFNP.BEOOLDAGABE.TryGetValue(LJJHIEGJBCM.OLDCFFCHHMK[i], out var value);
			MNNBGECKPMN += LJJHIEGJBCM.NCMIPFAMKIA[i] - value;
		}
	}

	public bool CEDMPEGLDOL()
	{
		return CCLOEAJJHFB;
	}

	public void CJFMCDMJPLB(uint IHCHOJFOAAJ)
	{
		CNOHJEEMEFI = IHCHOJFOAAJ;
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(IHCHOJFOAAJ);
		HALKIJFLACK = dataById.CIMJNDGGMHA;
		LJJHIEGJBCM = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(dataById.CIMJNDGGMHA);
		DPDENFIDFMB dPDENFIDFMB = Singleton<BFCFEOIOHLE>.Instance.CMJNCFANHOA(IHCHOJFOAAJ);
		if (dPDENFIDFMB != null)
		{
			DGJMLDHGJFL = dPDENFIDFMB;
		}
	}

	public bool JHDKHAFLIGB(uint EGKGCKCLHHJ)
	{
		return MJBJNKKFFNP.DNDNKIGPCDN.Contains(EGKGCKCLHHJ);
	}

	private bool OOGIBBBBGMB(int AFAIAHOHDHJ, int LMOJOLOLOCJ)
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Invalid branch target*/;
	}

	public bool NEEDLCDBOKB()
	{
		for (int i = 0; i < MJBJNKKFFNP.DNDNKIGPCDN.Count; i++)
		{
			if (LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(MJBJNKKFFNP.DNDNKIGPCDN[i]).OGMGGKHICJH != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41311u, EJKFEKJEJIF);
		Singleton<MessageSystemEx>.Instance.AddListener(41313u, BOFJPACLILI);
		Singleton<MessageSystemEx>.Instance.AddListener(41312u, NCEKEFFGJCL);
	}

	public void HIEEPMPIBJD()
	{
		Singleton<LLDABKLNGOM>.Instance.GLLJGALMNPL = 0;
		HDMOJMJNJHN.Clear();
	}

	public void CINDMMCNCKP(uint PAPNJOHELJJ, uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ADBIHOEBDIJ aDBIHOEBDIJ = new ADBIHOEBDIJ();
		aDBIHOEBDIJ.CNOHJEEMEFI = 1u;
		aDBIHOEBDIJ.GICFPAGICGE = PAPNJOHELJJ;
		aDBIHOEBDIJ.PAIPABGKMHI = new ADBIHOEBDIJ.FDAFFPEBLBJ.ANNMAACPJMA();
		aDBIHOEBDIJ.PAIPABGKMHI.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aDBIHOEBDIJ, JJKNCOLEFOO);
	}

	public uint LHMGHKEBGDK()
	{
		uint num = 0u;
		for (int i = 0; i < LJJHIEGJBCM.MMDABBJGEAC.Count; i++)
		{
			CAGJJEPHEDN cAGJJEPHEDN = HAMLDOFDENP(LJJHIEGJBCM.MMDABBJGEAC[i]);
			if (cAGJJEPHEDN != null)
			{
				num = ((num > cAGJJEPHEDN.JPHBINHCMEL) ? num : cAGJJEPHEDN.JPHBINHCMEL);
			}
		}
		return num;
	}

	public bool KCNIJFGPIBM()
	{
		if (CNOHJEEMEFI == 0)
		{
			return false;
		}
		FEJICKNEAGB dataById = LKPKEOCIFAI.EFACLCOKJHK.GetDataById(CNOHJEEMEFI);
		if (dataById == null)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, repeatedField[i]) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public int PMGMDEBIKAH()
	{
		MKBBJLLPMEG dataById = LKPKEOCIFAI.AGLDECIDLJE.GetDataById(LJJHIEGJBCM.LHNKFCFEPCO);
		if (dataById == null)
		{
			return 0;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (!JHDKHAFLIGB(repeatedField[i]))
			{
				return i;
			}
		}
		return repeatedField.Count - 1;
	}

	public void ALFFIKDJJGD(uint CMIJCFHPPEM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GPEBIALEJNG gPEBIALEJNG = new GPEBIALEJNG();
		gPEBIALEJNG.CNOHJEEMEFI = 1u;
		gPEBIALEJNG.BOEJKPDMCBH = CMIJCFHPPEM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gPEBIALEJNG, JJKNCOLEFOO);
	}

	public int BMFNMPIDAIE()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_newUnlockDifficulty_lobby", 0);
	}

	private void EJKFEKJEJIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LMPJLHIGJOI lMPJLHIGJOI = DKMPBDOFJNA.NGKDJOAJPGD as LMPJLHIGJOI;
		if (lMPJLHIGJOI.CNOHJEEMEFI != 1)
		{
			return;
		}
		DHJGDEJOFCP = lMPJLHIGJOI.PAIPABGKMHI.DHJGDEJOFCP;
		JPHBINHCMEL = lMPJLHIGJOI.JPHBINHCMEL;
		if (!MJBJNKKFFNP.MHAAEOLCGCK.TryGetValue(lMPJLHIGJOI.GICFPAGICGE, out var value))
		{
			value = new CAGJJEPHEDN();
			MJBJNKKFFNP.MHAAEOLCGCK.Add(lMPJLHIGJOI.GICFPAGICGE, value);
		}
		value.DHJGDEJOFCP = lMPJLHIGJOI.PAIPABGKMHI.DHJGDEJOFCP;
		value.JPHBINHCMEL = lMPJLHIGJOI.JPHBINHCMEL;
		DBDGJFMOLEF(lMPJLHIGJOI.OOPCDMFNNIE == lMPJLHIGJOI.JPHBINHCMEL && lMPJLHIGJOI.OOPCDMFNNIE != 0 && value.JPHBINHCMEL != JPHBINHCMEL);
		foreach (KeyValuePair<uint, uint> item in lMPJLHIGJOI.PAIPABGKMHI.OJBEPKNKBBD)
		{
			if (MJBJNKKFFNP.BEOOLDAGABE.TryGetValue(item.Key, out var value2))
			{
				MJBJNKKFFNP.BEOOLDAGABE[item.Key] = value2 + item.Value;
			}
			else
			{
				MJBJNKKFFNP.BEOOLDAGABE.Add(item.Key, item.Value);
			}
		}
		NIENJIALLPO();
	}

	private void NCEKEFFGJCL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IKECIDBMICP iKECIDBMICP = DKMPBDOFJNA.NGKDJOAJPGD as IKECIDBMICP;
		ONINMDFOHNK.DNDNKIGPCDN.Add(iKECIDBMICP.BOEJKPDMCBH);
		Singleton<LLDABKLNGOM>.Instance.GLLJGALMNPL++;
	}

	public void CCPHNNADJCM(uint PAPNJOHELJJ, uint MKLGCENPBKL, uint CFPDINLKEEA, Dictionary<uint, uint> DKJDHPFENNE, Dictionary<uint, int> NINMCBNFDFH, uint AJPCMMCADEA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<LLDABKLNGOM>.Instance.GLLJGALMNPL = 0;
		ILPHCCKLOFN iLPHCCKLOFN = new ILPHCCKLOFN();
		iLPHCCKLOFN.CNOHJEEMEFI = 1u;
		iLPHCCKLOFN.GICFPAGICGE = PAPNJOHELJJ;
		iLPHCCKLOFN.FHGFCABIMMN = MKLGCENPBKL;
		iLPHCCKLOFN.OOPCDMFNNIE = CFPDINLKEEA;
		iLPHCCKLOFN.PAIPABGKMHI = new ILPHCCKLOFN.NOIACCNKCKD.NODAJLEKKAI();
		foreach (KeyValuePair<uint, uint> item in DKJDHPFENNE)
		{
			iLPHCCKLOFN.PAIPABGKMHI.OJBEPKNKBBD.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, int> item2 in NINMCBNFDFH)
		{
			iLPHCCKLOFN.PAIPABGKMHI.CBIMAIIILPB.Add(item2.Key, (uint)item2.Value);
		}
		iLPHCCKLOFN.PAIPABGKMHI.CDKIMPJAELO = AJPCMMCADEA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iLPHCCKLOFN, JJKNCOLEFOO);
	}

	public void HCLPMONNGHN(int GHHENHGJGGO)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_newUnlockDifficulty_lobby", GHHENHGJGGO);
	}

	public bool POBHCHIHGAI()
	{
		int aFAIAHOHDHJ = PMGMDEBIKAH();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.AGLDECIDLJE.GetDataById(LJJHIEGJBCM.LHNKFCFEPCO).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int index = i;
			uint num = repeatedField[index];
			bool flag = JHDKHAFLIGB(num);
			bool flag2 = OOGIBBBBGMB(aFAIAHOHDHJ, i);
			GDDMMOAOICO dataById = LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(num);
			JIAPEFBIJAC dataById2 = LKPKEOCIFAI.DHMHCFGCPHE.GetDataById(dataById.LGIBKMJCLAD.OMLJOLDNBOE[0]);
			if (dataById2 != null)
			{
				int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK((uint)dataById2.NKFCJKEFDIC, 0L);
				uint num3 = dataById.LGIBKMJCLAD.DNKINNAGKKE[0];
				if (num2 >= num3 && !flag && !flag2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void DHANMJGGAFN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41311u, EJKFEKJEJIF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41313u, BOFJPACLILI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41312u, NCEKEFFGJCL);
	}

	public void DBDGJFMOLEF(bool COANFGPBGMC)
	{
		CCLOEAJJHFB = COANFGPBGMC;
	}

	public CAGJJEPHEDN HAMLDOFDENP(uint GPOJNFLOMPO)
	{
		MJBJNKKFFNP.MHAAEOLCGCK.TryGetValue(GPOJNFLOMPO, out var value);
		return value;
	}

	private void BOFJPACLILI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FDNOMOHBFPP fDNOMOHBFPP = DKMPBDOFJNA.NGKDJOAJPGD as FDNOMOHBFPP;
		if (CNOHJEEMEFI != 0 && fDNOMOHBFPP.OLGFGHIJANP.MNEKJLJMGKH != null)
		{
			DGJMLDHGJFL = fDNOMOHBFPP.OLGFGHIJANP;
			Singleton<MessageSystemEx>.Instance.SendMessage(41314u, null);
		}
	}
}
