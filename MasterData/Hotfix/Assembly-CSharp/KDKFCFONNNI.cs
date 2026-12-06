using System;
using System.Collections.Generic;
using CommonFrameWork;

public class KDKFCFONNNI : Singleton<KDKFCFONNNI>
{
	public List<AJKNCHEJGEA> NLMHFGFLLMD = new List<AJKNCHEJGEA>();

	private bool MPPODPFAKAE;

	public void LKOLLIOIEBI()
	{
		if (NLMHFGFLLMD.Count <= 0)
		{
			return;
		}
		for (int num = NLMHFGFLLMD.Count - 1; num >= 0; num--)
		{
			AJKNCHEJGEA aJKNCHEJGEA = NLMHFGFLLMD.get_Item(num);
			if (aJKNCHEJGEA.FEIPBNPOGBJ || aJKNCHEJGEA.LLLONELJNAG)
			{
				NLMHFGFLLMD.Remove(aJKNCHEJGEA);
			}
		}
	}

	public void FANBMNGPLKC()
	{
		if (NLMHFGFLLMD.Count > 0)
		{
			for (int num = NLMHFGFLLMD.Count - 1; num >= 0; num--)
			{
				NLMHFGFLLMD.get_Item(num).GGEDAFGGFOG();
			}
		}
		MPPODPFAKAE = true;
	}

	public void HAMEMBJNMJB()
	{
		if (NLMHFGFLLMD == null)
		{
			return;
		}
		for (int i = 0; i < NLMHFGFLLMD.Count; i++)
		{
			AJKNCHEJGEA aJKNCHEJGEA = NLMHFGFLLMD.get_Item(i);
			if (aJKNCHEJGEA != null)
			{
				aJKNCHEJGEA.OFCHJEBIIKP();
				aJKNCHEJGEA = null;
			}
		}
		NLMHFGFLLMD.Clear();
	}

	public AJKNCHEJGEA IGEEDENCGJL(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null, int JJPNBBMLPBG = 1)
	{
		AJKNCHEJGEA aJKNCHEJGEA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PBJNMIALFIJ, PLMHMFLBDJA, DMLAAAJAFLL, JJPNBBMLPBG);
		NLMHFGFLLMD.Add(aJKNCHEJGEA);
		if (MPPODPFAKAE)
		{
			aJKNCHEJGEA.GGEDAFGGFOG();
		}
		return aJKNCHEJGEA;
	}

	public void EKELMLFAEFL()
	{
		if (NLMHFGFLLMD.Count > 0)
		{
			for (int num = NLMHFGFLLMD.Count - 1; num >= 0; num--)
			{
				NLMHFGFLLMD.get_Item(num).IJMGCDPDGDA();
			}
		}
		MPPODPFAKAE = false;
	}
}
