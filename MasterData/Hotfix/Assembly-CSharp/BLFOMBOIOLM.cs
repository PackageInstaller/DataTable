using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class BLFOMBOIOLM : Singleton<BLFOMBOIOLM>
{
	private LHPDMMOLGJK PMGIGIAJGIC;

	private FAPHMHKIJJG ALMEAFENFNG;

	public LHPDMMOLGJK MOCOFNNOELF
	{
		get
		{
			if (PMGIGIAJGIC != null)
			{
				return PMGIGIAJGIC;
			}
			LoggerHelper.Error("玩家签到数据为空！");
			return null;
		}
	}

	public void LBKCPMMGAKD(Action LBMGENDDBAI = null)
	{
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UICheckInDialog))
		{
			Debug.LogError("[CheckIn-GUARD] 签到窗已在打开，忽略本次 OpenDailyCheckInWnd");
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICheckInDialog, LBMGENDDBAI);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CLNMGALELFB>(AFKDMDMGOAJ.MsgScGetDailyCheckIn, JMGBJJGKMIN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FAPHMHKIJJG>(AFKDMDMGOAJ.MsgScDailyCheckIn, MEOAEMGAKEL);
	}

	public void PODMEFKLNKI(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ENPNFMKONDG dKMPBDOFJNA = new ENPNFMKONDG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool FFEEMHFKNOI()
	{
		return DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.TutorialUnlockSkip);
	}

	public List<JFNCFDOMGEL> JLAEHAFPBJE(uint IHCHOJFOAAJ)
	{
		List<JFNCFDOMGEL> list = new List<JFNCFDOMGEL>();
		HBLIICJJLDC dataById = LKPKEOCIFAI.DBLHJEKCJEO.GetDataById(IHCHOJFOAAJ);
		HBLIICJJLDC dataById2 = LKPKEOCIFAI.DBLHJEKCJEO.GetDataById(IHCHOJFOAAJ + 1);
		for (int i = 0; i < dataById.LLGJDPHPFBC.Count; i++)
		{
			JFNCFDOMGEL item = new JFNCFDOMGEL(dataById.LLGJDPHPFBC[i], dataById2.LLGJDPHPFBC[i], (uint)(i + 1));
			list.Add(item);
		}
		return list;
	}

	public void EJEPDIOHBGK()
	{
		PMGIGIAJGIC.NOPBNHFAIEK = false;
	}

	private void JMGBJJGKMIN(CLNMGALELFB FJIJPJEHALB)
	{
		PMGIGIAJGIC = new LHPDMMOLGJK(FJIJPJEHALB.MLCCFMPNOIN, FJIJPJEHALB.NBLHHEEDFJJ);
	}

	private void MEOAEMGAKEL(FAPHMHKIJJG FJIJPJEHALB)
	{
		ALMEAFENFNG = FJIJPJEHALB;
		PMGIGIAJGIC.FFGCBKGDJDD();
	}

	public bool GECDKJDHLEN()
	{
		return PMGIGIAJGIC.GECDKJDHLEN;
	}

	public void PCPHPDDDIGH(uint NPFIMMGKEMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FILPJJEEIKN dKMPBDOFJNA = new FILPJJEEIKN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void GOHEMCPCDMN()
	{
		if (ALMEAFENFNG != null)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			ALMEAFENFNG = null;
		}
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CLNMGALELFB>(AFKDMDMGOAJ.MsgScGetDailyCheckIn, JMGBJJGKMIN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FAPHMHKIJJG>(AFKDMDMGOAJ.MsgScDailyCheckIn, MEOAEMGAKEL);
	}

	public bool NOPBNHFAIEK()
	{
		if (PMGIGIAJGIC == null)
		{
			return true;
		}
		return PMGIGIAJGIC.NOPBNHFAIEK;
	}

	public void HIEEPMPIBJD()
	{
		PMGIGIAJGIC = null;
	}
}
