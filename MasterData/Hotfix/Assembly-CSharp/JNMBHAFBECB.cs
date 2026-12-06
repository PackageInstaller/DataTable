using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JNMBHAFBECB
{
	public bool AEMBKGEGPNE;

	public bool KPEGDNEHICJ;

	public string DOENJMFOPIF;

	public uint EMOAEIIAJCD;

	private long LGFAONMHIMA;

	private ECBFEHIABAI AMMIMNMLBLG;

	private uint HCOLLLCGMPO;

	private Action OBCBPFPFOEO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Text FJEAONFIMDO;

	private Image HOGCFPHKAKH;

	private Image FEPDECIBKFA;

	private GFButton FFMKONOGMHJ;

	private Text AEAEMNGPIFA;

	private Image GBFOHBFDIOM;

	private Animator KNLOEPNJDIK;

	private RectTransform ODPBMDNMGDH;

	private Image GBPKIOJKBPO;

	[CompilerGenerated]
	private void DDNIAJLAHML(GameObject PJIBLJBPEAO)
	{
		OBCBPFPFOEO?.Invoke();
	}

	public void KBHKCIHMBBK(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public JNMBHAFBECB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OBCBPFPFOEO?.Invoke();
		};
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint EMOAEIIAJCD, long LGFAONMHIMA, Action BIFACKGDONA)
	{
		this.EMOAEIIAJCD = EMOAEIIAJCD;
		this.LGFAONMHIMA = LGFAONMHIMA;
		OBCBPFPFOEO = BIFACKGDONA;
		AMMIMNMLBLG = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(EMOAEIIAJCD);
		if (AMMIMNMLBLG != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(AMMIMNMLBLG.GFMKHIGMOAG);
			GBFOHBFDIOM.sprite = LAAOOEIGHKJ.CBCCOEEJCOB(AMMIMNMLBLG.HJANMMINPGN);
			ODPBMDNMGDH.KJKHOEOBEPE(AMMIMNMLBLG.PAPJDGEPNMB == 2);
			HCOLLLCGMPO = Singleton<JEJFJPOIEMN>.Instance.LOOPDJFGLIH(EMOAEIIAJCD);
			LAAOOEIGHKJ.EGLKJCPBMCJ(FEPDECIBKFA, HOGCFPHKAKH, HCOLLLCGMPO);
			if (AMMIMNMLBLG.LEIAGFOPDHJ == 1)
			{
				GBPKIOJKBPO.sprite = LAAOOEIGHKJ.CBCCOEEJCOB("UIRes/Sprites/ActivityMiniGame/TpsShoot/Img_TpsShootLevelList_TypeBgChallenge");
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(410501);
			}
			else if (AMMIMNMLBLG.LEIAGFOPDHJ == 2)
			{
				GBPKIOJKBPO.sprite = LAAOOEIGHKJ.CBCCOEEJCOB("UIRes/Sprites/ActivityMiniGame/TpsShoot/Img_TpsShootLevelList_TypeBgDepend");
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(410502);
			}
			else if (AMMIMNMLBLG.LEIAGFOPDHJ == 3)
			{
				GBPKIOJKBPO.sprite = LAAOOEIGHKJ.CBCCOEEJCOB("UIRes/Sprites/ActivityMiniGame/TpsShoot/Img_TpsShootLevelList_TypeBgScore");
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(420009);
			}
			PJMOFPFFLAO();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		HOGCFPHKAKH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Shadow");
		FEPDECIBKFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Record");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GBFOHBFDIOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ODPBMDNMGDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgEndless");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	private void PJMOFPFFLAO()
	{
		if (AMMIMNMLBLG == null)
		{
			return;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - LGFAONMHIMA;
		uint num2 = AMMIMNMLBLG.AONOBFFFPFK * 60;
		AEMBKGEGPNE = num >= 0 && num >= num2;
		KPEGDNEHICJ = Singleton<JEJFJPOIEMN>.Instance.JBCLJKHDFHI(EMOAEIIAJCD);
		if (AEMBKGEGPNE && KPEGDNEHICJ)
		{
			KNLOEPNJDIK.SetBool("Bool", value: true);
		}
		else
		{
			KNLOEPNJDIK.SetBool("Bool", value: false);
		}
		if (!AEMBKGEGPNE)
		{
			DOENJMFOPIF = NJLJGIPKOMP.DPNHHMCGAOC(LGFAONMHIMA + num2);
			DOENJMFOPIF = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420005), DOENJMFOPIF);
			AEAEMNGPIFA.text = DOENJMFOPIF;
		}
		else if (!KPEGDNEHICJ)
		{
			DOENJMFOPIF = "";
			for (int i = 0; i < AMMIMNMLBLG.AKJFLNJEBCF.Count; i++)
			{
				_ = AMMIMNMLBLG.AKJFLNJEBCF[i];
				DOENJMFOPIF = HOMJKCMHFCE.OEFJKLGKDEC(596043);
			}
			AEAEMNGPIFA.text = DOENJMFOPIF;
		}
		else if (AMMIMNMLBLG.LEIAGFOPDHJ == 2 && AMMIMNMLBLG.PAPJDGEPNMB == 1)
		{
			if (HCOLLLCGMPO != 0)
			{
				uint num3 = Singleton<JEJFJPOIEMN>.Instance.BFDGBFLMHAF(EMOAEIIAJCD);
				if (AMMIMNMLBLG.FABLLFFFNCE == 1)
				{
					AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410512), num3 + "%");
				}
				else if (AMMIMNMLBLG.FABLLFFFNCE == 2)
				{
					AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410513), num3);
				}
			}
			else
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(410031);
			}
		}
		else if (AMMIMNMLBLG.LEIAGFOPDHJ == 3)
		{
			uint num4 = Singleton<JEJFJPOIEMN>.Instance.BNMAPLELHNL(EMOAEIIAJCD);
			if (num4 != 0)
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(420010) + "  " + num4;
			}
			else
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(410031);
			}
		}
		else if (HCOLLLCGMPO != 0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(Singleton<JEJFJPOIEMN>.Instance.HPGBMBOMGND(EMOAEIIAJCD));
			string arg = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410032), arg);
		}
		else
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(410031);
		}
	}

	public void LKOLLIOIEBI()
	{
		PJMOFPFFLAO();
	}

	public void MHEEICBDOEE()
	{
	}
}
