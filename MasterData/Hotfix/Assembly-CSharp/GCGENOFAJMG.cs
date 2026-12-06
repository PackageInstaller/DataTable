using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class GCGENOFAJMG : global::GHFAAMMIEKH<NIACKOMFEFG>
{
	protected float HANPKNHMLMP;

	private uint FMCHAMCOODD;

	private Vector3[] OIGBHKDFKEI;

	private bool PGLCBGMGMCP;

	private bool PNHNGGBBJCN;

	private float DHKABODFMMF;

	private bool DHKNDFMPLCP;

	private float NJGCGOJGPDB;

	private float PCBBLBAGLCP;

	private readonly List<Vector3> BKLMBHJNFOJ = new List<Vector3>();

	private void NAOPMOCBCKI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	public GCGENOFAJMG(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (HANPKNHMLMP > 0f)
		{
			HANPKNHMLMP -= Time.deltaTime;
			if (HANPKNHMLMP <= 0f)
			{
				KIKIGOOBEJP();
			}
		}
	}

	private void BJLKAPNONBJ()
	{
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL);
		if (IAMNDCLKDIB.CLJGAJIEIFP)
		{
			FMCHAMCOODD = dataById.OIHHDNKLBAC.PKJAADNPLEP;
			OIGBHKDFKEI = dataById.OIHHDNKLBAC.ICEOIIDLMPF;
			PGLCBGMGMCP = dataById.OIHHDNKLBAC.PHPIALPBGJA;
			return;
		}
		FMCHAMCOODD = dataById.HBJPKHKLGKD.FMCHAMCOODD;
		OIGBHKDFKEI = dataById.HBJPKHKLGKD.OIGBHKDFKEI;
		PGLCBGMGMCP = dataById.HBJPKHKLGKD.LAGIDPDMJEH;
		PNHNGGBBJCN = dataById.HBJPKHKLGKD.EJIJDBJPIGF;
		DHKABODFMMF = dataById.HBJPKHKLGKD.DEILIDDKFMJ;
		DHKNDFMPLCP = dataById.HBJPKHKLGKD.ECJLFMNOMJF;
		NJGCGOJGPDB = dataById.HBJPKHKLGKD.NFGAFNGCBHL;
	}

	private void FJJILBMMCDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	protected override void HPEMFOAJBLD()
	{
		HANPKNHMLMP = 0f;
		MKOIOAEECMH mKOIOAEECMH = MKOIOAEECMH.kNone;
		if (PEIMNEINELE.AHIHNDPHAFC.LEGBLLBBMDP)
		{
			BJLKAPNONBJ();
			BKLMBHJNFOJ.Clear();
			IReadOnlyList<long> readOnlyList = PEIMNEINELE.DKOAFMOOAJI.NHDJJBNMKBM(IAMNDCLKDIB.MBKFGKEGDKO);
			long[] array = new long[readOnlyList.Count];
			int num = 0;
			foreach (long item in readOnlyList)
			{
				if (!PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(item).LADOMFNPHAO)
				{
					array[num] = item;
					num++;
				}
			}
			long[] array2 = array;
			foreach (long bJHIGAPDGBP in array2)
			{
				HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(bJHIGAPDGBP);
				if (hCMEGELGGDA != null)
				{
					BKLMBHJNFOJ.Add(hCMEGELGGDA.AMPNKEIAONA);
				}
			}
			Vector3 vector = LAPHFPGPNCG.POACBALODHI(BKLMBHJNFOJ);
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.HENIFNGPLIL(vector);
			vector.y = nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC();
			FHIDFFIPLAC dataById = LKPKEOCIFAI.BCJLNMALBMP.GetDataById(FMCHAMCOODD, ignoreEmpty: true);
			mKOIOAEECMH = (MKOIOAEECMH)(dataById?.PEHPKKFOKGN ?? 0);
			DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(603u, IAMNDCLKDIB.MBKFGKEGDKO, vector);
			dNJBEJGCEKM.HPBNKJPDKIC("RoleIDs", (object)array);
			dNJBEJGCEKM.HPBNKJPDKIC("BornPerformance", (object)dataById);
			dNJBEJGCEKM.HPBNKJPDKIC("BornPoints", (object)OIGBHKDFKEI);
			dNJBEJGCEKM.HPBNKJPDKIC("WatchEnemy", (object)PGLCBGMGMCP);
			PDMFIEDJGGJ pDMFIEDJGGJ = default;
			pDMFIEDJGGJ.EJIJDBJPIGF = PNHNGGBBJCN;
			pDMFIEDJGGJ.DEILIDDKFMJ = DHKABODFMMF;
			pDMFIEDJGGJ.ECJLFMNOMJF = DHKNDFMPLCP;
			pDMFIEDJGGJ.NFGAFNGCBHL = NJGCGOJGPDB;
			dNJBEJGCEKM.HPBNKJPDKIC("BossSpawnFadeData", (object)pDMFIEDJGGJ);
			dNJBEJGCEKM.HPBNKJPDKIC("TriggerId", (object)FDGBMNHFJAL);
			switch (mKOIOAEECMH)
			{
			case MKOIOAEECMH.kNone:
				if (PGLCBGMGMCP)
				{
					HANPKNHMLMP = (float)LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA / 60f + 0.5f;
				}
				break;
			case MKOIOAEECMH.kAirborne:
				HANPKNHMLMP = (float)LKPKEOCIFAI.CAHFMCNKGKL.NFMNPJBDKIK / 60f + 0.5f;
				break;
			case MKOIOAEECMH.kBoss:
				Singleton<MessageSystemEx>.Instance.AddListener(610u, FJJILBMMCDP);
				break;
			case MKOIOAEECMH.kRun:
				Singleton<MessageSystemEx>.Instance.AddListener(640u, NAOPMOCBCKI);
				HANPKNHMLMP = 10f;
				break;
			case MKOIOAEECMH.kNoeffect:
				HANPKNHMLMP = (float)LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA / 60f + 0.5f;
				break;
			case MKOIOAEECMH.kOneFrame:
				HANPKNHMLMP = 0f;
				break;
			}
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(dNJBEJGCEKM);
		}
		if (HANPKNHMLMP <= 0f && MKOIOAEECMH.kBoss != mKOIOAEECMH && MKOIOAEECMH.kRun != mKOIOAEECMH)
		{
			KIKIGOOBEJP();
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		HANPKNHMLMP = 0f;
		Singleton<MessageSystemEx>.Instance.RemoveListener(610u, FJJILBMMCDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(640u, NAOPMOCBCKI);
	}
}
