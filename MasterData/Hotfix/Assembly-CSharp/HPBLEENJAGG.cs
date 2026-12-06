using CommonFrameWork;
using UnityEngine;

public class HPBLEENJAGG : NAJPGFAPCFK
{
	private float HANPKNHMLMP;

	public bool CHBHOPHEGHL()
	{
		return HANPKNHMLMP <= 0f;
	}

	public void Start(MLGCBFDMNPA LBAGFFMFJLC, GCENHIFKCIF NOKEFCCMOLA)
	{
		IKLOPGBMBPM.OONAGIBANIC(NOKEFCCMOLA);
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(NOKEFCCMOLA.LMMBDNFJJBN.GPNEDNDNELJ);
		if (NOKEFCCMOLA.LMMBDNFJJBN.KJDNJGKANLC != 0)
		{
			IBNMKMMAJFP.PKHPBLOBLMI pKHPBLOBLMI = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(NOKEFCCMOLA.LMMBDNFJJBN.KJDNJGKANLC).BHLJKHKPMED;
			CJNHBNIKHAO cJNHBNIKHAO = Singleton<INILNBIPACN>.Instance.IDOCLMMMDFD(pKHPBLOBLMI.OPGMMCKPDLJ, new HBLOAPNMMHD((GEDOJPFMCMG)hCMEGELGGDA), hCMEGELGGDA.GPNEDNDNELJ);
			cJNHBNIKHAO?.PADJHECFOCO();
			cJNHBNIKHAO?.JHBDBMCLKCK(Vector3.one);
			cJNHBNIKHAO?.IKFEKJOELCN(hCMEGELGGDA.AMPNKEIAONA);
		}
		int num = LKPKEOCIFAI.NFHGNKKDPII.KBKMDOPFHFO;
		HANPKNHMLMP = (float)num / 60f + 1f;
		LBAGFFMFJLC.DBKDFKOEEIF.SendMessage(221032u, hCMEGELGGDA.BHHDFGNPJGE.DNDDFBCEICN, HANPKNHMLMP);
	}

	public HPBLEENJAGG()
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
		HANPKNHMLMP -= Time.deltaTime;
	}
}
