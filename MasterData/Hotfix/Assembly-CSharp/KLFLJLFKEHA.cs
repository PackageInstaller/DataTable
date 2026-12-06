using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class KLFLJLFKEHA
{
	[CompilerGenerated]
	private readonly CAJHINBCBEJ HOLGOOINIOO__BackingField;

	public static readonly int EIOMJFGBFJG = 3;

	public static readonly int GOMKKBPMFPA = 3;

	private ALFOOBAFOFO IBFHIFHJIBE;

	private ALFOOBAFOFO NJEMCEGOJHG;

	public int FAFPGAEKCPO;

	public int IMPMINEBNEM;

	public int PAPEEJMPLBN;

	public uint OLMIGEJJBNM;

	public CAJHINBCBEJ LBPJFICJPJO
	{
		[CompilerGenerated]
		get
		{
			return HOLGOOINIOO__BackingField;
		}
	}

	public ALFOOBAFOFO FNIIHBAGMKJ => IBFHIFHJIBE;

	public void EJAFMJBCBCP()
	{
		if (IBFHIFHJIBE == null)
		{
			return;
		}
		foreach (EIMCGCHFEJM item in IBFHIFHJIBE.OABOLLJOILE)
		{
			if (item.HMLOCELPAKD != 0)
			{
				BGEEAGJOFJG bGEEAGJOFJG = IBFHIFHJIBE.OIFPOFOGNOK(item.HMLOCELPAKD, LBPJFICJPJO != CAJHINBCBEJ.None);
				if (bGEEAGJOFJG != null)
				{
					item.CFJOMFNGNMJ = bGEEAGJOFJG.BJHIGAPDGBP;
				}
				else
				{
					Debug.LogError($"找不到芯片技能 {item.HMLOCELPAKD}  {IMPMINEBNEM}");
				}
			}
		}
	}

	public void DOOJCKAHGFE(List<BHFJJNGJIPC> ADNFBCMANFE)
	{
		foreach (uint item in IBFHIFHJIBE.FIIBMIKDFLK)
		{
			if (item == 0)
			{
				continue;
			}
			GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(item);
			if (gFPDJEOLCMC != null)
			{
				HOOKCBGHHLC hOOKCBGHHLC = gFPDJEOLCMC.CMFKNPKNIGO();
				if (hOOKCBGHHLC != null)
				{
					BHFJJNGJIPC bHFJJNGJIPC = new BHFJJNGJIPC();
					bHFJJNGJIPC.ANPBEKLNDJJ = hOOKCBGHHLC.IHCHOJFOAAJ;
					bHFJJNGJIPC.PNMOFIJNKME = gFPDJEOLCMC.ABNCCEFKMDP + 1;
					bHFJJNGJIPC.FMKFMEAFALO = item;
					ADNFBCMANFE.Add(bHFJJNGJIPC);
				}
			}
		}
	}

	public bool GPFOENMLLJN()
	{
		if (IBFHIFHJIBE == null)
		{
			return false;
		}
		EIMCGCHFEJM eIMCGCHFEJM = IBFHIFHJIBE.GBAGPFHFPKB(1);
		if (eIMCGCHFEJM == null || eIMCGCHFEJM.HMLOCELPAKD == 0)
		{
			return false;
		}
		return true;
	}

	public bool HLAOFJDPCIE()
	{
		if (IBFHIFHJIBE == null)
		{
			return false;
		}
		return IBFHIFHJIBE.EPHBNLKMEBI() != 0;
	}

	public void AOHGKABJCAN(List<BHFJJNGJIPC> ADNFBCMANFE)
	{
		ADNFBCMANFE.Clear();
		uint num = 1u;
		foreach (EIMCGCHFEJM item in IBFHIFHJIBE.OABOLLJOILE)
		{
			if (item.HMLOCELPAKD != 0 && item.CFJOMFNGNMJ != 0)
			{
				BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item.CFJOMFNGNMJ);
				if (dataById != null)
				{
					BHFJJNGJIPC bHFJJNGJIPC = new BHFJJNGJIPC();
					bHFJJNGJIPC.APKDMNOIPMM = dataById.BJHIGAPDGBP;
					bHFJJNGJIPC.HMLOCELPAKD = item.HMLOCELPAKD;
					bHFJJNGJIPC.DMNFLGOJGPC = num;
					ADNFBCMANFE.Add(bHFJJNGJIPC);
				}
			}
			num++;
		}
		DOOJCKAHGFE(ADNFBCMANFE);
	}

	public void IHADKAGBEBF(List<uint> NMMBMALLGEF)
	{
		if (FNIIHBAGMKJ == null)
		{
			return;
		}
		foreach (uint item in FNIIHBAGMKJ.FIIBMIKDFLK)
		{
			GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(item);
			if (gFPDJEOLCMC != null)
			{
				DJLMPMPJEBI dJLMPMPJEBI = gFPDJEOLCMC.BMHDJIOLBML();
				NMMBMALLGEF.Add(dJLMPMPJEBI.FOFDDIEMHCJ);
			}
		}
	}

	public void CLBAKAEHAHF(ALFOOBAFOFO GBHGCBDFLID)
	{
		IBFHIFHJIBE = GBHGCBDFLID;
	}

	public KLFLJLFKEHA(ALFOOBAFOFO GBHGCBDFLID, CAJHINBCBEJ AIHIBIFENJL = CAJHINBCBEJ.None, int BBAJNEHNNMP = 0)
	{
		IBFHIFHJIBE = GBHGCBDFLID;
		NJEMCEGOJHG = GBHGCBDFLID.Clone();
		FAFPGAEKCPO = BBAJNEHNNMP;
		HOLGOOINIOO__BackingField = AIHIBIFENJL;
	}

	public bool MKBACBHADCP()
	{
		if (LBPJFICJPJO == CAJHINBCBEJ.None)
		{
			return !IBFHIFHJIBE.Equals(NJEMCEGOJHG);
		}
		return false;
	}

	public int IIHAMKCMNFB()
	{
		if (LBPJFICJPJO == CAJHINBCBEJ.GuildWar)
		{
			return PAPEEJMPLBN;
		}
		int num = 0;
		for (int i = 1; i <= GOMKKBPMFPA; i++)
		{
			num += (int)Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.FNIIHBAGMKJ.IIHAMKCMNFB(i);
		}
		return num;
	}
}
