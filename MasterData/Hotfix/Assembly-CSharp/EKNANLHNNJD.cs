using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public sealed class EKNANLHNNJD
{
	[CompilerGenerated]
	private sealed class OCELANJKMKB
	{
		public int generation;

		public EKNANLHNNJD _003C_003E4__this;

		internal void KKKNBJGGBGC(object _)
		{
			if (generation == _003C_003E4__this.FMLDOPMBPPP)
			{
				_003C_003E4__this.ECEAGCPLMIG();
			}
		}

		public OCELANJKMKB()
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

	private const float OFHFGJAAEMG = 0.5f;

	private uint CBPFINPNKCC;

	private Action FJHICJCCNAB;

	private AJKNCHEJGEA BIACAHMJLOB;

	private bool AGMDDCICDKG;

	private int FMLDOPMBPPP;

	public bool EENMNDALKDO => AGMDDCICDKG;

	private void AJFNLDLIFJB()
	{
		Action fJHICJCCNAB = FJHICJCCNAB;
		CIHOBLAFLGL();
		fJHICJCCNAB?.Invoke();
	}

	private void BDMAPKIKCEO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AGMDDCICDKG)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			if (!(bool)DKMPBDOFJNA.JOKJKBCBJAG("IsByShowUIGroup"))
			{
				APEPKKALLPC((uint)gMLPMNKCHCO.NHKPCEKHMKG);
			}
		}
	}

	private void OGOHBLMDKKK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!AGMDDCICDKG)
		{
			return;
		}
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (!CKHMLHNFLPL.JCIMJPHHCDF(gMLPMNKCHCO.NHKPCEKHMKG))
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO() ?? Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == gMLPMNKCHCO.NHKPCEKHMKG)
			{
				return;
			}
		}
		if (CKHMLHNFLPL.FEEBFAJOFOM.Contains((LODPNJFOIBN)gMLPMNKCHCO.NHKPCEKHMKG))
		{
			LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] IgnoreShowTopCheckSet {gMLPMNKCHCO}");
		}
		else
		{
			APEPKKALLPC((uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}

	private void LOJADBNIOPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AGMDDCICDKG)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			APEPKKALLPC((uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}

	private void MOAMPBFLCDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AGMDDCICDKG)
		{
			_ = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			ECEAGCPLMIG();
		}
	}

	private void OCDMJJAKENG()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1449u, BDMAPKIKCEO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301108u, MOAMPBFLCDD);
	}

	public void DPKIFEBIKEK(uint NEJIDECLNML, Action FJHICJCCNAB)
	{
		CIHOBLAFLGL();
		FMLDOPMBPPP++;
		CBPFINPNKCC = NEJIDECLNML;
		this.FJHICJCCNAB = FJHICJCCNAB;
		AGMDDCICDKG = true;
		DFJJAPFCOJN();
		LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] Begin awaiting ui ready    UiType:{NEJIDECLNML}    Frame:{Time.frameCount}");
		ECEAGCPLMIG();
	}

	private void APEPKKALLPC(uint NEJIDECLNML)
	{
		if ((Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)NEJIDECLNML, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)NEJIDECLNML)) != null)
		{
			ECEAGCPLMIG();
		}
	}

	public void CIHOBLAFLGL()
	{
		if (AGMDDCICDKG)
		{
			AGMDDCICDKG = false;
			CBPFINPNKCC = 0u;
			FJHICJCCNAB = null;
			OCDMJJAKENG();
			OONDAMFLLLB();
			LoggerHelper.Info("[Tutorial][GroupReadyAwaiter] End stop awaiting");
		}
	}

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF IDNLOHBAIDP()
	{
		return Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)CBPFINPNKCC, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)CBPFINPNKCC);
	}

	private void CCDOAFJLNKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AGMDDCICDKG && (bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			APEPKKALLPC((uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}

	private void ECEAGCPLMIG()
	{
		if (!AGMDDCICDKG)
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = IDNLOHBAIDP();
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.BDMIKEEGEHP)
		{
			LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] Awaited ui left stack, remove waiter    UiType:{CBPFINPNKCC}    Frame:{Time.frameCount}");
			CIHOBLAFLGL();
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2 = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF2 == null || mCCHHLJGDBF2.LLODOHKONNJ.NHKPCEKHMKG != (int)CBPFINPNKCC)
		{
			LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] Top ui is not awaited ui, keep waiting    Awaited:{CBPFINPNKCC}    Top:{mCCHHLJGDBF2?.LLODOHKONNJ.DBGCAJNPJCA}    Frame:{Time.frameCount}");
			MOLEODNAHPD();
		}
		else if (!mCCHHLJGDBF2.INENOKDFMBI())
		{
			LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] Awaited ui not ready(IsReadyToStartTutorial=false), keep waiting    UiType:{CBPFINPNKCC}    Frame:{Time.frameCount}");
			MOLEODNAHPD();
		}
		else
		{
			LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] Awaited ui ready, fire timing chain    UiType:{CBPFINPNKCC}    Frame:{Time.frameCount}");
			AJFNLDLIFJB();
		}
	}

	private void MOLEODNAHPD()
	{
		OCELANJKMKB CS_0024_003C_003E8__locals5 = new OCELANJKMKB();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (BIACAHMJLOB != null)
		{
			return;
		}
		LoggerHelper.Info($"[Tutorial][GroupReadyAwaiter] Start polling({0.5f}s)    UiType:{CBPFINPNKCC}");
		CS_0024_003C_003E8__locals5.generation = FMLDOPMBPPP;
		BIACAHMJLOB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object _) =>
		{
			if (CS_0024_003C_003E8__locals5.generation == CS_0024_003C_003E8__locals5._003C_003E4__this.FMLDOPMBPPP)
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.ECEAGCPLMIG();
			}
		}, null, 0);
	}

	public EKNANLHNNJD()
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

	private void OONDAMFLLLB()
	{
		if (BIACAHMJLOB != null)
		{
			BIACAHMJLOB.OFCHJEBIIKP();
			BIACAHMJLOB = null;
		}
	}

	private void DFJJAPFCOJN()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1449u, BDMAPKIKCEO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301108u, MOAMPBFLCDD);
	}
}
