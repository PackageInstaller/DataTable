using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class GIFAMAJJIJH : global::MMAJNENNFBA<GIFAMAJJIJH>
{
	private List<AJKNCHEJGEA> NLMHFGFLLMD = new List<AJKNCHEJGEA>();

	private List<ELFHGMIKNKC> CKLDBOAJABB = new List<ELFHGMIKNKC>();

	private List<MCMAIMLKOCP> DABECIIFNPD = new List<MCMAIMLKOCP>();

	private List<GFFDOHOHKHK> KECLDMBFPFA = new List<GFFDOHOHKHK>();

	private readonly global::CBJBMMNFNCJ<AJKNCHEJGEA> GGHDOGHMBCL = new global::CBJBMMNFNCJ<AJKNCHEJGEA>(64);

	private readonly global::CBJBMMNFNCJ<ELFHGMIKNKC> DMCCMLDKDDC = new global::CBJBMMNFNCJ<ELFHGMIKNKC>(64);

	private bool MPPODPFAKAE;

	private AJKNCHEJGEA CKOLCHJHFHL;

	public void EKELMLFAEFL()
	{
		MPPODPFAKAE = false;
		Time.timeScale = 1f;
	}

	public ELFHGMIKNKC EAAAMKGNDAB(int PMPFKPHJBBP, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null)
	{
		ELFHGMIKNKC eLFHGMIKNKC = new ELFHGMIKNKC();
		eLFHGMIKNKC.OEIAOOGFNBJ(PMPFKPHJBBP, PLMHMFLBDJA, DMLAAAJAFLL);
		CKLDBOAJABB.Add(eLFHGMIKNKC);
		return eLFHGMIKNKC;
	}

	public override void CLOLOIGJNFF()
	{
	}

	public void LACFIFENPBK(AJKNCHEJGEA IGGJIGCDGHA)
	{
		NLMHFGFLLMD.Remove(IGGJIGCDGHA);
	}

	public override void PIAIIPACHOK()
	{
	}

	public void MCLFPJPOMPC(GFFDOHOHKHK JGIGKDFJGGI)
	{
		KECLDMBFPFA.Remove(JGIGKDFJGGI);
	}

	public override void AOLIBMFIGEL()
	{
	}

	public AJKNCHEJGEA IGEEDENCGJL(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null, int JJPNBBMLPBG = 1)
	{
		AJKNCHEJGEA aJKNCHEJGEA = new AJKNCHEJGEA();
		aJKNCHEJGEA.OEIAOOGFNBJ(PBJNMIALFIJ, PLMHMFLBDJA, DMLAAAJAFLL, JJPNBBMLPBG);
		NLMHFGFLLMD.Add(aJKNCHEJGEA);
		return aJKNCHEJGEA;
	}

	public void FANBMNGPLKC()
	{
		MPPODPFAKAE = true;
		Time.timeScale = 0f;
	}

	public override void HIMGLOBHPPI()
	{
		if (NLMHFGFLLMD.Count > 0 && !MPPODPFAKAE)
		{
			for (int num = NLMHFGFLLMD.Count - 1; num >= 0; num--)
			{
				CKOLCHJHFHL = NLMHFGFLLMD.get_Item(num);
				if (CKOLCHJHFHL.FEIPBNPOGBJ || CKOLCHJHFHL.LLLONELJNAG)
				{
					NLMHFGFLLMD.RemoveAt(num);
				}
				else
				{
					CKOLCHJHFHL.Update(Time.deltaTime);
				}
			}
		}
		if (CKLDBOAJABB.Count > 0 && !MPPODPFAKAE)
		{
			for (int num2 = CKLDBOAJABB.Count - 1; num2 >= 0; num2--)
			{
				if (CKLDBOAJABB.get_Item(num2).CHBHOPHEGHL)
				{
					CKLDBOAJABB.RemoveAt(num2);
				}
				else
				{
					CKLDBOAJABB.get_Item(num2).Update();
				}
			}
		}
		if (KECLDMBFPFA.Count > 0 && !MPPODPFAKAE)
		{
			for (int num3 = KECLDMBFPFA.Count - 1; num3 >= 0; num3--)
			{
				GFFDOHOHKHK gFFDOHOHKHK = KECLDMBFPFA.get_Item(num3);
				if (gFFDOHOHKHK != null)
				{
					gFFDOHOHKHK.LJILDLGPBCJ();
				}
				else
				{
					KECLDMBFPFA.RemoveAt(num3);
				}
			}
		}
		if (DABECIIFNPD.Count <= 0 || MPPODPFAKAE)
		{
			return;
		}
		for (int num4 = DABECIIFNPD.Count - 1; num4 >= 0; num4--)
		{
			MCMAIMLKOCP mCMAIMLKOCP = DABECIIFNPD.get_Item(num4);
			if (mCMAIMLKOCP.CHBHOPHEGHL)
			{
				DABECIIFNPD.RemoveAt(num4);
			}
			else
			{
				mCMAIMLKOCP.Update();
			}
		}
	}

	public void BHNFJHLGADE(GFFDOHOHKHK JGIGKDFJGGI)
	{
		KECLDMBFPFA.Add(JGIGKDFJGGI);
	}

	public override void ClearSysData()
	{
	}

	public AJKNCHEJGEA JGLPFCOJFHL(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null, int JJPNBBMLPBG = 1)
	{
		AJKNCHEJGEA aJKNCHEJGEA = new AJKNCHEJGEA();
		aJKNCHEJGEA.JGGJOOEEAPN = true;
		aJKNCHEJGEA.OEIAOOGFNBJ(PBJNMIALFIJ, PLMHMFLBDJA, DMLAAAJAFLL, JJPNBBMLPBG);
		NLMHFGFLLMD.Add(aJKNCHEJGEA);
		return aJKNCHEJGEA;
	}

	public override void BLKFLKMDMDO()
	{
	}

	public override void CNPBKPOBKKB()
	{
	}

	public MCMAIMLKOCP JFAHMKEFADA(long ONBMNFLPJHG, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null)
	{
		if (ONBMNFLPJHG <= 0)
		{
			LoggerHelper.Error("TimeStampCall 时间戳必须大于0");
			return null;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.IsLogin() || Singleton<AccountNetCmdHandler>.Instance.PJKOKGNGKFF != AccountNetCmdHandler.BKPJNFMKPHD.eLogin)
		{
			LoggerHelper.Error("登录后才可调用 TimeStampCall");
			return null;
		}
		MCMAIMLKOCP mCMAIMLKOCP = new MCMAIMLKOCP();
		mCMAIMLKOCP.OEIAOOGFNBJ(ONBMNFLPJHG, PLMHMFLBDJA, DMLAAAJAFLL);
		DABECIIFNPD.Add(mCMAIMLKOCP);
		return mCMAIMLKOCP;
	}
}
