using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PABGCEKJFOK : global::CNKJFNHAEPF<GAINPDGOPDB>, FLLIIPINAPP
{
	private bool BGELHOGEEOF = true;

	private Dictionary<uint, DFCPBEFHCMP> FBJOJCJGMPF = new Dictionary<uint, DFCPBEFHCMP>();

	private global::PLODOGMFFBO<BHKCJCFAGBL> COJCLMLBPAI = new global::PLODOGMFFBO<BHKCJCFAGBL>(4, 128);

	private global::PLODOGMFFBO<MFINPAJAAIA> OEJJEIKKOPL = new global::PLODOGMFFBO<MFINPAJAAIA>(4, 128);

	private GameObject FDLLPDCIGLA;

	private HashSet<uint> KIELCFMDGDH = new HashSet<uint>();

	private void BJDJKHLBOFC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = ((BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM).JIKEGFMPGMP;
		int cDNPBBCEPAO = 0;
		object obj = DKMPBDOFJNA.JOKJKBCBJAG("willDamage");
		if (obj != null)
		{
			cDNPBBCEPAO = (int)obj;
		}
		int lOKMLJIFKIO = ((DKMPBDOFJNA.NGKDJOAJPGD != null) ? Convert.ToInt32(DKMPBDOFJNA.NGKDJOAJPGD) : 0);
		if (FBJOJCJGMPF.TryGetValue(key, out var value))
		{
			value.OFGMPCCEDLJ(lOKMLJIFKIO, cDNPBBCEPAO);
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		foreach (DFCPBEFHCMP value in FBJOJCJGMPF.Values)
		{
			value.BGEOHDGJPOC();
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000036u, CMODLBIAOMD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000004u, BJDJKHLBOFC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000049u, GNAPHIFOFGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000050u, HDKLOGKOANF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000002u, HDLKNHFDDIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000037u, BCMLKACOGEB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000039u, EPPHIDKKAEH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100012u, PGOCIIBHLLI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100013u, OIEICLKFOBI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100014u, BIJOEALBBDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1001001u, JKPGOHCJIEL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101002u, KGNJHCJHIIB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000075u, NELEEDMLDEE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000055u, HFDCDHKAGOC);
	}

	private void OIEICLKFOBI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.OPLJHMDBMML, ECACABAAFDJ: true);
	}

	private void PGOCIIBHLLI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		bool eCACABAAFDJ = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
		if (FBJOJCJGMPF.TryGetValue(key, out var value))
		{
			value.EMJDMIBLKHF(eCACABAAFDJ);
		}
	}

	private void HDLKNHFDDIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = ((BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM).JIKEGFMPGMP;
		POJIACKEABB eCDFDOLNDKP = (POJIACKEABB)DKMPBDOFJNA.NGKDJOAJPGD;
		if (FBJOJCJGMPF.TryGetValue(num, out var value))
		{
			(value as MFINPAJAAIA).LMJAGEFAJGA(num, eCDFDOLNDKP);
		}
	}

	private void HFDCDHKAGOC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBFKFALPJKI pBFKFALPJKI = (PBFKFALPJKI)DKMPBDOFJNA.PGLIFEADPLM;
		float jDDJFLGAFHK = (float)DKMPBDOFJNA.NGKDJOAJPGD;
		uint key = pBFKFALPJKI.MCJPFDOOONA.JIKEGFMPGMP;
		if (FBJOJCJGMPF.TryGetValue(key, out var value) && value is BHKCJCFAGBL bHKCJCFAGBL)
		{
			bHKCJCFAGBL.OLPBMJIHFBO(jDDJFLGAFHK);
		}
	}

	private void BIJOEALBBDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.OPLJHMDBMML, ECACABAAFDJ: false);
	}

	private void EPPHIDKKAEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBFKFALPJKI pBFKFALPJKI = (PBFKFALPJKI)DKMPBDOFJNA.PGLIFEADPLM;
		int num = pBFKFALPJKI.HODOGMMDILM;
		BDMBBEEBBJP bDMBBEEBBJP = pBFKFALPJKI.MCJPFDOOONA;
		if (bDMBBEEBBJP == null)
		{
			return;
		}
		uint key = bDMBBEEBBJP.JIKEGFMPGMP;
		if (num != 0 && FBJOJCJGMPF.TryGetValue(key, out var value))
		{
			value.ICIIPEMJMDK();
			FBJOJCJGMPF.Remove(key);
			if (num == 6)
			{
				HDPCMEGMMHG(OLDDLMEIDDN.HUD, value);
			}
			else
			{
				HDPCMEGMMHG(OLDDLMEIDDN.Normal, value);
			}
		}
	}

	private void HDPCMEGMMHG(OLDDLMEIDDN IMNELMBCIEI, DFCPBEFHCMP DFHMEADAPJK)
	{
		switch (IMNELMBCIEI)
		{
		case OLDDLMEIDDN.Normal:
			COJCLMLBPAI.GCOIBHGFMOC(DFHMEADAPJK as BHKCJCFAGBL);
			break;
		case OLDDLMEIDDN.HUD:
			OEJJEIKKOPL.GCOIBHGFMOC(DFHMEADAPJK as MFINPAJAAIA);
			break;
		}
	}

	private void NELEEDMLDEE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM;
		BDMBBEEBBJP bDMBBEEBBJP2 = (BDMBBEEBBJP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (bDMBBEEBBJP != null && FBJOJCJGMPF.TryGetValue(bDMBBEEBBJP.JIKEGFMPGMP, out var value))
		{
			value.MLCBIPNBJLE(PBKIFHNHAEO: false);
		}
		if (bDMBBEEBBJP2 != null && FBJOJCJGMPF.TryGetValue(bDMBBEEBBJP2.JIKEGFMPGMP, out var value2))
		{
			value2.MLCBIPNBJLE(PBKIFHNHAEO: true);
		}
	}

	private void KGNJHCJHIIB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (DFCPBEFHCMP value in FBJOJCJGMPF.Values)
		{
			value.NAJKDADPKAJ(PIEJCMLCBBL: false);
		}
	}

	private void CMODLBIAOMD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBFKFALPJKI pBFKFALPJKI = (PBFKFALPJKI)DKMPBDOFJNA.PGLIFEADPLM;
		int num = pBFKFALPJKI.HODOGMMDILM;
		if (num != 0)
		{
			HIGABIKIPLI(pBFKFALPJKI, num);
		}
	}

	private void BCMLKACOGEB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool eCACABAAFDJ = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		foreach (DFCPBEFHCMP value in FBJOJCJGMPF.Values)
		{
			if (value is BHKCJCFAGBL)
			{
				value.EMJDMIBLKHF(eCACABAAFDJ);
			}
		}
	}

	public override void KHKKOIACPJF(ODBPJMAPHKG CKAAEELGKDP)
	{
		string lJOKKHADJFE = "Assets/_UI/Combat/HUDNameplate.prefab";
		FDLLPDCIGLA = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.PAFLMBFNGFC, ECACABAAFDJ: false);
		Singleton<MessageSystemEx>.Instance.AddListener(1000036u, CMODLBIAOMD);
		Singleton<MessageSystemEx>.Instance.AddListener(1000004u, BJDJKHLBOFC);
		Singleton<MessageSystemEx>.Instance.AddListener(1000002u, HDLKNHFDDIE);
		Singleton<MessageSystemEx>.Instance.AddListener(2000049u, GNAPHIFOFGM);
		Singleton<MessageSystemEx>.Instance.AddListener(2000050u, HDKLOGKOANF);
		Singleton<MessageSystemEx>.Instance.AddListener(1000037u, BCMLKACOGEB);
		Singleton<MessageSystemEx>.Instance.AddListener(1000039u, EPPHIDKKAEH);
		Singleton<MessageSystemEx>.Instance.AddListener(1100012u, PGOCIIBHLLI);
		Singleton<MessageSystemEx>.Instance.AddListener(1100013u, OIEICLKFOBI);
		Singleton<MessageSystemEx>.Instance.AddListener(1100014u, BIJOEALBBDL);
		Singleton<MessageSystemEx>.Instance.AddListener(1001001u, JKPGOHCJIEL);
		Singleton<MessageSystemEx>.Instance.AddListener(1101002u, KGNJHCJHIIB);
		Singleton<MessageSystemEx>.Instance.AddListener(1000075u, NELEEDMLDEE);
		Singleton<MessageSystemEx>.Instance.AddListener(2000055u, HFDCDHKAGOC);
	}

	public void IFEOEGOLKAI()
	{
		if (DMAIBPDOCDD.CNEGNMJOJDI != null)
		{
			double totalSeconds = DMAIBPDOCDD.CNEGNMJOJDI.PIEILFNKLGJ().TotalSeconds;
			if (BGELHOGEEOF && totalSeconds < 30.0 && totalSeconds > 0.0)
			{
				BGELHOGEEOF = false;
				AGAKLCLLJEN.GPAHFGCPCKK(AJEIKDPGGEK?.MFCKKAOJNPK, OGHFECDKBND.PKGCJACBLPD);
			}
			AGAKLCLLJEN.MEGBENKDIPG(AJEIKDPGGEK?.MFCKKAOJNPK, DMAIBPDOCDD.CNEGNMJOJDI.MCFBHKJLPJF());
		}
		foreach (KeyValuePair<uint, DFCPBEFHCMP> item in FBJOJCJGMPF)
		{
			uint key = item.Key;
			DFCPBEFHCMP value = item.Value;
			if (value == null)
			{
				KIELCFMDGDH.Add(key);
			}
			else
			{
				value.Update();
			}
		}
		foreach (uint item2 in KIELCFMDGDH)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"有为Null的nameTip, Id:{item2}");
			FBJOJCJGMPF.Remove(item2);
		}
		KIELCFMDGDH.Clear();
	}

	private DFCPBEFHCMP MKBCEAFIMDG(OLDDLMEIDDN IMNELMBCIEI)
	{
		DFCPBEFHCMP result = null;
		switch (IMNELMBCIEI)
		{
		case OLDDLMEIDDN.Normal:
			result = COJCLMLBPAI.KIOMHMGBHLJ();
			break;
		case OLDDLMEIDDN.HUD:
			result = OEJJEIKKOPL.KIOMHMGBHLJ();
			break;
		}
		return result;
	}

	private void HDKLOGKOANF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = ((BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM).JIKEGFMPGMP;
		if (FBJOJCJGMPF.TryGetValue(key, out var value))
		{
			value.MHKCPPFAIOC();
		}
	}

	private void JKPGOHCJIEL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (DFCPBEFHCMP value in FBJOJCJGMPF.Values)
		{
			value.NAJKDADPKAJ(PIEJCMLCBBL: true);
		}
	}

	private void GNAPHIFOFGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = ((BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM).JIKEGFMPGMP;
		int lOKMLJIFKIO = Convert.ToInt32(DKMPBDOFJNA.NGKDJOAJPGD);
		if (FBJOJCJGMPF.TryGetValue(key, out var value))
		{
			value.DFILLEHEGBC(lOKMLJIFKIO);
		}
	}

	private void HIGABIKIPLI(PBFKFALPJKI HKIPPBBPHOM, int PAPJDGEPNMB)
	{
		BDMBBEEBBJP bDMBBEEBBJP = HKIPPBBPHOM.MCJPFDOOONA;
		if (bDMBBEEBBJP == null)
		{
			return;
		}
		uint num = bDMBBEEBBJP.JIKEGFMPGMP;
		if (FBJOJCJGMPF.TryGetValue(num, out var value))
		{
			value.EMJDMIBLKHF(ECACABAAFDJ: true);
			return;
		}
		value = ((PAPJDGEPNMB != 6) ? MKBCEAFIMDG(OLDDLMEIDDN.Normal) : MKBCEAFIMDG(OLDDLMEIDDN.HUD));
		if (value == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"GetUINameTip is null, Id:{num}, type:{PAPJDGEPNMB}");
			return;
		}
		GameObject gameObject = null;
		if (!value.HBGPFBAPEGC())
		{
			gameObject = ((PAPJDGEPNMB != 6) ? AGAKLCLLJEN.KELFAFLJCMA(AJEIKDPGGEK.OCKPIBKGOKB.childItem.gameObject, AJEIKDPGGEK.OCKPIBKGOKB.transform) : AGAKLCLLJEN.KELFAFLJCMA(FDLLPDCIGLA.gameObject, AJEIKDPGGEK.OCKPIBKGOKB.transform));
		}
		FBJOJCJGMPF.Add(num, value);
		if (gameObject != null)
		{
			value.FDLKFGOLEPB(gameObject);
		}
		value.PIHKNKOGBBH(bDMBBEEBBJP, PAPJDGEPNMB);
		value.EMJDMIBLKHF(ECACABAAFDJ: true);
	}
}
