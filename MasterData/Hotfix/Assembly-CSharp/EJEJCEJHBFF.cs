using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class EJEJCEJHBFF
{
	[CompilerGenerated]
	private sealed class DAPMNALOONE
	{
		public EJEJCEJHBFF _003C_003E4__this;

		public float seconds;

		internal void DHHAMHBEFBM(object _)
		{
			_003C_003E4__this.DGPCLNNBAOA = null;
			LoggerHelper.Error($"[LobbyTutorial][Page] 执行超时 page={_003C_003E4__this.DDDBJCFCICI}, type={_003C_003E4__this.LMGLGGLMFDE?.PGCPEMEDFHF}, timeout={seconds}s → 判本页失败");
			_003C_003E4__this.MAFCOOCCNNC(PLDNADKNAIA: false);
		}

		public DAPMNALOONE()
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

	private JKIOFIHLLOL JAIKLGNMEIN = new JKIOFIHLLOL();

	private uint DDDBJCFCICI;

	private BIPLIABKCJG FFFJLFFBILD;

	private FFKENNGPGKI LMGLGGLMFDE;

	private AJKNCHEJGEA EJGCOLHEKKL;

	private AJKNCHEJGEA DGPCLNNBAOA;

	private Action<bool> NBMEINEPCOJ;

	private Action IMBKIJDAKPD;

	public void GCOIBHGFMOC()
	{
		EJGCOLHEKKL?.OFCHJEBIIKP();
		EJGCOLHEKKL = null;
		IMBKIJDAKPD = null;
		DGPCLNNBAOA?.OFCHJEBIIKP();
		DGPCLNNBAOA = null;
		if (FFFJLFFBILD != null)
		{
			FFFJLFFBILD.CMCICNKIAHA();
			FFFJLFFBILD.DAOGJCLONCI(BIEJFCIAEID);
			FFFJLFFBILD = null;
		}
		if (LMGLGGLMFDE != null)
		{
			LMGLGGLMFDE.OFCHJEBIIKP();
			JAIKLGNMEIN.NFMKKCMPBDE(LMGLGGLMFDE);
			LMGLGGLMFDE = null;
		}
		JAIKLGNMEIN.GCOIBHGFMOC();
	}

	private void INMAEGGHODB()
	{
		DAPMNALOONE CS_0024_003C_003E8__locals9 = new DAPMNALOONE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.seconds = ((LMGLGGLMFDE != null) ? LMGLGGLMFDE.FHGIFFCLNHN : 0f);
		if (CS_0024_003C_003E8__locals9.seconds > 0f)
		{
			DGPCLNNBAOA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals9.seconds, (object _) =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.DGPCLNNBAOA = null;
				LoggerHelper.Error($"[LobbyTutorial][Page] 执行超时 page={CS_0024_003C_003E8__locals9._003C_003E4__this.DDDBJCFCICI}, type={CS_0024_003C_003E8__locals9._003C_003E4__this.LMGLGGLMFDE?.PGCPEMEDFHF}, timeout={CS_0024_003C_003E8__locals9.seconds}s → 判本页失败");
				CS_0024_003C_003E8__locals9._003C_003E4__this.MAFCOOCCNNC(PLDNADKNAIA: false);
			});
		}
	}

	private void AHNDLOACHEB()
	{
		try
		{
			LoggerHelper.Info($"[LobbyTutorial][Action] 执行动作 type={LMGLGGLMFDE.PGCPEMEDFHF}, page={DDDBJCFCICI}");
			LMGLGGLMFDE.IBFNLPOKECA(MAFCOOCCNNC, IMBKIJDAKPD);
			INMAEGGHODB();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[LobbyTutorial][Action] 执行异常 page={DDDBJCFCICI}\n{arg}");
			MAFCOOCCNNC(PLDNADKNAIA: false);
		}
	}

	[CompilerGenerated]
	private void NAHJIBNLICD(object NAPOICNDPCB)
	{
		EJGCOLHEKKL = null;
		MKIFEEFCOBK();
	}

	private void BIEJFCIAEID()
	{
		FFFJLFFBILD.CMCICNKIAHA();
		FFFJLFFBILD.DAOGJCLONCI(BIEJFCIAEID);
		FFFJLFFBILD = null;
		AHNDLOACHEB();
	}

	private void MKIFEEFCOBK()
	{
		if (FFFJLFFBILD == null)
		{
			AHNDLOACHEB();
			return;
		}
		LoggerHelper.Info($"[LobbyTutorial][Page] 等待执行条件 page={DDDBJCFCICI}");
		FFFJLFFBILD.IKPFCPJJHAA(BIEJFCIAEID);
		FFFJLFFBILD.AOHFNECFOOE();
	}

	public void DGFCIHCNDKP(uint DDDBJCFCICI, LICEBHBMGND PHCODAGHAGI, Action<bool> MALDIKPLAAO, Action IMBKIJDAKPD = null)
	{
		this.DDDBJCFCICI = DDDBJCFCICI;
		NBMEINEPCOJ = MALDIKPLAAO;
		this.IMBKIJDAKPD = IMBKIJDAKPD;
		HNPDBOFHFHA dataById = LKPKEOCIFAI.DKELLAFCEJP.GetDataById(DDDBJCFCICI);
		FFFJLFFBILD = JAIKLGNMEIN.AKPGHKELOPP(dataById);
		LMGLGGLMFDE = JAIKLGNMEIN.JNMFOKPFGNO(dataById, PHCODAGHAGI);
		if (LMGLGGLMFDE == null)
		{
			LoggerHelper.Error($"[LobbyTutorial][Action] 创建失败(配置无效) page={DDDBJCFCICI}");
			MAFCOOCCNNC(PLDNADKNAIA: false);
			return;
		}
		float num = ((dataById.LDFDKFBCNIF != 0) ? ((float)dataById.LDFDKFBCNIF / 1000f) : 0f);
		if (num > 0f)
		{
			LoggerHelper.Info($"[LobbyTutorial][Page] 延迟执行 page={DDDBJCFCICI}, delay={num}s");
			EJGCOLHEKKL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object NAPOICNDPCB) =>
			{
				EJGCOLHEKKL = null;
				MKIFEEFCOBK();
			});
		}
		else
		{
			MKIFEEFCOBK();
		}
	}

	private void MAFCOOCCNNC(bool PLDNADKNAIA)
	{
		LoggerHelper.Info($"[LobbyTutorial][Page] 页结束 page={DDDBJCFCICI}, result={PLDNADKNAIA}");
		IMBKIJDAKPD = null;
		DGPCLNNBAOA?.OFCHJEBIIKP();
		DGPCLNNBAOA = null;
		if (FFFJLFFBILD != null)
		{
			FFFJLFFBILD.CMCICNKIAHA();
			FFFJLFFBILD.DAOGJCLONCI(BIEJFCIAEID);
			FFFJLFFBILD = null;
		}
		if (LMGLGGLMFDE != null)
		{
			JAIKLGNMEIN.NFMKKCMPBDE(LMGLGGLMFDE);
			LMGLGGLMFDE = null;
		}
		NBMEINEPCOJ?.Invoke(PLDNADKNAIA);
	}
}
