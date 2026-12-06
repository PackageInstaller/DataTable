using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJMJBDHBCNK : global::IEHFMHJIOKH<ENNDBGGHLEC>
{
	private Text ALECGJNLLNK;

	private Text LJFJFJEGJGG;

	private Text DLOHGCHCJOH;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Image MGPLAELBANC;

	private Image EOIBHDJFAIM;

	private RectTransform HGNIDIJAEKN;

	private Action DALNIJFAHFB;

	public CJMJBDHBCNK(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		LJFJFJEGJGG = componentInChildren.GMBACJEEACH<Text>("mText_TextAllNum");
		DLOHGCHCJOH = componentInChildren.GMBACJEEACH<Text>("mText_Condition");
		FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		MGPLAELBANC = componentInChildren.GMBACJEEACH<Image>("mImage_RewardIcon");
		EOIBHDJFAIM = componentInChildren.GMBACJEEACH<Image>("mImage_RewardQuality");
		HGNIDIJAEKN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_AllReceived");
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = PHKMMPGAKNC;
	}

	public void KFEHMMKEJLO(Action JJKNCOLEFOO)
	{
		DALNIJFAHFB = JJKNCOLEFOO;
	}

	public override void OOBMAFNFHCM()
	{
		if (JPCDKDEOKMG == null)
		{
			return;
		}
		ENNDBGGHLEC jPCDKDEOKMG = JPCDKDEOKMG;
		ALECGJNLLNK.text = jPCDKDEOKMG.KJLPJPCEGBF() + "/" + jPCDKDEOKMG.FDIAGPAKCPI();
		LJFJFJEGJGG.text = "/" + jPCDKDEOKMG.FDIAGPAKCPI();
		int num = jPCDKDEOKMG.PIILJHGJDLO();
		int num2 = num - 1;
		for (int i = 0; i < num; i++)
		{
			if (jPCDKDEOKMG.FJIFFLAONCF(i) == EBMJOALOLCG.CannotReceive)
			{
				num2 = i;
				break;
			}
		}
		bool flag = jPCDKDEOKMG.OCHOBNJJEEC();
		if (flag)
		{
			HGNIDIJAEKN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			OCJJGAOBAFC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			DLOHGCHCJOH.text = HOMJKCMHFCE.OEFJKLGKDEC(103099);
		}
		else
		{
			uint num3 = jPCDKDEOKMG.FEFGHHIJJJL(num2) - jPCDKDEOKMG.KJLPJPCEGBF();
			if (num3 == 0)
			{
				HGNIDIJAEKN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				OCJJGAOBAFC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			}
			else
			{
				HGNIDIJAEKN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				OCJJGAOBAFC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				DLOHGCHCJOH.text = HOMJKCMHFCE.CEKDGPMKOLP(103098, num3.ToString());
			}
		}
		HCCCMKBBEIF.transform.parent.gameObject.BOCNBCKMHOI(flag);
		HCCCMKBBEIF.gameObject.BOCNBCKMHOI(flag);
		uint num4 = jPCDKDEOKMG.NCEFMIFJJIE(num2);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num4);
		MGPLAELBANC.sprite = APCFNMEIDEM.JDOODAFMHIC(num4);
		EOIBHDJFAIM.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
	}

	private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke();
	}
}
