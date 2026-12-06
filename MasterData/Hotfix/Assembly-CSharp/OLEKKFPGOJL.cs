using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class OLEKKFPGOJL : ALKJCEAAIKF
{
	public override AOHIDBHLLJC PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void NKCNFDNKNKG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info($"[Tutorial] OnLobbyChrDetailsEnterRoomTabInitFinish    Frame: {Time.frameCount}");
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (mCCHHLJGDBF == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("OnLobbyChrDetailsEnterRoomTabInitFinish TopUI is null!");
		}
		else if (BJKBMEHMCLI((uint)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG, 0L))
		{
			OMAIPODKIIE();
		}
	}

	private void GDFCDGPMGGM(uint NEJIDECLNML)
	{
		if (BJKBMEHMCLI(NEJIDECLNML, 0L))
		{
			OMAIPODKIIE();
		}
	}

	protected override void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301083u, LEGAIEPCIFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1440u, PHMNBOADBCA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301107u, NKCNFDNKNKG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1449u, BDMAPKIKCEO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1426u, OGOHBLMDKKK);
	}

	protected override void LKMIJANHBGE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301083u, LEGAIEPCIFE);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1440u, PHMNBOADBCA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301107u, NKCNFDNKNKG);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1449u, BDMAPKIKCEO);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1425u, LOJADBNIOPA);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1426u, OGOHBLMDKKK);
	}

	private void LOJADBNIOPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HFHHKHIGFJG != null)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			if (CKHMLHNFLPL.OFBJKAKPKBG.Contains((HFHHKHIGFJG.JIHMJKMMILL, (LODPNJFOIBN)gMLPMNKCHCO.NHKPCEKHMKG)))
			{
				LoggerHelper.Info($"[Tutorial] IgnoreBackFromTriggerSet {gMLPMNKCHCO}");
			}
			else
			{
				GDFCDGPMGGM((uint)gMLPMNKCHCO.NHKPCEKHMKG);
			}
		}
	}

	private void BDMAPKIKCEO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HFHHKHIGFJG != null)
		{
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
			if (!(bool)DKMPBDOFJNA.JOKJKBCBJAG("IsByShowUIGroup"))
			{
				GDFCDGPMGGM((uint)gMLPMNKCHCO.NHKPCEKHMKG);
			}
		}
	}

	private bool BJKBMEHMCLI(uint NEJIDECLNML, long HNDJFLMBJMI = 0L)
	{
		if (HFHHKHIGFJG.NOEIMFAHLLL != 0 && HFHHKHIGFJG.NOEIMFAHLLL != NEJIDECLNML)
		{
			LoggerHelper.Info($"<color=red>[Tutorial] [策划Bug] uiType不匹配! 当前:{NEJIDECLNML}   等待:{HFHHKHIGFJG.NOEIMFAHLLL}   {HFHHKHIGFJG}</color>");
			return false;
		}
		if (HFHHKHIGFJG.LAGALMLBGML != 0L && HFHHKHIGFJG.LAGALMLBGML != HNDJFLMBJMI)
		{
			LoggerHelper.Info($"<color=red>[Tutorial] [策划Bug] tabId不匹配! 当前:{HNDJFLMBJMI}   等待:{HFHHKHIGFJG.LAGALMLBGML}   {HFHHKHIGFJG}</color>");
			return false;
		}
		return true;
	}

	private void PHMNBOADBCA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info($"[Tutorial] Dialog onUIBpCanStartGuide    Frame: {Time.frameCount}");
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (mCCHHLJGDBF == null)
		{
			Singleton<POIKMNKBCAF>.Instance.PLNEBECHPPC("onUIBpCanStartGuide TopUI is null!");
		}
		else if (BJKBMEHMCLI((uint)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG, 0L))
		{
			OMAIPODKIIE();
		}
	}

	private void LEGAIEPCIFE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = 0u;
		object obj = DKMPBDOFJNA.PGLIFEADPLM;
		if (obj == null)
		{
			goto IL_0077;
		}
		if (!(obj is long num2))
		{
			if (!(obj is uint num3))
			{
				if (!(obj is int num4))
				{
					if (!(obj is LODPNJFOIBN lODPNJFOIBN))
					{
						goto IL_0077;
					}
					num = (uint)lODPNJFOIBN;
				}
				else
				{
					num = (uint)num4;
				}
			}
			else
			{
				num = num3;
			}
		}
		else
		{
			num = (uint)num2;
		}
		goto IL_0083;
		IL_0083:
		GlobalTab globalTab = (GlobalTab)DKMPBDOFJNA.NGKDJOAJPGD;
		if (globalTab == null)
		{
			LoggerHelper.Error($"[Tutorial] Dialog onTabSwitched 当前界面未实现GlobalTab!!    uiType:{num}");
			return;
		}
		LoggerHelper.Info($"[Tutorial] Dialog onTabSwitched uiType:{num}  {globalTab}    Frame: {Time.frameCount}");
		if (BJKBMEHMCLI(num, globalTab.BNGIJKJJHPO))
		{
			OMAIPODKIIE();
		}
		return;
		IL_0077:
		num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		goto IL_0083;
	}

	private void OGOHBLMDKKK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HFHHKHIGFJG == null)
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
			LoggerHelper.Info($"[Tutorial] IgnoreShowTopCheckSet {gMLPMNKCHCO}");
		}
		else if (CKHMLHNFLPL.OFBJKAKPKBG.Contains((HFHHKHIGFJG.JIHMJKMMILL, (LODPNJFOIBN)gMLPMNKCHCO.NHKPCEKHMKG)))
		{
			LoggerHelper.Info($"[Tutorial] IgnoreBackFromTriggerSet {gMLPMNKCHCO}");
		}
		else
		{
			GDFCDGPMGGM((uint)gMLPMNKCHCO.NHKPCEKHMKG);
		}
	}
}
