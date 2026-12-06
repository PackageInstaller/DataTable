using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MAKOFJCDDEB
{
	private bool JJACHJOEOLD;

	private static readonly int MOMJPJODJGC = Animator.StringToHash("Selected");

	private int FEEJEHECLHL;

	private int EFIOALJNAPP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KODCGDNPBPJ;

	private GFButton EIKEJBEIJJP;

	private RectTransform ONAHKCACMHK;

	private RectTransform KLNMLLALOHJ;

	private Animator HJEIEOLKEDN;

	private Text MDPHBEDHNFI;

	private RectTransform HFGHFMJGDEH;

	private void GINGKKAFKPM()
	{
		JJACHJOEOLD = !JJACHJOEOLD;
		ANIDGCJGPFG();
	}

	public void JAFBHAPKPPP(int PAPJDGEPNMB, int FAMHNPEIEFP, int KPCMHDOHKKI, KBCDOBMMMBL GKKDLCGGJMI)
	{
		if (GKKDLCGGJMI != null)
		{
			FEEJEHECLHL = PAPJDGEPNMB;
			EFIOALJNAPP = FAMHNPEIEFP;
			JJACHJOEOLD = true;
			if (IIOABMACGMK.childCount < 2)
			{
				Object.Instantiate(HFGHFMJGDEH, IIOABMACGMK, worldPositionStays: false);
			}
			ANIDGCJGPFG();
			KODCGDNPBPJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398121), KPCMHDOHKKI + 1);
			ButtonEventTriggerListener.GMBACJEEACH(EIKEJBEIJJP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				GINGKKAFKPM();
			};
			string gPALAOGNKJC = HOMJKCMHFCE.OEFJKLGKDEC(823010, GKKDLCGGJMI.FPKMLNMLAIN);
			EPINPGKKGAG(IIOABMACGMK.GetChild(1), gPALAOGNKJC, GKKDLCGGJMI.IBMDJBHLJBM);
		}
	}

	[CompilerGenerated]
	private void INBBEBAHLFN(GameObject PJIBLJBPEAO)
	{
		GINGKKAFKPM();
	}

	private void EPINPGKKGAG(Transform FCMKJABEDAA, string GPALAOGNKJC, RepeatedField<uint> GDFKNGDGPMK)
	{
		if (GDFKNGDGPMK == null)
		{
			return;
		}
		LuaBindingNew component = FCMKJABEDAA.GetComponent<LuaBindingNew>();
		Transform transform = component.GMBACJEEACH<Transform>("mTrans_Info");
		Transform lFKLGBPNKOF = component.GMBACJEEACH<Transform>("mTrans_Info1");
		component.GMBACJEEACH<Text>("mText_Title").text = GPALAOGNKJC;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < GDFKNGDGPMK.Count; j++)
		{
			uint num = GDFKNGDGPMK[j];
			Transform iIFNEBFEMAN = null;
			if (transform.childCount > j)
			{
				iIFNEBFEMAN = transform.GetChild(j);
			}
			JAIPELEEJMM jAIPELEEJMM = new JAIPELEEJMM(transform, lFKLGBPNKOF, iIFNEBFEMAN);
			jAIPELEEJMM.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (FEEJEHECLHL == 1)
			{
				LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(num);
				if (dataById != null)
				{
					jAIPELEEJMM.MEGBENKDIPG(dataById.MOLMKCBPIAH.EFBNCCHMFCE);
				}
			}
			else if (FEEJEHECLHL == 2)
			{
				DevelopProperty developProperty = (DevelopProperty)num;
				DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.ToString());
				if (dOJMNCEFIOO != null)
				{
					jAIPELEEJMM.MEGBENKDIPG(dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE);
				}
			}
		}
	}

	public MAKOFJCDDEB(Transform NMMILDIJDLE, Transform LFKLGBPNKOF, Transform IIFNEBFEMAN = null)
	{
		if (null == IIFNEBFEMAN)
		{
			IIFNEBFEMAN = Object.Instantiate(LFKLGBPNKOF, NMMILDIJDLE, worldPositionStays: false);
		}
		CABFAEFNFJI(IIFNEBFEMAN);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KODCGDNPBPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTittle");
		EIKEJBEIJJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TopTitle");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		KLNMLLALOHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info1");
		HJEIEOLKEDN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TopTitle");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void MHEEICBDOEE()
	{
	}

	private void ANIDGCJGPFG()
	{
		HJEIEOLKEDN.SetBool(MOMJPJODJGC, !JJACHJOEOLD);
		IIOABMACGMK.GetChild(1).KJKHOEOBEPE(JJACHJOEOLD);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
