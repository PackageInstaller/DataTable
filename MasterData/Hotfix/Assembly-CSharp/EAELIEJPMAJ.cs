using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EAELIEJPMAJ
{
	private bool MLAEJJNBIAI;

	private bool DICFMENCFFO;

	private string HAFJAMEHHNM;

	private Action<EAELIEJPMAJ> HGPCEMIIBBI;

	public LNBJJEKLKHM BICOPMKOPIK;

	private uint PAKJNBLLJEJ;

	private bool GFDABLKFBKG;

	private LMJGDLHMDPO IMANAFKHDDF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DLKGNKNFGEA;

	private Image JAKDJPNCGMH;

	private Image GCLAMIDCKEG;

	private RectTransform HDNOCBKKKCH;

	private RectTransform ONJEPNEHPFF;

	private Image IHOKAIMKAEC;

	private Text EHJJHDDOCPM;

	private SmoothMask HBIICEPNCLH;

	private Animator BDOHHLOOFPP;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	private RectTransform FPKEGPJIAHE;

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint PAKJNBLLJEJ)
	{
		BICOPMKOPIK = LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(IHCHOJFOAAJ);
		this.PAKJNBLLJEJ = PAKJNBLLJEJ;
		DCLHIBHKHKB.text = BICOPMKOPIK.LOFOELMBDBM.EFBNCCHMFCE;
		string iJIFPNKFDHP = $"Item_Icon_DormAct_{BICOPMKOPIK.LBCPPBDNACI}";
		GCLAMIDCKEG.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", iJIFPNKFDHP);
		HBIICEPNCLH.gameObject.SetActive(value: false);
		IJPPPMOLOPN();
		KBHKCIHMBBK(GFDABLKFBKG: false);
	}

	public void NMPNPCJEOOJ()
	{
		GPIGDKOCDBL();
		BDOHHLOOFPP.SetInteger("Switch", 1);
	}

	public void BAIMCHGAJMC(Action<EAELIEJPMAJ> GLOMABFJPLO)
	{
		HGPCEMIIBBI = GLOMABFJPLO;
	}

	public void KBHKCIHMBBK(bool GFDABLKFBKG)
	{
		this.GFDABLKFBKG = GFDABLKFBKG;
		BHMBNPHKLKN.interactable = !this.GFDABLKFBKG;
		int value = ((!this.GFDABLKFBKG) ? 3 : 2);
		if (!MLAEJJNBIAI || DICFMENCFFO)
		{
			value = 0;
		}
		BDOHHLOOFPP.SetInteger("Switch", value);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GPIGDKOCDBL()
	{
		MLAEJJNBIAI = true;
		DICFMENCFFO = false;
		if (Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
		{
			return;
		}
		if (BICOPMKOPIK.AKJFLNJEBCF == 1)
		{
			uint num = 0u;
			if (BICOPMKOPIK.PAPJDGEPNMB == 2)
			{
				num = BICOPMKOPIK.GCGALJKGBCI;
			}
			else
			{
				uint key = BICOPMKOPIK.IHCHOJFOAAJ;
				CHEOINENOOM dataById = LKPKEOCIFAI.FIKKCDPHNOO.GetDataById(PAKJNBLLJEJ, ignoreEmpty: true);
				if (dataById != null && dataById.CFPCCLPKFNF.ContainsKey(key))
				{
					num = dataById.CFPCCLPKFNF[key];
				}
			}
			if (num != 0)
			{
				MLAEJJNBIAI = Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(num);
				if (!MLAEJJNBIAI)
				{
					IMANAFKHDDF = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num, ignoreEmpty: true);
					HAFJAMEHHNM = "";
					if (IMANAFKHDDF != null)
					{
						HAFJAMEHHNM = IMANAFKHDDF.BFMLOLHOLPC.EFBNCCHMFCE;
					}
				}
			}
		}
		else if (BICOPMKOPIK.AKJFLNJEBCF == 2)
		{
			MLAEJJNBIAI = Singleton<CBKFICBBIIB>.Instance.EBHCIGHNKMH(BICOPMKOPIK.IHCHOJFOAAJ);
			if (!MLAEJJNBIAI)
			{
				uint dOIGOCDGIPI = 0u;
				uint num2 = 0u;
				foreach (KeyValuePair<uint, uint> item in BICOPMKOPIK.GOHLAPNFOGC)
				{
					dOIGOCDGIPI = item.Key;
					num2 = item.Value;
				}
				IHOKAIMKAEC.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
				EHJJHDDOCPM.text = num2.ToString();
			}
		}
		if (BICOPMKOPIK.NFNNCOGKONI != 0 && BICOPMKOPIK.NFNNCOGKONI != Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK)
		{
			DICFMENCFFO = true;
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BICOPMKOPIK.NFNNCOGKONI, ignoreEmpty: true);
			if (dataById2 != null)
			{
				HAFJAMEHHNM = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(280026), dataById2.LOFOELMBDBM.EFBNCCHMFCE);
			}
		}
	}

	private void IJPPPMOLOPN()
	{
		GPIGDKOCDBL();
		int value = (MLAEJJNBIAI ? 3 : 0);
		BDOHHLOOFPP.SetInteger("Switch", value);
		ONJEPNEHPFF.gameObject.SetActive(!MLAEJJNBIAI && BICOPMKOPIK.AKJFLNJEBCF == 2);
		if (Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
		{
			JAKDJPNCGMH.gameObject.SetActive(value: false);
			FPKEGPJIAHE.gameObject.SetActive(BICOPMKOPIK.NFNNCOGKONI != 0);
		}
		else
		{
			FPKEGPJIAHE.gameObject.SetActive(value: false);
			JAKDJPNCGMH.gameObject.SetActive(MLAEJJNBIAI && BICOPMKOPIK.AKJFLNJEBCF == 2);
		}
	}

	public EAELIEJPMAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (MLAEJJNBIAI)
			{
				if (DICFMENCFFO)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HAFJAMEHHNM);
				}
				else
				{
					HGPCEMIIBBI(this);
				}
			}
			else if (BICOPMKOPIK.AKJFLNJEBCF == 1)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HAFJAMEHHNM);
			}
			else if (BICOPMKOPIK.AKJFLNJEBCF == 2)
			{
				Action action = () =>
				{
					NMPNPCJEOOJ();
				};
				object[] lCHDHKPOFMB = new object[2] { BICOPMKOPIK, action };
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrBehaviourBuyDialog, lCHDHKPOFMB);
			}
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		JAKDJPNCGMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconPay");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ONJEPNEHPFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GoldConsume");
		IHOKAIMKAEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostIcon");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_Bar");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		FPKEGPJIAHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconFeature");
	}

	[CompilerGenerated]
	private void DJJGFPLEHMD()
	{
		NMPNPCJEOOJ();
	}

	[CompilerGenerated]
	private void DDNIAJLAHML(GameObject MDLJCPCEJCM)
	{
		if (MLAEJJNBIAI)
		{
			if (DICFMENCFFO)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HAFJAMEHHNM);
			}
			else
			{
				HGPCEMIIBBI(this);
			}
		}
		else if (BICOPMKOPIK.AKJFLNJEBCF == 1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HAFJAMEHHNM);
		}
		else if (BICOPMKOPIK.AKJFLNJEBCF == 2)
		{
			Action action = () =>
			{
				NMPNPCJEOOJ();
			};
			object[] lCHDHKPOFMB = new object[2] { BICOPMKOPIK, action };
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrBehaviourBuyDialog, lCHDHKPOFMB);
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
