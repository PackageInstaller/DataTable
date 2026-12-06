using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

public class PKGENPEBIBC : JMKLFMHKNJN, JGJBDCBPIIK
{
	[CompilerGenerated]
	private readonly string PFEEELPHPCF__BackingField;

	private bool ENMIPFGLBHD;

	private int PJAPABLNBMF;

	private int HDCNOGFEIFI;

	private float KMFNIOKKHED;

	private float DNFPLPJENID;

	private float KLGDLKCNPCM;

	public override JNJPLOALDLK AFBJKPILLPH => JNJPLOALDLK.Area;

	public override string MLKAKGIKFBM
	{
		[CompilerGenerated]
		get
		{
			return PFEEELPHPCF__BackingField;
		}
	}

	public void CIAEDPEJOJI(bool NJCHPBOKJLK, int NIBPJNFAFLJ, int BGHNGDJOPPC, float LECHOOBAHMN, float MJJMDPKGPJC)
	{
		ENMIPFGLBHD = NJCHPBOKJLK;
		PJAPABLNBMF = NIBPJNFAFLJ;
		HDCNOGFEIFI = BGHNGDJOPPC;
		DNFPLPJENID = LECHOOBAHMN;
		KLGDLKCNPCM = MJJMDPKGPJC;
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
	}

	[CompilerGenerated]
	private bool AKCPGKEPLEK(LJPIDECHBCG DMLAAAJAFLL)
	{
		return DMLAAAJAFLL.DIODKDCNOPM == HDCNOGFEIFI;
	}

	public void GBEMBCBMCOL(JMKLFMHKNJN FJBJFMGEHNK, NABMCNJNNHG ADLDMHBDEBF)
	{
		if (ADLDMHBDEBF == NABMCNJNNHG.Enter || ADLDMHBDEBF == NABMCNJNNHG.Stay)
		{
			List<LJPIDECHBCG> list = FJBJFMGEHNK.NONJLMHBFPP();
			bool flag = false;
			if (PJAPABLNBMF == 0)
			{
				flag = true;
			}
			else if (PJAPABLNBMF == 1)
			{
				flag = list.Exists((LJPIDECHBCG DMLAAAJAFLL) => DMLAAAJAFLL.MCECGOJNAPA == HDCNOGFEIFI);
			}
			else if (PJAPABLNBMF == 2)
			{
				flag = list.Exists((LJPIDECHBCG DMLAAAJAFLL) => DMLAAAJAFLL.DIODKDCNOPM == HDCNOGFEIFI);
			}
			if (!flag)
			{
				return;
			}
			switch (ADLDMHBDEBF)
			{
			case NABMCNJNNHG.Enter:
				if (FJBJFMGEHNK is GBKHJPLILON)
				{
					GBKHJPLILON obj = FJBJFMGEHNK as GBKHJPLILON;
					obj.POADHODGPFC(ALOICNOIAHL.Light_Ring, JADBCDLKNMM: true);
					obj.CKPIDOKBKDO();
				}
				break;
			case NABMCNJNNHG.Stay:
			{
				Vector3 vector = FJBJFMGEHNK.NPOBPNMFFBB.position - NPOBPNMFFBB.position;
				if (vector.x * vector.x + vector.y * vector.y < KLGDLKCNPCM * KLGDLKCNPCM)
				{
					FJBJFMGEHNK.NPOBPNMFFBB.position = NPOBPNMFFBB.position + vector.normalized * KLGDLKCNPCM;
				}
				break;
			}
			}
		}
		else if (FJBJFMGEHNK is GBKHJPLILON)
		{
			GBKHJPLILON obj2 = FJBJFMGEHNK as GBKHJPLILON;
			obj2.POADHODGPFC(ALOICNOIAHL.Light_Ring, JADBCDLKNMM: false);
			obj2.NOPJFMNKHJD();
		}
	}

	public PKGENPEBIBC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 139 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void GGMBBFPLMHH()
	{
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		base.GGMBBFPLMHH();
		ENMIPFGLBHD = false;
		PJAPABLNBMF = 0;
		HDCNOGFEIFI = 0;
		DNFPLPJENID = 0f;
		KLGDLKCNPCM = 0f;
		KMFNIOKKHED = 0f;
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		KMFNIOKKHED += PBJNMIALFIJ;
		if (KMFNIOKKHED >= DNFPLPJENID)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().GILEEBJBKCJ(HLOFELBABKB.FJBJIMNABMH, NPOBPNMFFBB);
			HHDHEEPJKHB();
		}
	}

	[CompilerGenerated]
	private bool MABFCCBJLOB(LJPIDECHBCG DMLAAAJAFLL)
	{
		return DMLAAAJAFLL.MCECGOJNAPA == HDCNOGFEIFI;
	}
}
