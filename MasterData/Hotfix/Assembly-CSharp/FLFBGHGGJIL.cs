using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class FLFBGHGGJIL : FFKENNGPGKI
{
	[CompilerGenerated]
	private sealed class HOJMPHPBGEF
	{
		public FLFBGHGGJIL _003C_003E4__this;

		public uint spotId;

		internal void JAPNHGFLNOC(object _)
		{
			_003C_003E4__this.BIACAHMJLOB = null;
			if (EPFAKANPPBH.HDGILPEIDIH(spotId))
			{
				LoggerHelper.Info($"[LobbyTutorial] WaitForInput 到达锚点 spotId={spotId}");
				_003C_003E4__this.BEJCPGFKLNF();
			}
			else
			{
				_003C_003E4__this.IADHMJNIKBO(spotId);
			}
		}

		public HOJMPHPBGEF()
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

	private uint JALLABMKLEP;

	private uint KNLCMIBOMCK;

	private AJKNCHEJGEA BIACAHMJLOB;

	private AJKNCHEJGEA BFGOKNLMGEN;

	private AJKNCHEJGEA NDEKAHCGBNJ;

	private bool PJJNEHKJCDB;

	private EBALAKAHFCL NPNFJPEGIIC;

	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[CompilerGenerated]
	private void EHGMCBKDCIP(bool PBNADOHGNCL)
	{
		LoggerHelper.Info($"[LobbyTutorial] StartSystemTutorialGroup result={PBNADOHGNCL}, uiGroupId={KNLCMIBOMCK}");
		if (!PBNADOHGNCL)
		{
			LoggerHelper.Error($"[LobbyTutorial] 启动 UI 引导失败 uiGroupId={KNLCMIBOMCK}");
			KJPPLLIEHBG(PLDNADKNAIA: false);
		}
	}

	private bool PAELDHNENCP(EBALAKAHFCL PAPJDGEPNMB)
	{
		if ((PAPJDGEPNMB & NPNFJPEGIIC) != 0)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0f, (object NAPOICNDPCB) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE5*/;
			});
			return true;
		}
		return false;
	}

	protected override void HPEMFOAJBLD()
	{
		if (JPOCADNPBHI.AEFGIBDDDPM.Count >= 3 && JPOCADNPBHI.AEFGIBDDDPM[2] != 0)
		{
			uint num = JPOCADNPBHI.AEFGIBDDDPM[2];
			CCIMOKNGOOC dataById = LKPKEOCIFAI.JGHDGJBLDNA.GetDataById(num);
			if (dataById != null && uint.TryParse(dataById.BGHNGDJOPPC, out var result) && result != 0)
			{
				if (EPFAKANPPBH.HDGILPEIDIH(result))
				{
					BEJCPGFKLNF();
					return;
				}
				LoggerHelper.Info($"[LobbyTutorial] WaitForInput 等待锚点: spotId={result}");
				HKGCFKIJOPB(result);
				return;
			}
		}
		BEJCPGFKLNF();
	}

	private void NEIPDKJJIAC(EBALAKAHFCL NPNFJPEGIIC)
	{
		KHLNNDIIKFC kHLNNDIIKFC = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr?.DPNAMPEBAKL;
		if (kHLNNDIIKFC == null)
		{
			KJPPLLIEHBG(PLDNADKNAIA: false);
			return;
		}
		this.NPNFJPEGIIC = NPNFJPEGIIC;
		PJJNEHKJCDB = true;
		kHLNNDIIKFC.JGMHBDFODND(PDDDDAPJKJM.LobbyTutorialWaitInput, EBALAKAHFCL.All, PAELDHNENCP);
	}

	private void IADHMJNIKBO(uint GHBFIPLHELO)
	{
		HOJMPHPBGEF CS_0024_003C_003E8__locals8 = new HOJMPHPBGEF();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.spotId = GHBFIPLHELO;
		BIACAHMJLOB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object _) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.BIACAHMJLOB = null;
			if (EPFAKANPPBH.HDGILPEIDIH(CS_0024_003C_003E8__locals8.spotId))
			{
				LoggerHelper.Info($"[LobbyTutorial] WaitForInput 到达锚点 spotId={CS_0024_003C_003E8__locals8.spotId}");
				CS_0024_003C_003E8__locals8._003C_003E4__this.BEJCPGFKLNF();
			}
			else
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.IADHMJNIKBO(CS_0024_003C_003E8__locals8.spotId);
			}
		});
	}

	private void FHNCNLAPBCD()
	{
		Singleton<POIKMNKBCAF>.Instance.ODLINCHEKNG(KNLCMIBOMCK, (bool PBNADOHGNCL) =>
		{
			LoggerHelper.Info($"[LobbyTutorial] StartSystemTutorialGroup result={PBNADOHGNCL}, uiGroupId={KNLCMIBOMCK}");
			if (!PBNADOHGNCL)
			{
				LoggerHelper.Error($"[LobbyTutorial] 启动 UI 引导失败 uiGroupId={KNLCMIBOMCK}");
				KJPPLLIEHBG(PLDNADKNAIA: false);
			}
		});
	}

	[CompilerGenerated]
	private void DOIJEGBJFGA(object NAPOICNDPCB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE5*/;
	}

	private void BEJCPGFKLNF()
	{
		INNEGEABOHF dataById = LKPKEOCIFAI.EFKFNOOGPNI.GetDataById(JALLABMKLEP);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] WaitForInput: 找不到 InputActionData id={JALLABMKLEP}");
			KJPPLLIEHBG(PLDNADKNAIA: false);
			return;
		}
		LoggerHelper.Info($"[LobbyTutorial] WaitForInput: inputTypeId={JALLABMKLEP}, uiGroupId={KNLCMIBOMCK}, inputType={dataById.PLACILCFEGI}");
		switch ((IFOLBLEANCO)dataById.PLACILCFEGI)
		{
		case IFOLBLEANCO.Move:
			NEIPDKJJIAC(EBALAKAHFCL.Move);
			FHNCNLAPBCD();
			break;
		case IFOLBLEANCO.Camera:
			NEIPDKJJIAC(EBALAKAHFCL.CameraRotate | EBALAKAHFCL.CameraZoom);
			FHNCNLAPBCD();
			break;
		case IFOLBLEANCO.FKey:
			NEIPDKJJIAC(EBALAKAHFCL.FKey);
			FHNCNLAPBCD();
			break;
		case IFOLBLEANCO.Timer:
			LPAOOJHJBPJ();
			BFGOKNLMGEN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)dataById.FHGFCABIMMN / 1000f, (object NAPOICNDPCB) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE5*/;
			});
			break;
		default:
			LoggerHelper.Error($"[LobbyTutorial] WaitForInput: 不支持的输入类型 {dataById.PLACILCFEGI}");
			KJPPLLIEHBG(PLDNADKNAIA: false);
			break;
		}
	}

	private void HKGCFKIJOPB(uint GHBFIPLHELO)
	{
		IADHMJNIKBO(GHBFIPLHELO);
	}

	public override void OFCHJEBIIKP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}

	private void OEIOEHBHBIF()
	{
		ILJJGJCGHAH();
		Singleton<POIKMNKBCAF>.Instance.PGAMNHBIHCO(KNLCMIBOMCK);
		NDEKAHCGBNJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object NAPOICNDPCB) =>
		{
			KJPPLLIEHBG(PLDNADKNAIA: true);
		});
	}

	[CompilerGenerated]
	private void BHKBDBIONBF(object NAPOICNDPCB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE5*/;
	}

	private void BHAEOCEKPLG()
	{
		ILJJGJCGHAH();
		BIACAHMJLOB?.OFCHJEBIIKP();
		BIACAHMJLOB = null;
		BFGOKNLMGEN?.OFCHJEBIIKP();
		BFGOKNLMGEN = null;
		NDEKAHCGBNJ?.OFCHJEBIIKP();
		NDEKAHCGBNJ = null;
	}

	protected override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}

	[CompilerGenerated]
	private void DELDDJHFBKO(object NAPOICNDPCB)
	{
		KJPPLLIEHBG(PLDNADKNAIA: true);
	}

	protected override void FAGHHFMMNLH()
	{
		JALLABMKLEP = JPOCADNPBHI.AEFGIBDDDPM[0];
		KNLCMIBOMCK = ((JPOCADNPBHI.AEFGIBDDDPM.Count >= 2) ? JPOCADNPBHI.AEFGIBDDDPM[1] : 0u);
	}

	private void ILJJGJCGHAH()
	{
		if (PJJNEHKJCDB)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr?.DPNAMPEBAKL?.AHCPHMNBJIM(PDDDDAPJKJM.LobbyTutorialWaitInput);
			PJJNEHKJCDB = false;
		}
	}

	private void KJPPLLIEHBG(bool PLDNADKNAIA)
	{
		ILJJGJCGHAH();
		BFGOKNLMGEN?.OFCHJEBIIKP();
		BFGOKNLMGEN = null;
		NDEKAHCGBNJ?.OFCHJEBIIKP();
		NDEKAHCGBNJ = null;
		PEFMBBAICOH(PLDNADKNAIA);
	}

	private void LPAOOJHJBPJ()
	{
		KHLNNDIIKFC kHLNNDIIKFC = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr?.DPNAMPEBAKL;
		if (kHLNNDIIKFC == null)
		{
			KJPPLLIEHBG(PLDNADKNAIA: false);
			return;
		}
		PJJNEHKJCDB = true;
		kHLNNDIIKFC.JGMHBDFODND(PDDDDAPJKJM.LobbyTutorialWaitInput, EBALAKAHFCL.All);
	}
}
