using Google.Protobuf.Collections;

public static class LHOFPPHGCPB
{
	public const string JCJJBHMIBMJ = "DzAdv";

	private static bool HCFPANKEFON(ref MANAIJCFABP OCFBLDEJHNK, uint FOOPLJMAJNO)
	{
		if (OCFBLDEJHNK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("TryAddScenarioData outScenarioData is null");
			return false;
		}
		GCOELBCJNGM dataById = LKPKEOCIFAI.ICHGFPBHBIM.GetDataById(FOOPLJMAJNO, ignoreEmpty: true);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("DarkzoneDialogueData 无法找到  dialogId = {0}", FOOPLJMAJNO);
			return false;
		}
		HIGDLDHKHIP hIGDLDHKHIP = HIGDLDHKHIP.GNNEINKJMEB(dataById.JODGEBBLBDG.ToString());
		OCFBLDEJHNK.FPGIGCKCDBB(hIGDLDHKHIP);
		for (uint num = dataById.JODGEBBLBDG; num != 0; num = dataById.NEBFMEDGJEL)
		{
			dataById = LKPKEOCIFAI.ICHGFPBHBIM.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				break;
			}
			hIGDLDHKHIP.FMGANJANJPF(ODCMOLPBCKH.DCCMILCJOLL(JPKBLHJDOAI.MEKONCAOKFG(dataById.NOCHBLGHJJB), JPKBLHJDOAI.MEKONCAOKFG(dataById.HLEDPDKCLHA)));
			RepeatedField<uint> repeatedField = dataById.MPEGPMCKCGB;
			if (repeatedField != null && repeatedField.Count > 0)
			{
				int num2 = 0;
				foreach (uint item in repeatedField)
				{
					GCOELBCJNGM dataById2 = LKPKEOCIFAI.ICHGFPBHBIM.GetDataById(item, ignoreEmpty: true);
					if (dataById2 != null)
					{
						hIGDLDHKHIP.FMGANJANJPF(ODCMOLPBCKH.JPBIIEKIBBE(dataById2.NEBFMEDGJEL.ToString(), JPKBLHJDOAI.MEKONCAOKFG(dataById2.NOCHBLGHJJB)));
						if (!HCFPANKEFON(ref OCFBLDEJHNK, dataById2.NEBFMEDGJEL))
						{
							return false;
						}
						num2++;
					}
				}
				if (num2 > 0)
				{
					break;
				}
			}
		}
		hIGDLDHKHIP.FMGANJANJPF(ODCMOLPBCKH.OBFCIMFGLFH());
		return true;
	}

	private static MANAIJCFABP HMNLHIAKADH()
	{
		MANAIJCFABP mANAIJCFABP = new MANAIJCFABP();
		string text = "DzAdv";
		if (!mANAIJCFABP.HNAKEFLJINN(text, out var IAODALOHIHI))
		{
			IAODALOHIHI = PHBLMNHEHAD.EHALGAMJGMJ(text);
			mANAIJCFABP.ACCAGLNMMJF(IAODALOHIHI);
			IAODALOHIHI.HPLHLCNIMNI(new AGDMJDFFLHG());
		}
		return mANAIJCFABP;
	}

	public static bool NNEAILPGLLB(uint BJHIGAPDGBP, out MANAIJCFABP OCFBLDEJHNK)
	{
		GCOELBCJNGM dataById = LKPKEOCIFAI.ICHGFPBHBIM.GetDataById(BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("DarkZoneDialogueData 无法找到  dialogId = {0}", BJHIGAPDGBP);
			OCFBLDEJHNK = null;
			return false;
		}
		if (dataById.KAGLPGPKCOF == BAPGNKBOKFI.SelectContent)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"起始对话不能是 选择项 id = {dataById.JODGEBBLBDG} ");
			OCFBLDEJHNK = null;
			return false;
		}
		OCFBLDEJHNK = HMNLHIAKADH();
		return HCFPANKEFON(ref OCFBLDEJHNK, BJHIGAPDGBP);
	}

	private static bool FPGIGCKCDBB(this MANAIJCFABP IDADMCFELPL, HIGDLDHKHIP CPMNKBDHNEI)
	{
		if (CPMNKBDHNEI == null)
		{
			return false;
		}
		if (!IDADMCFELPL.HNAKEFLJINN("DzAdv", out var IAODALOHIHI))
		{
			return false;
		}
		AGDMJDFFLHG aGDMJDFFLHG = IAODALOHIHI.IENCFNLFOKD();
		if (aGDMJDFFLHG == null)
		{
			return false;
		}
		aGDMJDFFLHG.FPGIGCKCDBB(CPMNKBDHNEI);
		return true;
	}

	private static bool FMGANJANJPF(this HIGDLDHKHIP JLOIEDIEABO, IFNCGGPMOJH NOKFLIKKJAF)
	{
		if (NOKFLIKKJAF == null || NOKFLIKKJAF.ACICCCDGLIF())
		{
			return false;
		}
		JLOIEDIEABO.LBPOADKAFHA.Add(new GPHNGNDLJBD(JLOIEDIEABO, NOKFLIKKJAF));
		return true;
	}
}
