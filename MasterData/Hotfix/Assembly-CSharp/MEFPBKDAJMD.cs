using System;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class MEFPBKDAJMD
{
	public enum NNELMJONOFM
	{
		VoiceType1,
		VoiceType2,
		VoiceType3,
		VoiceType4
	}

	public enum BEGKKMIBJGC
	{
		Voice,
		Action,
		WhiteNoise,
		BGM
	}

	public enum MPOAMJCDAAC
	{
		Accompany,
		Sleep,
		User
	}

	public const string BLLLEPLCNFJ = "ASMRAudioSetting";

	public static void NPECHLPJMEN(MPOAMJCDAAC OHONBAIHFMB)
	{
		PGCDLFJOLEL.IAJOODHADFC("ASMRAudioSetting_volumeParameter", OHONBAIHFMB.ToString());
	}

	public static MPOAMJCDAAC KKOMPNAKGDB()
	{
		string mDODOCLDJJO = "ASMRAudioSetting_volumeParameter";
		if (PGCDLFJOLEL.LJKDKLIKALA(mDODOCLDJJO))
		{
			Enum.TryParse<MPOAMJCDAAC>(PGCDLFJOLEL.IEHPKLPNECJ(mDODOCLDJJO), ignoreCase: true, out var result);
			return result;
		}
		return MPOAMJCDAAC.User;
	}

	public static void GNPHPEELAOF(uint GLMHFKJLMDP)
	{
		foreach (uint item in LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(GLMHFKJLMDP).MHEGKKDEMMK)
		{
			uint num = MEEBMGBABJH(item);
			if (num != 0)
			{
				MMHILNIKDAM(num);
				continue;
			}
			LKIICGIDLKP dataById = LKPKEOCIFAI.CFADHGGIJPN.GetDataById(item);
			BELCCNIGFLE(dataById.IHCHOJFOAAJ, dataById.DKDMGMGNEEB);
			MMHILNIKDAM(dataById.DKDMGMGNEEB);
		}
	}

	public static void KAALOGBKGHE(BEGKKMIBJGC MBICEBBJEGC, float IMBDBDFDNLH)
	{
		GameSettingConfig.SetFloat(string.Format("{0}_{1}_{2}", Singleton<AccountNetCmdHandler>.Instance.GetUID(), "ASMRAudioSetting", MBICEBBJEGC), IMBDBDFDNLH);
	}

	public static void BELCCNIGFLE(uint NDJODELPCEN, uint CFOJAGIBLJB)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(string.Format("{0}_effectAudio_{1}", "ASMRAudioSetting", NDJODELPCEN), (int)CFOJAGIBLJB);
	}

	public MEFPBKDAJMD()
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

	public static uint MEEBMGBABJH(uint NDJODELPCEN)
	{
		string mDODOCLDJJO = string.Format("{0}_effectAudio_{1}", "ASMRAudioSetting", NDJODELPCEN);
		if (PGCDLFJOLEL.LJKDKLIKALA(mDODOCLDJJO))
		{
			return (uint)PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO);
		}
		return 0u;
	}

	public static void MMHILNIKDAM(uint CFOJAGIBLJB)
	{
		//IL_0007: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0009: Stack underflow*/ <= 5.2715E-25f)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (short)/*Error near IL_000a: Stack underflow*/;
			/*Error near IL_000a: ldloc 2 (out-of-bounds)*/;
			/*Error near IL_000b: Unknown opcode: 0x24*/;
		}
	}

	public static float PMDPFLCCLKF(BEGKKMIBJGC MBICEBBJEGC)
	{
		string attr = string.Format("{0}_{1}_{2}", Singleton<AccountNetCmdHandler>.Instance.GetUID(), "ASMRAudioSetting", MBICEBBJEGC);
		if (GameSettingConfig.CheckHasAttribute(attr))
		{
			return GameSettingConfig.GetFloat(attr);
		}
		return MBICEBBJEGC switch
		{
			BEGKKMIBJGC.Voice => 1f, 
			BEGKKMIBJGC.Action => 1f, 
			BEGKKMIBJGC.WhiteNoise => 0.5f, 
			BEGKKMIBJGC.BGM => 0.5f, 
			_ => 1f, 
		};
	}

	public static void FMABLJLMCKN(BEGKKMIBJGC MBICEBBJEGC, float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH > 1f)
		{
			IMBDBDFDNLH = 1f;
		}
		switch (MBICEBBJEGC)
		{
		case BEGKKMIBJGC.Voice:
			CriWareAudioController.IMJMPMLPIGE(IMBDBDFDNLH);
			break;
		case BEGKKMIBJGC.Action:
			CriWareAudioController.CBACNPCHFHB(IMBDBDFDNLH);
			break;
		case BEGKKMIBJGC.WhiteNoise:
			CriWareAudioController.HMEOKLLKONE(IMBDBDFDNLH);
			break;
		case BEGKKMIBJGC.BGM:
			CriWareAudioController.AIJHCBIFAHK(IMBDBDFDNLH);
			break;
		}
	}

	public static void AMOOCLJDIKP()
	{
		switch (KKOMPNAKGDB())
		{
		case MPOAMJCDAAC.Accompany:
		{
			RepeatedField<double> repeatedField2 = LKPKEOCIFAI.IHMIGPPBMCB.OFJFKAOMMJJ;
			FMABLJLMCKN(BEGKKMIBJGC.Voice, (float)repeatedField2[0]);
			FMABLJLMCKN(BEGKKMIBJGC.Action, (float)repeatedField2[1]);
			FMABLJLMCKN(BEGKKMIBJGC.WhiteNoise, (float)repeatedField2[2]);
			FMABLJLMCKN(BEGKKMIBJGC.BGM, (float)repeatedField2[3]);
			break;
		}
		case MPOAMJCDAAC.Sleep:
		{
			RepeatedField<double> repeatedField = LKPKEOCIFAI.IHMIGPPBMCB.HAPENKAPOKL;
			FMABLJLMCKN(BEGKKMIBJGC.Voice, (float)repeatedField[0]);
			FMABLJLMCKN(BEGKKMIBJGC.Action, (float)repeatedField[1]);
			FMABLJLMCKN(BEGKKMIBJGC.WhiteNoise, (float)repeatedField[2]);
			FMABLJLMCKN(BEGKKMIBJGC.BGM, (float)repeatedField[3]);
			break;
		}
		case MPOAMJCDAAC.User:
			FMABLJLMCKN(BEGKKMIBJGC.Voice, PMDPFLCCLKF(BEGKKMIBJGC.Voice));
			FMABLJLMCKN(BEGKKMIBJGC.Action, PMDPFLCCLKF(BEGKKMIBJGC.Action));
			FMABLJLMCKN(BEGKKMIBJGC.WhiteNoise, PMDPFLCCLKF(BEGKKMIBJGC.WhiteNoise));
			FMABLJLMCKN(BEGKKMIBJGC.BGM, PMDPFLCCLKF(BEGKKMIBJGC.BGM));
			break;
		}
	}

	public static string FBOIDJEJFNP()
	{
		return KKOMPNAKGDB() switch
		{
			MPOAMJCDAAC.Accompany => HOMJKCMHFCE.OEFJKLGKDEC(800625), 
			MPOAMJCDAAC.Sleep => HOMJKCMHFCE.OEFJKLGKDEC(800626), 
			MPOAMJCDAAC.User => HOMJKCMHFCE.OEFJKLGKDEC(800627), 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(800625), 
		};
	}
}
