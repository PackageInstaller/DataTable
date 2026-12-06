using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

public static class ONFECINIHIK
{
	public static void APIGBHJJNIC(this GKHHCDKDIPB EIKBPCDDPBM, Dictionary<KPNIDJECOML, int> HMFJFOKKJDK)
	{
		if (EIKBPCDDPBM == null || HMFJFOKKJDK == null)
		{
			return;
		}
		foreach (KeyValuePair<KPNIDJECOML, int> item in HMFJFOKKJDK)
		{
			EIKBPCDDPBM.MMHEBJDKDFD(item.Key, item.Value);
		}
	}

	private static bool FMDCHNMOJJI(RepeatedField<int> FMDDONDECMJ, float EOMNKKLHHGN)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ >= -1)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xE9*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 32;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static void ACJPHAJFBCA(this GKHHCDKDIPB EIKBPCDDPBM, FHCOGMKFCOD KJLDMPIDMEC)
	{
		if (EIKBPCDDPBM == null)
		{
			return;
		}
		EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Team);
		if (LKPKEOCIFAI.PBKDJDIEMAG.EAICGHMJINL != 0)
		{
			MapField<int, int> mapField = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(LKPKEOCIFAI.PBKDJDIEMAG.EAICGHMJINL)?.NOMENHIKNNL;
			if (mapField != null)
			{
				foreach (KeyValuePair<int, int> item in mapField)
				{
					KPNIDJECOML key = (KPNIDJECOML)item.Key;
					if (FLMECONOJPA.GPHMCLEADKB(key))
					{
						EIKBPCDDPBM.GOOCEJGEMHE(key, item.Value, GBCCFMNBJAG.Team);
					}
				}
			}
		}
		if (KJLDMPIDMEC != null && KJLDMPIDMEC.CNKAPIOBDKI != 0)
		{
			MapField<int, int> mapField2 = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(KJLDMPIDMEC.CNKAPIOBDKI)?.NOMENHIKNNL;
			if (mapField2 != null)
			{
				foreach (KeyValuePair<int, int> item2 in mapField2)
				{
					KPNIDJECOML key2 = (KPNIDJECOML)item2.Key;
					if (FLMECONOJPA.GPHMCLEADKB(key2))
					{
						EIKBPCDDPBM.GOOCEJGEMHE(key2, item2.Value, GBCCFMNBJAG.Team);
					}
				}
			}
		}
		EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Team);
	}

	private static void CIOMPKKJDAF(GKHHCDKDIPB EIKBPCDDPBM, BNCGODHBJKK HJJFAFPGAKA, int AIJFCOCOIDE)
	{
		if (HJJFAFPGAKA == null || HJJFAFPGAKA.OMLJOLDNBOE == null || HJJFAFPGAKA.DNKINNAGKKE == null)
		{
			return;
		}
		int num = Math.Min(HJJFAFPGAKA.OMLJOLDNBOE.Count, HJJFAFPGAKA.DNKINNAGKKE.Count);
		for (int i = 0; i < num; i++)
		{
			KPNIDJECOML pAPJDGEPNMB = (KPNIDJECOML)HJJFAFPGAKA.OMLJOLDNBOE[i];
			int iDPNPHKPLCG = HJJFAFPGAKA.DNKINNAGKKE[i];
			int num2 = OJOFMKEJNNG(pAPJDGEPNMB, iDPNPHKPLCG, AIJFCOCOIDE);
			if (num2 != 0)
			{
				EIKBPCDDPBM.GOOCEJGEMHE(pAPJDGEPNMB, num2, GBCCFMNBJAG.Equip);
			}
		}
	}

	private static void CIOAAHLFPML(this GKHHCDKDIPB EIKBPCDDPBM, GBCCFMNBJAG JIOGAHLDAJJ)
	{
		LKPKEOCIFAI.CAOHMHMKGBM.ForcePreLoadAll();
		foreach (MECPPLIKDHH item in LKPKEOCIFAI.CAOHMHMKGBM.GetList())
		{
			KPNIDJECOML pAPJDGEPNMB = (KPNIDJECOML)item.IHCHOJFOAAJ;
			if ((JIOGAHLDAJJ != GBCCFMNBJAG.Team || FLMECONOJPA.GPHMCLEADKB(pAPJDGEPNMB)) && (JIOGAHLDAJJ != GBCCFMNBJAG.Self || !FLMECONOJPA.GPHMCLEADKB(pAPJDGEPNMB)))
			{
				if (item.PLPAAOHOKCD == 1)
				{
					EIKBPCDDPBM.JAIJAOGNCNJ(pAPJDGEPNMB, (KPNIDJECOML)item.DJCDBMOOGCF, JIOGAHLDAJJ);
				}
				else if (item.PLPAAOHOKCD == 3)
				{
					EIKBPCDDPBM.JAIJAOGNCNJ(pAPJDGEPNMB, 1000, JIOGAHLDAJJ);
				}
				else
				{
					EIKBPCDDPBM.JAIJAOGNCNJ(pAPJDGEPNMB, 0, JIOGAHLDAJJ);
				}
			}
		}
	}

	private static void HMJAPNGHPDI(GKHHCDKDIPB EIKBPCDDPBM, Dictionary<KPNIDJECOML, int> IMJEPJKHLDA, bool GLMFNGNOIHJ, GBCCFMNBJAG LIIAEDJDEMG)
	{
		if (IMJEPJKHLDA == null)
		{
			return;
		}
		foreach (KeyValuePair<KPNIDJECOML, int> IMJEPJKHLDum in IMJEPJKHLDA)
		{
			if (IMJEPJKHLDum.Value != 0 && FLMECONOJPA.GPHMCLEADKB(IMJEPJKHLDum.Key) == GLMFNGNOIHJ)
			{
				EIKBPCDDPBM.GOOCEJGEMHE(IMJEPJKHLDum.Key, IMJEPJKHLDum.Value, LIIAEDJDEMG);
			}
		}
	}

	public static void EMDHLFEJGID(this GKHHCDKDIPB EIKBPCDDPBM, FALEJFKFJAB FOKCCMBPPMC)
	{
		if (EIKBPCDDPBM != null && FOKCCMBPPMC != null)
		{
			EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Self);
			EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Equip);
			AJMAMPJGHDA aJMAMPJGHDA = FOKCCMBPPMC.CPBCCELOMJJ;
			HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.CKJFLAGPEJK, GLMFNGNOIHJ: false, GBCCFMNBJAG.Self);
			HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.KKIDJCKNJGL, GLMFNGNOIHJ: false, GBCCFMNBJAG.Self);
			if (aJMAMPJGHDA != null)
			{
				HMJAPNGHPDI(EIKBPCDDPBM, aJMAMPJGHDA.MOGHJPFIGFM, GLMFNGNOIHJ: false, GBCCFMNBJAG.Self);
			}
			HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.CMLGLMLKAID, GLMFNGNOIHJ: false, GBCCFMNBJAG.Equip);
			if (aJMAMPJGHDA != null)
			{
				HMJAPNGHPDI(EIKBPCDDPBM, aJMAMPJGHDA.BEODMKOFLMC, GLMFNGNOIHJ: false, GBCCFMNBJAG.Equip);
			}
			EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Self);
		}
	}

	public static void NOBEBLGNODM(this GKHHCDKDIPB EIKBPCDDPBM, PAJJGBBFOKH KJLDMPIDMEC)
	{
		if (EIKBPCDDPBM != null && KJLDMPIDMEC != null && KJLDMPIDMEC.GEDCPLDKHLA != 0)
		{
			EBDDOFJKHPB dataById = LKPKEOCIFAI.GNMJOEHAKCA.GetDataById(KJLDMPIDMEC.GEDCPLDKHLA);
			for (int i = 0; i < dataById.NOMENHIKNNL.OMLJOLDNBOE.Count; i++)
			{
				EIKBPCDDPBM.JAIJAOGNCNJ((KPNIDJECOML)dataById.NOMENHIKNNL.OMLJOLDNBOE[i], dataById.NOMENHIKNNL.DNKINNAGKKE[i], GBCCFMNBJAG.Equip);
			}
		}
	}

	public static void KIGCCENAIMD(this GKHHCDKDIPB EIKBPCDDPBM, FHCOGMKFCOD KJLDMPIDMEC)
	{
		if (EIKBPCDDPBM == null)
		{
			return;
		}
		EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Self);
		if (LKPKEOCIFAI.PBKDJDIEMAG.EAICGHMJINL != 0)
		{
			MapField<int, int> mapField = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(LKPKEOCIFAI.PBKDJDIEMAG.EAICGHMJINL)?.NOMENHIKNNL;
			if (mapField != null)
			{
				foreach (KeyValuePair<int, int> item in mapField)
				{
					KPNIDJECOML key = (KPNIDJECOML)item.Key;
					if (!FLMECONOJPA.GPHMCLEADKB(key))
					{
						EIKBPCDDPBM.JAIJAOGNCNJ(key, item.Value, GBCCFMNBJAG.Self);
					}
				}
			}
		}
		if (KJLDMPIDMEC != null && KJLDMPIDMEC.CNKAPIOBDKI != 0)
		{
			MapField<int, int> mapField2 = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(KJLDMPIDMEC.CNKAPIOBDKI)?.NOMENHIKNNL;
			if (mapField2 != null)
			{
				foreach (KeyValuePair<int, int> item2 in mapField2)
				{
					KPNIDJECOML key2 = (KPNIDJECOML)item2.Key;
					if (!FLMECONOJPA.GPHMCLEADKB(key2))
					{
						EIKBPCDDPBM.GOOCEJGEMHE(key2, item2.Value, GBCCFMNBJAG.Self);
					}
				}
			}
		}
		EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Self);
	}

	public static void LJJHHNFMNKG(this GKHHCDKDIPB EIKBPCDDPBM, FALEJFKFJAB FOKCCMBPPMC)
	{
		if (EIKBPCDDPBM == null || FOKCCMBPPMC == null)
		{
			return;
		}
		EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Team);
		EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Self);
		EIKBPCDDPBM.ACEHJKHILNN(GBCCFMNBJAG.Equip);
		AJMAMPJGHDA aJMAMPJGHDA = FOKCCMBPPMC.CPBCCELOMJJ;
		HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.CKJFLAGPEJK, GLMFNGNOIHJ: true, GBCCFMNBJAG.Team);
		HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.KKIDJCKNJGL, GLMFNGNOIHJ: true, GBCCFMNBJAG.Team);
		HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.CMLGLMLKAID, GLMFNGNOIHJ: true, GBCCFMNBJAG.Team);
		foreach (KeyValuePair<uint, AJMAMPJGHDA> item in FOKCCMBPPMC.BGHMKINCFNF)
		{
			AJMAMPJGHDA value = item.Value;
			if (value != null)
			{
				HMJAPNGHPDI(EIKBPCDDPBM, value.MOGHJPFIGFM, GLMFNGNOIHJ: true, GBCCFMNBJAG.Team);
				HMJAPNGHPDI(EIKBPCDDPBM, value.BEODMKOFLMC, GLMFNGNOIHJ: true, GBCCFMNBJAG.Team);
			}
		}
		HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.CKJFLAGPEJK, GLMFNGNOIHJ: false, GBCCFMNBJAG.Self);
		HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.KKIDJCKNJGL, GLMFNGNOIHJ: false, GBCCFMNBJAG.Self);
		if (aJMAMPJGHDA != null)
		{
			HMJAPNGHPDI(EIKBPCDDPBM, aJMAMPJGHDA.MOGHJPFIGFM, GLMFNGNOIHJ: false, GBCCFMNBJAG.Self);
		}
		HMJAPNGHPDI(EIKBPCDDPBM, FOKCCMBPPMC.CMLGLMLKAID, GLMFNGNOIHJ: false, GBCCFMNBJAG.Equip);
		if (aJMAMPJGHDA != null)
		{
			HMJAPNGHPDI(EIKBPCDDPBM, aJMAMPJGHDA.BEODMKOFLMC, GLMFNGNOIHJ: false, GBCCFMNBJAG.Equip);
		}
		EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Team);
		EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Self);
	}

	public static void MELHDDMJDNE(this GKHHCDKDIPB EIKBPCDDPBM, uint MBKLPKFJMGO, uint AFIKMHMFPLF)
	{
		if (MBKLPKFJMGO != 0)
		{
			HEPMAGOLCHF dataById = LKPKEOCIFAI.HJIKGGKBGBA.GetDataById(MBKLPKFJMGO);
			if (dataById != null && dataById.LKLENEPAPNF != 0)
			{
				MapField<int, int> mapField = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(dataById.LKLENEPAPNF)?.NOMENHIKNNL;
				if (mapField != null)
				{
					foreach (KeyValuePair<int, int> item in mapField)
					{
						EIKBPCDDPBM.GOOCEJGEMHE((KPNIDJECOML)item.Key, item.Value);
					}
				}
			}
		}
		if (AFIKMHMFPLF == 0)
		{
			return;
		}
		FIAEKJIIFHN dataById2 = LKPKEOCIFAI.JPBCJCMJGHO.GetDataById(AFIKMHMFPLF);
		if (dataById2 == null || dataById2.LKOOGOFPMLL == 0)
		{
			return;
		}
		MapField<int, int> mapField2 = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(dataById2.LKOOGOFPMLL)?.NOMENHIKNNL;
		if (mapField2 == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item2 in mapField2)
		{
			EIKBPCDDPBM.GOOCEJGEMHE((KPNIDJECOML)item2.Key, item2.Value);
		}
	}

	public static void JMNEHLINMEB(this GKHHCDKDIPB EIKBPCDDPBM, IJJCGHOAMOD KJLDMPIDMEC, int GOGJIKLCEGG, int HELEKOAGNHP)
	{
		if (EIKBPCDDPBM == null || KJLDMPIDMEC == null || KJLDMPIDMEC.CBFPNKJJKLB == 0)
		{
			return;
		}
		FEFLNFPDAKK dataById = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(KJLDMPIDMEC.CBFPNKJJKLB);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.NOMENHIKNNL.OMLJOLDNBOE.Count; i++)
		{
			EIKBPCDDPBM.GOOCEJGEMHE((KPNIDJECOML)dataById.NOMENHIKNNL.OMLJOLDNBOE[i], dataById.NOMENHIKNNL.DNKINNAGKKE[i], GBCCFMNBJAG.Equip);
		}
		if (GOGJIKLCEGG <= 0 || HELEKOAGNHP <= 0)
		{
			return;
		}
		uint num = ((KJLDMPIDMEC.HPFPHIKHJDO == 0) ? 1u : KJLDMPIDMEC.HPFPHIKHJDO);
		MAKNBBCPLMP dataById2 = LKPKEOCIFAI.LJAFJDAHGJK.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		float eOMNKKLHHGN = (float)GOGJIKLCEGG / (float)HELEKOAGNHP * 100f;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			AOHIOLJFJNL dataById3 = LKPKEOCIFAI.GBDNILCIOGC.GetDataById(item);
			if (dataById3 != null && FMDCHNMOJJI(dataById3.NPJDNDKOGMG, eOMNKKLHHGN))
			{
				CIOMPKKJDAF(EIKBPCDDPBM, dataById.NOMENHIKNNL, (int)dataById3.FJGECCEGDEG);
			}
		}
	}

	public static void LKJAPMHELFF(this GKHHCDKDIPB EIKBPCDDPBM, LIMBDEPPAPB[] CDLJNFDMLKC)
	{
		if (EIKBPCDDPBM != null && CDLJNFDMLKC != null)
		{
			for (int i = 0; i < CDLJNFDMLKC.Length; i++)
			{
				EIKBPCDDPBM.LKJAPMHELFF(CDLJNFDMLKC[i]);
			}
		}
	}

	public static void MLDOOPPDFLM(this GKHHCDKDIPB EIKBPCDDPBM, uint KEDINFICMPH)
	{
		if (EIKBPCDDPBM == null || KEDINFICMPH == 0)
		{
			return;
		}
		MapField<int, int> mapField = LKPKEOCIFAI.BFABIIKGDKG.GetDataById(KEDINFICMPH)?.NOMENHIKNNL;
		bool flag = false;
		if (mapField != null)
		{
			foreach (KeyValuePair<int, int> item in mapField)
			{
				KPNIDJECOML key = (KPNIDJECOML)item.Key;
				if (FLMECONOJPA.GPHMCLEADKB(key))
				{
					flag = true;
				}
				EIKBPCDDPBM.GOOCEJGEMHE(key, item.Value);
			}
		}
		if (flag)
		{
			EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Team);
		}
		EIKBPCDDPBM.CIOAAHLFPML(GBCCFMNBJAG.Self);
	}

	public static void JMNEHLINMEB(this GKHHCDKDIPB EIKBPCDDPBM, RepeatedField<NJEDNGHNLKB> DNKHDEPEDNJ)
	{
		if (EIKBPCDDPBM == null || DNKHDEPEDNJ == null)
		{
			return;
		}
		foreach (NJEDNGHNLKB item in DNKHDEPEDNJ)
		{
			if (item != null && item.LPPNHNIELOA != 0)
			{
				IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(item.LPPNHNIELOA);
				if (dataById != null)
				{
					EIKBPCDDPBM.JMNEHLINMEB(dataById, item.PEHCALJNMGF?.FGJNLDPGLHB ?? 0, item.PEHCALJNMGF?.ODKBLGEPPDD ?? 0);
				}
			}
		}
	}

	public static void NMIDFDIBJOA(this GKHHCDKDIPB EIKBPCDDPBM, AFNLIALJFKH KJLDMPIDMEC)
	{
		if (EIKBPCDDPBM != null && KJLDMPIDMEC != null)
		{
			(KPNIDJECOML, Func<AFNLIALJFKH, uint>)[] fPDBAKAJCPC = LKPOBPIDKMI.FPDBAKAJCPC;
			for (int i = 0; i < fPDBAKAJCPC.Length; i++)
			{
				var (pAPJDGEPNMB, func) = fPDBAKAJCPC[i];
				EIKBPCDDPBM.JAIJAOGNCNJ(pAPJDGEPNMB, (int)func(KJLDMPIDMEC), GBCCFMNBJAG.Equip);
			}
		}
	}

	public static void LKJAPMHELFF(this GKHHCDKDIPB EIKBPCDDPBM, LIMBDEPPAPB KCDOBDOGAND)
	{
		if (EIKBPCDDPBM == null || !KCDOBDOGAND.AFFJPPPMDLD)
		{
			return;
		}
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(KCDOBDOGAND.LPPNHNIELOA);
		if (dataById == null || dataById.CBFPNKJJKLB == 0)
		{
			return;
		}
		MMADDGJMDOH dataById2 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.CBFPNKJJKLB);
		if (dataById2 == null)
		{
			return;
		}
		for (int i = 0; i < dataById2.NOMENHIKNNL.OMLJOLDNBOE.Count; i++)
		{
			EIKBPCDDPBM.GOOCEJGEMHE((KPNIDJECOML)dataById2.NOMENHIKNNL.OMLJOLDNBOE[i], dataById2.NOMENHIKNNL.DNKINNAGKKE[i], GBCCFMNBJAG.Equip);
		}
		if (KCDOBDOGAND.FGJNLDPGLHB <= 0 || KCDOBDOGAND.ODKBLGEPPDD <= 0)
		{
			return;
		}
		uint num = ((dataById.HPFPHIKHJDO == 0) ? 1u : dataById.HPFPHIKHJDO);
		FAJCNDCKCCA dataById3 = LKPKEOCIFAI.KCEMLCBOLPA.GetDataById(num);
		if (dataById3 == null)
		{
			return;
		}
		float eOMNKKLHHGN = (float)KCDOBDOGAND.FGJNLDPGLHB / (float)KCDOBDOGAND.ODKBLGEPPDD * 100f;
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			AFGHFJBCMNJ dataById4 = LKPKEOCIFAI.DDAELCMFCIE.GetDataById(item);
			if (dataById4 != null && FMDCHNMOJJI(dataById4.NPJDNDKOGMG, eOMNKKLHHGN))
			{
				FMGHHLHBHHJ(EIKBPCDDPBM, dataById2.NOMENHIKNNL, dataById4.FJGECCEGDEG);
			}
		}
	}

	private static void FMGHHLHBHHJ(GKHHCDKDIPB EIKBPCDDPBM, BNCGODHBJKK HJJFAFPGAKA, JHCFGJPMEPJ JPOFMKKLNHO)
	{
		if (HJJFAFPGAKA == null || JPOFMKKLNHO == null || JPOFMKKLNHO.OMLJOLDNBOE == null || JPOFMKKLNHO.DNKINNAGKKE == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(HJJFAFPGAKA.OMLJOLDNBOE.Count);
		int num = Math.Min(HJJFAFPGAKA.OMLJOLDNBOE.Count, HJJFAFPGAKA.DNKINNAGKKE.Count);
		for (int i = 0; i < num; i++)
		{
			dictionary.set_Item(HJJFAFPGAKA.OMLJOLDNBOE[i], HJJFAFPGAKA.DNKINNAGKKE[i]);
		}
		int num2 = Math.Min(JPOFMKKLNHO.OMLJOLDNBOE.Count, JPOFMKKLNHO.DNKINNAGKKE.Count);
		for (int j = 0; j < num2; j++)
		{
			int num3 = (int)JPOFMKKLNHO.OMLJOLDNBOE[j];
			if (dictionary.TryGetValue(num3, out var value))
			{
				KPNIDJECOML pAPJDGEPNMB = (KPNIDJECOML)num3;
				int num4 = OJOFMKEJNNG(pAPJDGEPNMB, value, (int)JPOFMKKLNHO.DNKINNAGKKE[j]);
				if (num4 != 0)
				{
					EIKBPCDDPBM.GOOCEJGEMHE(pAPJDGEPNMB, num4, GBCCFMNBJAG.Equip);
				}
			}
		}
	}

	private static int OJOFMKEJNNG(KPNIDJECOML PAPJDGEPNMB, int IDPNPHKPLCG, int AIJFCOCOIDE)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ > 4)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ > 4)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: Unknown opcode: 0xCE*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
