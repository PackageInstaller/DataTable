using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;

public class JCAMENHEEDB : FFKENNGPGKI
{
	[CompilerGenerated]
	private sealed class FAOKOPIPPGA
	{
		public NGNCPDILFCJ.EINLFGEEMHA uiParam;

		public FAOKOPIPPGA()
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

		internal void FFGOCPEHGLL(int _)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPlotSelectPanel, uiParam);
		}
	}

	private int NEJIDECLNML;

	private bool CDADJGDCBGG;

	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void OLGJIFIBOHM()
	{
		Singleton<ELCLECKEIGP>.Instance.EIIHFHAJMCL((int _) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40038);
		});
	}

	private unsafe void MINEFPCCJGG()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP((int _) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(ushort*)(nint)/*Error near IL_0005: ldloca 34 (out-of-bounds)*/;
				/*Error near IL_0008: Unknown opcode: 0xEE*/;
			});
		}, Ease.Linear, EECHJBEKAJE: false);
	}

	public override void OFCHJEBIIKP()
	{
		CDADJGDCBGG = true;
		CFFNCMFDANN();
	}

	private void GNGGOFOGEDP()
	{
		if (JPOCADNPBHI.AEFGIBDDDPM.Count >= 2)
		{
			uint fCPGFIFHLFO = JPOCADNPBHI.AEFGIBDDDPM[1];
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(fCPGFIFHLFO)?.IDLGIOCPGGO(JMIBAFKJDJF: false);
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPictureEditPanel);
	}

	protected override void MHEEICBDOEE()
	{
		CFFNCMFDANN();
	}

	protected override void HPEMFOAJBLD()
	{
		CDADJGDCBGG = false;
		NEJIDECLNML = (int)JPOCADNPBHI.AEFGIBDDDPM[0];
		LoggerHelper.Info($"[LobbyTutorial] OpenUI: uiType={NEJIDECLNML}");
		Singleton<MessageSystemEx>.Instance.AddListener(1424u, KHNCINCKLGG);
		switch (JPOCADNPBHI.AEFGIBDDDPM[0])
		{
		case 40044u:
			MINEFPCCJGG();
			break;
		case 40038u:
			OLGJIFIBOHM();
			break;
		case 40008u:
			GPAGEJDLIGM();
			break;
		case 41095u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH((LODPNJFOIBN)JPOCADNPBHI.AEFGIBDDDPM[0]);
			break;
		case 11109u:
			DLOFEBFIMPH();
			break;
		case 40070u:
			GNGGOFOGEDP();
			break;
		case 40036u:
			BEIKKKMINEK();
			break;
		case 13016u:
			FHABABBOCPB();
			break;
		default:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH((LODPNJFOIBN)JPOCADNPBHI.AEFGIBDDDPM[0]);
			break;
		}
	}

	private void CFFNCMFDANN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1424u, KHNCINCKLGG);
	}

	private unsafe void FHABABBOCPB()
	{
		KJFPIPDILKP.AODFJAEHMPC lCHDHKPOFMB = new KJFPIPDILKP.AODFJAEHMPC
		{
			GJKJMMODDDK = false,
			PGNKHAHKBGE = true,
			APOCDIBOIOH = () =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				if ((nint)/*Error near IL_0004: Stack underflow*/ < (nint)(*(IntPtr*)5))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000b: Unknown opcode: 0x24*/;
			},
			EMOJCKDNPPK = () =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				if ((nint)/*Error near IL_0004: Stack underflow*/ < (nint)(*(IntPtr*)5))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000b: Unknown opcode: 0x24*/;
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeShowPanel, lCHDHKPOFMB);
	}

	protected override void FAGHHFMMNLH()
	{
	}

	private void KHNCINCKLGG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!CDADJGDCBGG && IHIJNGMLPPK.NGKDJOAJPGD is KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO && gMLPMNKCHCO.NHKPCEKHMKG == NEJIDECLNML)
		{
			LoggerHelper.Info($"[LobbyTutorial][Page] OpenUI 已显示 uiType={NEJIDECLNML}");
			CFFNCMFDANN();
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
	}

	private void GPAGEJDLIGM()
	{
		FAOKOPIPPGA CS_0024_003C_003E8__locals2 = new FAOKOPIPPGA();
		if (JPOCADNPBHI.AEFGIBDDDPM.Count < 3)
		{
			LoggerHelper.Error("[LobbyTutorial] OpenUI PlotSelect: ActionList 参数不足");
			return;
		}
		uint num = JPOCADNPBHI.AEFGIBDDDPM[1];
		uint oMPKIALFHKL = JPOCADNPBHI.AEFGIBDDDPM[2];
		KODADNOCELN kODADNOCELN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.AHNICMNKCCP(num);
		if (kODADNOCELN == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] OpenUI PlotSelect: 找不到家具交互 {num}");
			return;
		}
		CS_0024_003C_003E8__locals2.uiParam = new NGNCPDILFCJ.EINLFGEEMHA
		{
			BJEDINIKPNH = kODADNOCELN,
			OMPKIALFHKL = oMPKIALFHKL
		};
		INDNGCLJBCG.IFOOJHGDAKD();
		Singleton<BMJJNJKOHMM>.Instance.KFIABAFBAFE((int _) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPlotSelectPanel, CS_0024_003C_003E8__locals2.uiParam);
		});
	}

	private unsafe void BEIKKKMINEK()
	{
		uint num = 10201u;
		if (JPOCADNPBHI.AEFGIBDDDPM.Count >= 2)
		{
			num = JPOCADNPBHI.AEFGIBDDDPM[1];
		}
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(num);
		if (kOALNCOOKKG != null && kOALNCOOKKG.OEGPPIBHOMI != null)
		{
			List<KIFAHDCJPML> list = HJFIHDFHLNM.IBFBHCPJHPP(kOALNCOOKKG.OEGPPIBHOMI.PMCABJDFNDH);
			if (list != null && list.Count > 0)
			{
				Singleton<BNBBMLJDNKF>.Instance.DILCMLDDIIE = list.get_Item(0);
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameEnterPanel, num, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, () =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ <= (int)(*(short*)5))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Unknown opcode: 0x77*/;
		});
	}

	private unsafe void DLOFEBFIMPH()
	{
		HLGAMALNMCM.PMNJELMKOPG lCHDHKPOFMB = new HLGAMALNMCM.PMNJELMKOPG
		{
			GJKJMMODDDK = false,
			PGNKHAHKBGE = true,
			APOCDIBOIOH = () =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				if ((nint)/*Error near IL_0004: Stack underflow*/ < (nint)(*(IntPtr*)5))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000b: Unknown opcode: 0x24*/;
			},
			EMOJCKDNPPK = () =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				if ((nint)/*Error near IL_0004: Stack underflow*/ < (nint)(*(IntPtr*)5))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000b: Unknown opcode: 0x24*/;
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowPanel, lCHDHKPOFMB);
	}
}
