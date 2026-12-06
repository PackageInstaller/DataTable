using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public sealed class AOFGDGJCHIC
{
	[CompilerGenerated]
	private sealed class EADOHOIJLLP
	{
		public int generation;

		public AOFGDGJCHIC _003C_003E4__this;

		public EADOHOIJLLP()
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

		internal void KKKNBJGGBGC(object _)
		{
			if (generation == _003C_003E4__this.FMLDOPMBPPP)
			{
				_003C_003E4__this.ECEAGCPLMIG();
			}
		}
	}

	private const float OFHFGJAAEMG = 0.5f;

	private NKLPIPAEHCL CPCGADACFKL;

	private Action FJHICJCCNAB;

	private AJKNCHEJGEA BIACAHMJLOB;

	private bool AGMDDCICDKG;

	private int FMLDOPMBPPP;

	private readonly POIKMNKBCAF.OODHCMKPKKK.CNGGGMNLDFK CCKAMANNMIN;

	public bool EENMNDALKDO => AGMDDCICDKG;

	public void DPKIFEBIKEK(NKLPIPAEHCL CPCGADACFKL, Action FJHICJCCNAB)
	{
		CIHOBLAFLGL();
		if (CPCGADACFKL == null)
		{
			LoggerHelper.Error("[Tutorial][NextPageAwaiter] Begin nextPage is null, invalid begin");
			return;
		}
		FMLDOPMBPPP++;
		this.CPCGADACFKL = CPCGADACFKL;
		this.FJHICJCCNAB = FJHICJCCNAB;
		AGMDDCICDKG = true;
		DFJJAPFCOJN();
		CCKAMANNMIN.Start();
		LoggerHelper.Info($"[Tutorial][NextPageAwaiter] Begin 等待下一页宿主UI    PageId:{CPCGADACFKL.JIHMJKMMILL}    Frame:{Time.frameCount}");
		ECEAGCPLMIG();
	}

	public void CIHOBLAFLGL()
	{
		if (AGMDDCICDKG)
		{
			AGMDDCICDKG = false;
			CPCGADACFKL = null;
			FJHICJCCNAB = null;
			OCDMJJAKENG();
			OONDAMFLLLB();
			CCKAMANNMIN.OFCHJEBIIKP();
			LoggerHelper.Info("[Tutorial][NextPageAwaiter] End 结束等待");
		}
	}

	private void EAGKCFDPFMM()
	{
		if (AGMDDCICDKG)
		{
			if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB())
			{
				LoggerHelper.Info($"[Tutorial][NextPageAwaiter] 等待超时但Loading进行中, 属合法长等待, 重启计时    PageId:{CPCGADACFKL?.JIHMJKMMILL}    Frame:{Time.frameCount}");
				CCKAMANNMIN.Start();
			}
			else
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC($"[Tutorial][NextPageAwaiter] 等待下一页宿主UI超时!    NextPageId:{CPCGADACFKL?.JIHMJKMMILL}    TopUI:{mCCHHLJGDBF?.LLODOHKONNJ.DBGCAJNPJCA}    Frame:{Time.frameCount}");
			}
		}
	}

	private void ECEAGCPLMIG()
	{
		if (AGMDDCICDKG)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (mCCHHLJGDBF == null)
			{
				LoggerHelper.Info($"[Tutorial][NextPageAwaiter] 当前无顶层UI, 等待目标界面打开    Frame:{Time.frameCount}");
				OONDAMFLLLB();
			}
			else if (mCCHHLJGDBF.BDMIKEEGEHP)
			{
				LoggerHelper.Info($"[Tutorial][NextPageAwaiter] TopUI {mCCHHLJGDBF.LLODOHKONNJ.DBGCAJNPJCA} is closing, 等待其UIHideFinish后再判定    Frame:{Time.frameCount}");
				OONDAMFLLLB();
			}
			else if (!FFDJIEBKKFN.FBAACGLAFNB(CPCGADACFKL, mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG))
			{
				LoggerHelper.Info($"[Tutorial][NextPageAwaiter] 当前界面不是目标界面{mCCHHLJGDBF.LLODOHKONNJ}    Frame:{Time.frameCount}");
				OONDAMFLLLB();
			}
			else if (!mCCHHLJGDBF.INENOKDFMBI())
			{
				LoggerHelper.Info($"[Tutorial][NextPageAwaiter] 目标界面{mCCHHLJGDBF.LLODOHKONNJ}未就绪(IsReadyToStartTutorial=false), 等待UI状态变化    Frame:{Time.frameCount}");
				MOLEODNAHPD();
			}
			else
			{
				LoggerHelper.Info($"[Tutorial][NextPageAwaiter] 当前界面是目标界面{mCCHHLJGDBF.LLODOHKONNJ}, 直接触发下一页    Frame:{Time.frameCount}");
				AJFNLDLIFJB();
			}
		}
	}

	private void AJFNLDLIFJB()
	{
		Action fJHICJCCNAB = FJHICJCCNAB;
		CIHOBLAFLGL();
		fJHICJCCNAB?.Invoke();
	}

	private void APEPKKALLPC(uint NEJIDECLNML)
	{
		if ((Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)NEJIDECLNML, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>((int)NEJIDECLNML)) != null)
		{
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

	private void CCDOAFJLNKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (AGMDDCICDKG && (bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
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

	public AOFGDGJCHIC()
	{
		CCKAMANNMIN = new POIKMNKBCAF.OODHCMKPKKK.CNGGGMNLDFK(EAGKCFDPFMM);
	}

	private void DFJJAPFCOJN()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1449u, BDMAPKIKCEO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1426u, OGOHBLMDKKK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1306u, CCDOAFJLNKC);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301108u, MOAMPBFLCDD);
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
			LoggerHelper.Info($"[Tutorial][NextPageAwaiter] IgnoreShowTopCheckSet {gMLPMNKCHCO}");
		}
		else
		{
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

	private void OONDAMFLLLB()
	{
		if (BIACAHMJLOB != null)
		{
			BIACAHMJLOB.OFCHJEBIIKP();
			BIACAHMJLOB = null;
		}
	}

	private void MOLEODNAHPD()
	{
		EADOHOIJLLP CS_0024_003C_003E8__locals5 = new EADOHOIJLLP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (BIACAHMJLOB != null)
		{
			return;
		}
		LoggerHelper.Info($"[Tutorial][NextPageAwaiter] 目标UI未就绪, 开启轮询({0.5f}s)");
		CS_0024_003C_003E8__locals5.generation = FMLDOPMBPPP;
		BIACAHMJLOB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object _) =>
		{
			if (CS_0024_003C_003E8__locals5.generation == CS_0024_003C_003E8__locals5._003C_003E4__this.FMLDOPMBPPP)
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.ECEAGCPLMIG();
			}
		}, null, 0);
	}
}
