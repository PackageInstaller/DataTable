using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGLKPIGDAOJ
{
	private uint HHIGMHJBDFC;

	private List<MJHJCPICCOD> PBNPHDDDOHB = new List<MJHJCPICCOD>();

	private bool JJDJCLLIDJM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image AGOKBDPADPF;

	private Text ALECGJNLLNK;

	private Text IBNFKIFFBFA;

	private Text EGGFMCMCMOK;

	private Text ACGLEOGCEBB;

	private Button HHLCCPMCHCB;

	private Button MFOACPGPPMN;

	private RectTransform GMJGMENDLDL;

	private Animation LDNGBMGPJHJ;

	private CanvasGroup IEALJDICHMG;

	private RectTransform HEKFFJKGABP;

	private RectTransform ELFOKGEGEKL;

	public void MHEEICBDOEE()
	{
		KKGGKIDOGJK();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void FLECICAJEDK(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		if (JJDJCLLIDJM)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260180));
			Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
		}
	}

	public CGLKPIGDAOJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<DKLFMKBIOFE>.Instance.JLMHCBNPNEL(HHIGMHJBDFC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				if (JJDJCLLIDJM)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
				}
				else
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260180));
					Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
				}
			}
		});
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		KKGGKIDOGJK();
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = FHFNGGGOEKD;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		int num = Singleton<DKLFMKBIOFE>.Instance.FMEECEPEIEH(HHIGMHJBDFC);
		PLLGEJICDCK dataById = LKPKEOCIFAI.MPGAJJHJCEH.GetDataById(HHIGMHJBDFC);
		uint num2 = Singleton<DKLFMKBIOFE>.Instance.CCLCGNAMMBL(HHIGMHJBDFC);
		uint num3 = dataById.HBKAGACFDJP;
		AGOKBDPADPF.fillAmount = ((num == 2) ? 1f : (1f * (float)num2 / (float)num3));
		uint num4 = ((num == 2) ? num3 : num2);
		ALECGJNLLNK.text = $"{num4}/{num3}";
		IBNFKIFFBFA.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
		ACGLEOGCEBB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260130), dataById.MMBHAHKENPM);
		HHLCCPMCHCB.gameObject.SetActive(num == 1);
		MFOACPGPPMN.gameObject.SetActive(num == 0);
		LDNGBMGPJHJ.gameObject.SetActive(num == 2);
		if (num == 2)
		{
			LDNGBMGPJHJ.enabled = false;
			IEALJDICHMG.alpha = 1f;
		}
		else
		{
			LDNGBMGPJHJ.enabled = true;
			IEALJDICHMG.alpha = 0f;
		}
		MapField<uint, uint> mapField = dataById.IEJMHKIGCLA;
		JJDJCLLIDJM = false;
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HEKFFJKGABP, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			mJHJCPICCOD.OEHACFHOMIH(num == 2);
			PBNPHDDDOHB.Add(mJHJCPICCOD);
			JJDJCLLIDJM = true;
		}
		ELFOKGEGEKL.gameObject.SetActive(dataById.PAPJDGEPNMB == 1);
	}

	private void KKGGKIDOGJK()
	{
		for (int num = PBNPHDDDOHB.Count - 1; num >= 0; num--)
		{
			PBNPHDDDOHB.get_Item(num).MHEEICBDOEE();
		}
		PBNPHDDDOHB.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IBNFKIFFBFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mTex_Title");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		LDNGBMGPJHJ = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnim_Finished");
		IEALJDICHMG = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas_Finished");
		HEKFFJKGABP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Com");
		ELFOKGEGEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Daily");
	}

	[CompilerGenerated]
	private void INGBGKMLGNM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1511u, this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		PLLGEJICDCK dataById = LKPKEOCIFAI.MPGAJJHJCEH.GetDataById(HHIGMHJBDFC);
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.HDJGHIGNODI) && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			int iHCHOJFOAAJ = int.Parse(dataById.HDJGHIGNODI);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(iHCHOJFOAAJ);
		}
	}
}
