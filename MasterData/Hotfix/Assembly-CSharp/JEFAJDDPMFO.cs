using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class JEFAJDDPMFO : global::IDMLPJNFGGC<JEFAJDDPMFO>
{
	public uint MAIFJPCNBGP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public override void AFKBACPDFDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, GPGPEGBEEJH);
	}

	public int PDGJLOLEHNK(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(36u, IHCHOJFOAAJ);
	}

	public override void PLHFJANIKPL()
	{
	}

	public void LPCILNFBFDP(long OCFEEOEPOME, uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		if (!JNNMKONBALN(OCFEEOEPOME, PAPNJOHELJJ))
		{
			Singleton<AGGGDPHMFMI>.Instance.CIJAENNICKN(BBADBPKMNDA, PAPNJOHELJJ);
			LPMJBJNIIGE();
		}
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/StageFight";
	}

	public bool GLEJJKBCFIK(uint BBADBPKMNDA, out List<uint> HNPMAKOFEGO)
	{
		HNPMAKOFEGO = new List<uint>();
		bool flag = false;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NILAKOEJPDC.GetDataById(BBADBPKMNDA).NIGNAOPNOIE;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			flag |= OLIKIAHLAEB(repeatedField[i], out var HNPMAKOFEGO2);
			HNPMAKOFEGO.AddRange(HNPMAKOFEGO2);
		}
		return flag;
	}

	public override void FCJANODCMOJ()
	{
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.EventActivityStage);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, GPGPEGBEEJH);
	}

	public bool JNNMKONBALN(long OCFEEOEPOME, uint PAPNJOHELJJ, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = string.Empty;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = DKPKAKAEJLO.IMEHFOJFKKB.IMPDMOFAAAH(OCFEEOEPOME, num, 5);
		uint num3 = LKPKEOCIFAI.JANNAKFDGHF.GetDataById(PAPNJOHELJJ).EAFGFACGJOP;
		if (num2 >= num3)
		{
			return false;
		}
		DateTime dateTime = ((DKPKAKAEJLO.ODOGCFLNIEM(num).Hour < 5) ? DKPKAKAEJLO.ODOGCFLNIEM(num + 86400 * (num3 - num2 - 1)) : DKPKAKAEJLO.ODOGCFLNIEM(num + 86400 * (num3 - num2)));
		MOCNOCHBIGD = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260203), dateTime.Month, dateTime.Day);
		return true;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (LKPKEOCIFAI.NILAKOEJPDC.GetDataById(BBADBPKMNDA, ignoreEmpty: true) == null)
		{
			return JHKNAMPDAEC(BBADBPKMNDA);
		}
		return DJBEHKCKLGB(BBADBPKMNDA);
	}

	public void AMKPMKJCBOL(List<uint> BLPPMOENDDC, FPMEMJGMAJF JJKNCOLEFOO)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.StageFight, BLPPMOENDDC.ToArray(), JJKNCOLEFOO);
	}

	public override void HIEEPMPIBJD()
	{
	}

	public bool CJEDEDIIFDJ(long OCFEEOEPOME, uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		if (JNNMKONBALN(OCFEEOEPOME, PAPNJOHELJJ))
		{
			return false;
		}
		if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ).IGAHIEELFOG > 0)
		{
			return false;
		}
		if (Singleton<AGGGDPHMFMI>.Instance.NELAAJMDCCF(BBADBPKMNDA, PAPNJOHELJJ))
		{
			return false;
		}
		return true;
	}

	private bool DJBEHKCKLGB(uint BBADBPKMNDA)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NILAKOEJPDC.GetDataById(BBADBPKMNDA).NIGNAOPNOIE;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.IOCGABHBCNG.GetDataById(num).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				uint iHCHOJFOAAJ = repeatedField2[j];
				if (PDGJLOLEHNK(iHCHOJFOAAJ) != 2)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (LKPKEOCIFAI.NILAKOEJPDC.GetDataById(BBADBPKMNDA, ignoreEmpty: true) == null)
		{
			return CKFLEGKHOFN(BBADBPKMNDA);
		}
		return FLLNONHGLMM(BBADBPKMNDA) + CKFLEGKHOFN(BBADBPKMNDA);
	}

	private uint FLLNONHGLMM(uint BBADBPKMNDA)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NILAKOEJPDC.GetDataById(BBADBPKMNDA).NIGNAOPNOIE;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.IOCGABHBCNG.GetDataById(num).BJHIGAPDGBP;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				uint iHCHOJFOAAJ = repeatedField2[j];
				if (PDGJLOLEHNK(iHCHOJFOAAJ) == 1)
				{
					return 1u;
				}
			}
		}
		return 0u;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool JNNMKONBALN(long OCFEEOEPOME, uint PAPNJOHELJJ)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = DKPKAKAEJLO.IMEHFOJFKKB.IMPDMOFAAAH(OCFEEOEPOME, num, 5);
		uint num3 = LKPKEOCIFAI.JANNAKFDGHF.GetDataById(PAPNJOHELJJ).AONOBFFFPFK;
		return num2 < num3;
	}

	private uint CKFLEGKHOFN(uint BBADBPKMNDA)
	{
		long num = -1L;
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).BJHIGAPDGBP == BBADBPKMNDA)
			{
				num = list.get_Item(i).INGKKACELNO;
			}
		}
		if (num < 0)
		{
			return 0u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(BBADBPKMNDA).IDKCAJBPGAD;
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (CJEDEDIIFDJ(num, BBADBPKMNDA, repeatedField[j]))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public bool OLIKIAHLAEB(uint NLNIODAMACF, out List<uint> HNPMAKOFEGO)
	{
		HNPMAKOFEGO = new List<uint>();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IOCGABHBCNG.GetDataById(NLNIODAMACF).BJHIGAPDGBP;
		bool flag = false;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			int num2 = PDGJLOLEHNK(num);
			flag |= num2 == 1;
			if (num2 == 1)
			{
				HNPMAKOFEGO.Add(num);
			}
		}
		return flag;
	}

	private bool JHKNAMPDAEC(uint BBADBPKMNDA)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(BBADBPKMNDA, ignoreEmpty: true)?.IDKCAJBPGAD;
		if (repeatedField == null)
		{
			return true;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint iHCHOJFOAAJ = repeatedField[i];
			if (Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(iHCHOJFOAAJ).IGAHIEELFOG == 0L)
			{
				return false;
			}
		}
		return true;
	}
}
