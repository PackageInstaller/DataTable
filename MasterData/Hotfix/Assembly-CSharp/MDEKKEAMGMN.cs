using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDEKKEAMGMN
{
	[CompilerGenerated]
	private sealed class LOGDOHGDJHM
	{
		public KIGIFPPMDJM code;

		public int stageLevel;

		public int stageId;

		public LOGDOHGDJHM()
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

		internal void IONALCKIEOG(GameObject go)
		{
			Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE((int)code.BJHIGAPDGBP, stageLevel, stageId);
		}
	}

	private AAMIONOAJFP PCDAIIGAMGH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button FEHHKIOHLHP;

	private Image EEAFCOJBFIK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MDEKKEAMGMN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PCDAIIGAMGH = new AAMIONOAJFP(IIOABMACGMK);
	}

	public void MHEEICBDOEE()
	{
		PCDAIIGAMGH?.MHEEICBDOEE();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(int PAPNJOHELJJ, KIGIFPPMDJM CLPIBAHMDDP, int HIAOAPEBEFG)
	{
		LOGDOHGDJHM CS_0024_003C_003E8__locals8 = new LOGDOHGDJHM();
		CS_0024_003C_003E8__locals8.code = CLPIBAHMDDP;
		CS_0024_003C_003E8__locals8.stageLevel = HIAOAPEBEFG;
		CS_0024_003C_003E8__locals8.stageId = PAPNJOHELJJ;
		if (PCDAIIGAMGH != null)
		{
			PCDAIIGAMGH.DAKALKDNIBH(CS_0024_003C_003E8__locals8.code, CS_0024_003C_003E8__locals8.stageLevel);
			MHCKECCEIAH.DCCGIKDBLPO(FEHHKIOHLHP).onClick = (GameObject go) =>
			{
				Singleton<BAOMMGKLFOI>.Instance.FNDDINAJCAE((int)CS_0024_003C_003E8__locals8.code.BJHIGAPDGBP, CS_0024_003C_003E8__locals8.stageLevel, CS_0024_003C_003E8__locals8.stageId);
			};
		}
	}

	public void AFGIMNHGIDF(uint CJKIMHCCNEJ)
	{
		EEAFCOJBFIK.fillAmount = (float)CJKIMHCCNEJ / 100f;
		if (PCDAIIGAMGH != null)
		{
			PCDAIIGAMGH.JDHONFBEKIM.text = CJKIMHCCNEJ + "%";
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FEHHKIOHLHP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnEnemy");
		EEAFCOJBFIK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HB");
	}
}
