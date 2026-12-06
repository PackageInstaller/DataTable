using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;

public class MBDBIPHJHII : KOOODOBOGBA.CEPFGOGEGON
{
	private bool DBFGAHAEAHA;

	private GameObject CIGFNEBIHBM;

	private GameObject LELEEOKHGBP;

	private readonly HashSet<(uint, LODPNJFOIBN)> HDJDPJNFGFN = new HashSet<(uint, LODPNJFOIBN)>();

	[CompilerGenerated]
	private void MHNNALALHHF()
	{
		OIPKDIKOIMN(null);
	}

	protected override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
	}

	private void AHEAPFFFINN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DBFGAHAEAHA = PHOONKFGMOA();
		JNCAIEFNEGJ(NMBFAHLNFFF: false);
		LoggerHelper.Info($"[Tutorial] Avg开始 关闭BattleMask  并缓存Avg开始前的BattleMask状态 state:{DBFGAHAEAHA}  Frame:{Time.frameCount}");
	}

	private void OIPKDIKOIMN(PointerEventData LBOJDPGAFCH)
	{
	}

	protected override void BNMIMODLHDJ()
	{
		base.BNMIMODLHDJ();
	}

	public bool PHOONKFGMOA()
	{
		if (!LELEEOKHGBP)
		{
			return false;
		}
		return LELEEOKHGBP.activeSelf;
	}

	private void IGONJAFIOEN()
	{
		ECKABBNBPNG eCKABBNBPNG = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ECKABBNBPNG>(LODPNJFOIBN.UISystemTutorialDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		if (eCKABBNBPNG == null || (!eCKABBNBPNG.NIEHANNOGHF && !eCKABBNBPNG.NBJCANJMBPJ()))
		{
			return;
		}
		MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF != null && !mCCHHLJGDBF.BDMIKEEGEHP && mCCHHLJGDBF.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Dialog)
		{
			if (HDJDPJNFGFN.Contains((POIKMNKBCAF.BJFDOJOFELG.OOFIIEMNJEE, (LODPNJFOIBN)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG)))
			{
				LoggerHelper.Info($"[Tutorial] {(POIKMNKBCAF.BJFDOJOFELG.OOFIIEMNJEE, (LODPNJFOIBN)mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG)} 引导中不可被关闭的Dialog!   {mCCHHLJGDBF}");
				return;
			}
			LoggerHelper.Info($"[Tutorial] 触发上层Dialog的关闭(BtnBack)按钮!   {mCCHHLJGDBF}");
			mCCHHLJGDBF.MAOEINAPANH();
		}
	}

	public MBDBIPHJHII(KOOODOBOGBA HDDMNHHEMBO, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
		: base(HDDMNHHEMBO, EPCAPMFKLCA)
	{
		GPFPNMEGCJK = false;
		Singleton<JIHMNDGPNMF>.Instance.MNAHIEMCIFN("UIGuideMask", (string LJOKKHADJFE, UnityEngine.Object CHBEHMCJIID, object LCHDHKPOFMB) =>
		{
			GameObject gameObject = CHBEHMCJIID as GameObject;
			Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(gameObject, LJOKKHADJFE);
			CIGFNEBIHBM = UnityEngine.Object.Instantiate(gameObject, MDEPMEOHBIF());
			UIEventListener uIEventListener = CIGFNEBIHBM.AddComponent<UIEventListener>();
			GFGamepadTutorialGroupMask gFGamepadTutorialGroupMask = CIGFNEBIHBM.GGIKAPJFCNL<GFGamepadTutorialGroupMask>();
			uIEventListener.LMJPEMCENCC += GKHEACBCKAK;
			gFGamepadTutorialGroupMask.OnGamepadMaskClick = (Action)Delegate.Combine(gFGamepadTutorialGroupMask.OnGamepadMaskClick, (Action)(() =>
			{
				GKHEACBCKAK(null);
			}));
			LELEEOKHGBP = UnityEngine.Object.Instantiate(gameObject, MDEPMEOHBIF());
			LELEEOKHGBP.name = "Battle" + LELEEOKHGBP.name;
			UIEventListener uIEventListener2 = LELEEOKHGBP.AddComponent<UIEventListener>();
			GFGamepadTutorialGroupMask gFGamepadTutorialGroupMask2 = LELEEOKHGBP.GGIKAPJFCNL<GFGamepadTutorialGroupMask>();
			uIEventListener2.LMJPEMCENCC += OIPKDIKOIMN;
			gFGamepadTutorialGroupMask2.OnGamepadMaskClick = (Action)Delegate.Combine(gFGamepadTutorialGroupMask2.OnGamepadMaskClick, (Action)(() =>
			{
				OIPKDIKOIMN(null);
			}));
			EPIKFPJMJHB(NMBFAHLNFFF: false);
			JNCAIEFNEGJ(NMBFAHLNFFF: false);
			Singleton<MessageSystemEx>.Instance.AddGlobalListener(301068u, AHEAPFFFINN);
			Singleton<MessageSystemEx>.Instance.AddGlobalListener(1411u, LIFLABKHNNH);
		});
	}

	private void GKHEACBCKAK(PointerEventData LBOJDPGAFCH)
	{
		if (Singleton<POIKMNKBCAF>.Instance.OHNMBPMKECI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113049));
		}
		else if (POIKMNKBCAF.BJFDOJOFELG.LMJOHLCNKHD && (!(BarrackHelper.NKMDEEJLBJH != null) || !BarrackHelper.NKMDEEJLBJH.NCHMMOFLNFG))
		{
			if (!POIKMNKBCAF.BJFDOJOFELG.HCOFMDLCOBC.BNJFFKPALHN)
			{
				POIKMNKBCAF.BCPIIMECPEP.AIGDFCCINAJ();
			}
			IGONJAFIOEN();
		}
	}

	public void JNCAIEFNEGJ(bool NMBFAHLNFFF)
	{
		if ((bool)LELEEOKHGBP && LELEEOKHGBP.activeSelf != NMBFAHLNFFF)
		{
			LELEEOKHGBP.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(string LJOKKHADJFE, UnityEngine.Object CHBEHMCJIID, object LCHDHKPOFMB)
	{
		GameObject gameObject = CHBEHMCJIID as GameObject;
		Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(gameObject, LJOKKHADJFE);
		CIGFNEBIHBM = UnityEngine.Object.Instantiate(gameObject, MDEPMEOHBIF());
		UIEventListener uIEventListener = CIGFNEBIHBM.AddComponent<UIEventListener>();
		GFGamepadTutorialGroupMask gFGamepadTutorialGroupMask = CIGFNEBIHBM.GGIKAPJFCNL<GFGamepadTutorialGroupMask>();
		uIEventListener.LMJPEMCENCC += GKHEACBCKAK;
		gFGamepadTutorialGroupMask.OnGamepadMaskClick = (Action)Delegate.Combine(gFGamepadTutorialGroupMask.OnGamepadMaskClick, (Action)(() =>
		{
			GKHEACBCKAK(null);
		}));
		LELEEOKHGBP = UnityEngine.Object.Instantiate(gameObject, MDEPMEOHBIF());
		LELEEOKHGBP.name = "Battle" + LELEEOKHGBP.name;
		UIEventListener uIEventListener2 = LELEEOKHGBP.AddComponent<UIEventListener>();
		GFGamepadTutorialGroupMask gFGamepadTutorialGroupMask2 = LELEEOKHGBP.GGIKAPJFCNL<GFGamepadTutorialGroupMask>();
		uIEventListener2.LMJPEMCENCC += OIPKDIKOIMN;
		gFGamepadTutorialGroupMask2.OnGamepadMaskClick = (Action)Delegate.Combine(gFGamepadTutorialGroupMask2.OnGamepadMaskClick, (Action)(() =>
		{
			OIPKDIKOIMN(null);
		}));
		EPIKFPJMJHB(NMBFAHLNFFF: false);
		JNCAIEFNEGJ(NMBFAHLNFFF: false);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(301068u, AHEAPFFFINN);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1411u, LIFLABKHNNH);
	}

	private void LIFLABKHNNH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JNCAIEFNEGJ(DBFGAHAEAHA);
		LoggerHelper.Info($"[Tutorial] Avg结束 还原BattleMask状态 state:{DBFGAHAEAHA}  Frame:{Time.frameCount}");
		DBFGAHAEAHA = false;
	}

	public void EPIKFPJMJHB(bool NMBFAHLNFFF)
	{
		if ((bool)CIGFNEBIHBM && CIGFNEBIHBM.activeSelf != NMBFAHLNFFF)
		{
			LoggerHelper.Info($"[Tutorial] 引导遮罩:{NMBFAHLNFFF}  Frame:{Time.frameCount}");
			CIGFNEBIHBM.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	[CompilerGenerated]
	private void FDJMCGKHNNP()
	{
		GKHEACBCKAK(null);
	}
}
