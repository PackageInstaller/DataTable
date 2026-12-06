using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public sealed class LKGEHHACIOM
{
	private readonly Dictionary<int, int> LBOCPLBEOAP = new Dictionary<int, int>();

	private bool HEKKMBCOKIO;

	private bool IHFPFNCPDMK;

	private Action PLEPOPPEGEF;

	private Func<int, bool> JHDAPLCABAI;

	public bool ODHILOIDFCL => HEKKMBCOKIO;

	private void NNANHFAGKBI()
	{
		if (HEKKMBCOKIO)
		{
			KINDMAAFKKI();
			if (PLEPOPPEGEF != null && !CCHJICDNGPI())
			{
				Action pLEPOPPEGEF = PLEPOPPEGEF;
				PLEPOPPEGEF = null;
				LoggerHelper.Info("[Tutorial][SettleGuard] 结算完成(残余二级弹窗已清空), 放行引导翻页");
				CIHOBLAFLGL();
				pLEPOPPEGEF();
			}
		}
	}

	private void FCEJIHFPDJI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HEKKMBCOKIO && DKMPBDOFJNA.NGKDJOAJPGD is KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(gMLPMNKCHCO.NHKPCEKHMKG);
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.NLCEOGLCJCH == KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Dialog)
			{
				LBOCPLBEOAP.TryGetValue(gMLPMNKCHCO.NHKPCEKHMKG, out var value);
				LBOCPLBEOAP.set_Item(gMLPMNKCHCO.NHKPCEKHMKG, value + 1);
				LoggerHelper.Info($"[Tutorial][SettleGuard] 等待期间新开二级弹窗 uiType={gMLPMNKCHCO.NHKPCEKHMKG}, 未关种类数={LBOCPLBEOAP.Count}");
				NNANHFAGKBI();
			}
		}
	}

	public void DPKIFEBIKEK()
	{
		CIHOBLAFLGL();
		HEKKMBCOKIO = true;
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1449u, FCEJIHFPDJI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301108u, BBFCNOCJFFF);
		LoggerHelper.Info("[Tutorial][SettleGuard] Begin 跟踪等待期间的二级弹窗");
	}

	private void BBFCNOCJFFF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!HEKKMBCOKIO)
		{
			return;
		}
		if (DKMPBDOFJNA.NGKDJOAJPGD is KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO && LBOCPLBEOAP.TryGetValue(gMLPMNKCHCO.NHKPCEKHMKG, out var value))
		{
			if (value <= 1)
			{
				LBOCPLBEOAP.Remove(gMLPMNKCHCO.NHKPCEKHMKG);
			}
			else
			{
				LBOCPLBEOAP.set_Item(gMLPMNKCHCO.NHKPCEKHMKG, value - 1);
			}
			LoggerHelper.Info($"[Tutorial][SettleGuard] 二级弹窗消失 uiType={gMLPMNKCHCO.NHKPCEKHMKG}, 未关种类数={LBOCPLBEOAP.Count}");
		}
		NNANHFAGKBI();
	}

	private bool CCHJICDNGPI()
	{
		if (LBOCPLBEOAP.Count == 0)
		{
			return false;
		}
		if (JHDAPLCABAI != null)
		{
			foreach (KeyValuePair<int, int> item in LBOCPLBEOAP)
			{
				if (!JHDAPLCABAI(item.Key))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public bool HPBCAOOBENG()
	{
		if (ODHILOIDFCL)
		{
			return LPHKACEDMOO() != null;
		}
		return false;
	}

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF LPHKACEDMOO()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if (mCCHHLJGDBF == null || !LBOCPLBEOAP.ContainsKey(mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG))
		{
			return null;
		}
		if (JHDAPLCABAI != null && JHDAPLCABAI(mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG))
		{
			return null;
		}
		return mCCHHLJGDBF;
	}

	public void LBAADCKBIHM(Action JDOCHHIPAPB, Func<int, bool> JHDAPLCABAI = null)
	{
		if (!HEKKMBCOKIO)
		{
			JDOCHHIPAPB?.Invoke();
			return;
		}
		this.JHDAPLCABAI = JHDAPLCABAI;
		PLEPOPPEGEF = JDOCHHIPAPB;
		NNANHFAGKBI();
	}

	public void CIHOBLAFLGL()
	{
		if (HEKKMBCOKIO)
		{
			LoggerHelper.Info("[Tutorial][SettleGuard] End 停止跟踪二级弹窗");
			HEKKMBCOKIO = false;
			PLEPOPPEGEF = null;
			JHDAPLCABAI = null;
			LBOCPLBEOAP.Clear();
			Singleton<MessageSystemEx>.Instance.RemoveListener(1449u, FCEJIHFPDJI);
			Singleton<MessageSystemEx>.Instance.RemoveListener(301108u, BBFCNOCJFFF);
			if (IHFPFNCPDMK)
			{
				IHFPFNCPDMK = false;
				LoggerHelper.Info("[Tutorial][SettleGuard] 二级弹窗已消失, 恢复全屏拦截");
			}
		}
	}

	private void KINDMAAFKKI()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = LPHKACEDMOO();
		if (mCCHHLJGDBF != null)
		{
			IHFPFNCPDMK = true;
			LoggerHelper.Info($"[Tutorial][SettleGuard] 挖洞放行二级弹窗: {mCCHHLJGDBF.LLODOHKONNJ}");
		}
		else if (IHFPFNCPDMK)
		{
			IHFPFNCPDMK = false;
			LoggerHelper.Info("[Tutorial][SettleGuard] 二级弹窗已消失, 恢复全屏拦截");
		}
	}
}
