using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class GuildWar_LD_Debug : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class BIAOHOGJGDL
	{
		public GGCJNLGIJMO lastPhase;

		public AJKNCHEJGEA timer;

		public BIAOHOGJGDL()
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

		internal void HLNLGCFJJNB(object o)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long num2 = lastPhase.GINCOJIAGKC - num;
			LoggerHelper.Info($"[GuildWar] {num2}s后过期");
			if (num2 <= 0)
			{
				LoggerHelper.Error("[GuildWar] 过期");
				timer?.OFCHJEBIIKP();
			}
		}
	}

	public static GuildWar_LD_Debug Instance;

	public float StepDialogLastSecond = 2f;

	public float ForceDialogLastSecond = 2f;

	public List<uint> UnlockedStoryList = new List<uint> { 101001u, 101001u };

	public List<uint> UnlockedStoryPartsList = new List<uint> { 1000001u, 1000002u, 1000003u };

	public bool DoTest;

	[SerializedField]
	public uint StoryPlanId;

	public uint AvgId;

	public static void KMDPAGNLBJJ()
	{
		BIAOHOGJGDL CS_0024_003C_003E8__locals8 = new BIAOHOGJGDL();
		CS_0024_003C_003E8__locals8.lastPhase = Singleton<DJPFBGFCPHG>.Instance.PCBOBAOHPLA();
		if (CS_0024_003C_003E8__locals8.lastPhase == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.lastPhase.OLHCEDOOEKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + 5;
		CS_0024_003C_003E8__locals8.timer = null;
		int jJPNBBMLPBG = (int)(CS_0024_003C_003E8__locals8.lastPhase.GINCOJIAGKC - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		CS_0024_003C_003E8__locals8.timer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long num2 = CS_0024_003C_003E8__locals8.lastPhase.GINCOJIAGKC - num;
			LoggerHelper.Info($"[GuildWar] {num2}s后过期");
			if (num2 <= 0)
			{
				LoggerHelper.Error("[GuildWar] 过期");
				CS_0024_003C_003E8__locals8.timer?.OFCHJEBIIKP();
			}
		}, null, jJPNBBMLPBG);
	}

	public static void KHFGHEOHDCO()
	{
		CBLHNAADKHA.CMOEFJILNKP();
	}

	public static void CFFACLGBAHL()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(200014u, null);
	}

	public static void MIEONGIDFPD()
	{
		Singleton<DJPFBGFCPHG>.Instance.PJOJIILMKMO();
	}

	public void GJMLKHLCNCB()
	{
		CBLHNAADKHA.KCKLPBGIEBI(StoryPlanId, ECPOKAPOICN: true);
	}

	private void Awake()
	{
		Instance = this;
	}

	public static void ECHHEEIODED()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(Singleton<DJPFBGFCPHG>.Instance.OLLNKPHFGLI(), 0);
	}

	public static void DJPDIKCNFOJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarDayRefresh, null, null);
	}

	public static void FJJPOLLBOGH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarDayRefresh, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnPhaseChanged, null, null);
	}

	public static void ILEPGKFNFCI()
	{
		CBLHNAADKHA.ONABOELMJHO();
	}

	public static void KOPEFMIMJMK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnTest, null, null);
	}

	public static void KBLPMMAEALN()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAC*/;
	}

	public static void FMMDEIELDHK()
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0015: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		}
	}

	public void MJCGJPPMLNB()
	{
		LoggerHelper.Info($"Play Avg: {AvgId}");
		KECMOMBLHJL.CJCFMJDCPML(AvgId);
	}

	public static void ODJLNJDFPEN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFactionDetailsPanel, new FPFNFMPMKPD.NBBDOKMFLMC
		{
			EBOCEHBNGFE = 10001u
		});
	}

	public static void OGOHIBGOOPJ()
	{
		ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
		foreach (uint item in LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD.OEHOAGIEBKF).BJHIGAPDGBP)
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"{Singleton<DJPFBGFCPHG>.Instance.OIJFLAJCFAN}_{item}", 0);
		}
	}
}
