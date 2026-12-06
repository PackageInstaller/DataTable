using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FBBCOPIEGBM : NAJPGFAPCFK
{
	private bool CMAHFJAIAFH;

	private float NDHODBALBCJ;

	private long PNOAMGEADBG;

	private void NLPCDMLGNFB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DBKDFKOEEIF.RemoveListener(614u, NLPCDMLGNFB);
		CMAHFJAIAFH = true;
	}

	public bool CHBHOPHEGHL()
	{
		return CMAHFJAIAFH;
	}

	public void Start(MLGCBFDMNPA LBAGFFMFJLC, GCENHIFKCIF NOKEFCCMOLA)
	{
		CMAHFJAIAFH = true;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(NOKEFCCMOLA.DHBMJMFFEKP.GPNEDNDNELJ);
		if (gEDOJPFMCMG == null || gEDOJPFMCMG.AEMIODFJKKJ == null)
		{
			return;
		}
		if (gEDOJPFMCMG is HCMEGELGGDA iOJPEFJHEJM && NOKEFCCMOLA.DHBMJMFFEKP.NMPDLPHEMLK == 5)
		{
			CMAHFJAIAFH = false;
			PNOAMGEADBG = NOKEFCCMOLA.DHBMJMFFEKP.GPNEDNDNELJ;
			PGLLLJNDINB(iOJPEFJHEJM);
			return;
		}
		if (gEDOJPFMCMG is HCMEGELGGDA { OMPGGEAPCHA: ANGFNEBMJNJ.kBoss } hCMEGELGGDA)
		{
			if (hCMEGELGGDA.GFBBPOKJGNF != GFBBPOKJGNF.kDead && hCMEGELGGDA.GFBBPOKJGNF != GFBBPOKJGNF.kDying)
			{
				LBAGFFMFJLC.DBKDFKOEEIF.AddListener(614u, NLPCDMLGNFB);
				NDHODBALBCJ = -1f;
				CMAHFJAIAFH = false;
			}
			else
			{
				NKPCJIMOOLG.NHADPLDNKPF($"BOSS{hCMEGELGGDA.GPNEDNDNELJ}当前存活状态为{hCMEGELGGDA.GFBBPOKJGNF}却试图执行死亡演出");
			}
		}
		IKLOPGBMBPM.OONAGIBANIC(NOKEFCCMOLA);
	}

	public FBBCOPIEGBM()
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

	public void Update()
	{
		if (NDHODBALBCJ > 0f)
		{
			NDHODBALBCJ -= Time.deltaTime;
			if (NDHODBALBCJ <= 0f)
			{
				FGAFNDDKIAC();
			}
		}
	}

	private void PGLLLJNDINB(HCMEGELGGDA IOJPEFJHEJM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(606u, IOJPEFJHEJM.AEMIODFJKKJ.JLJJLHALGAD, LKPKEOCIFAI.CAHFMCNKGKL.JBMPKONLDIA / 60);
		GameRoot.Instance.ICHKGJAMJHP(LHAKAMMMCHM: false);
		IOJPEFJHEJM.MLFFOFGAFJG();
		NDHODBALBCJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.OGCAEMJPPKJ + 1f;
	}

	private void FGAFNDDKIAC()
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(PNOAMGEADBG);
		GameRoot.Instance.ICHKGJAMJHP(LHAKAMMMCHM: true);
		hCMEGELGGDA.EMFJKJBLINN();
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		Singleton<MessageSystemEx>.Instance.SendMessage(221003u, gEDOJPFMCMG, gEDOJPFMCMG);
		CMAHFJAIAFH = true;
	}
}
