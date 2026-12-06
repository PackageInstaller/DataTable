using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHGAPPCFKGL
{
	public Dictionary<int, HIMKENIOIOH> JGBKDGIANMN;

	public Dictionary<int, CNIHEGJDDHA> AELPKJJDEGP;

	public Dictionary<Transform, HIMKENIOIOH> OGKNHDBOCDN;

	private Color OIPDILPKIKJ;

	public bool MLAEJJNBIAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ACMCHBPIFLH;

	private RectTransform OCMIJFGFBEA;

	private RectTransform MPAOGACEBNO;

	private RectTransform GOJBILDFLFL;

	private RectTransform LEAMIGDFHHB;

	private RectTransform MFLNJIICNHA;

	private RectTransform MCLKBLKIGFP;

	private Image GEJDEBKKECA;

	private Image IOLEJJNPNLG;

	private Image KJFENMLFHMC;

	private RectTransform LBJAMBJGDIO;

	private RectTransform GBCDAGCKECJ;

	private RectTransform IHCFPJCJIFB;

	private RectTransform FFIJGFIFGCF;

	private Component NOMAILAICGK;

	public Transform HOODHEPCCMM => IIOABMACGMK;

	public void DDGPFCOPLBM(AAINJJBBNDM IAODALOHIHI, CNIHEGJDDHA DMLAAAJAFLL)
	{
		OCMIJFGFBEA.gameObject.SetActive(value: true);
		PJONNKFHGCN(IAODALOHIHI, DMLAAAJAFLL, MFLNJIICNHA, 2);
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).ONLMOJLMPAL(2);
		if (DMLAAAJAFLL.IHCHOJFOAAJ != 0 && !Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(DMLAAAJAFLL.IHCHOJFOAAJ))
		{
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).ENNGFELMGOO(OIPDILPKIKJ);
		}
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).OIACMJMBKGC(HAMJCPFIONN: false);
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).HLKBHELCHEE(HAMJCPFIONN: true);
		GBCDAGCKECJ.gameObject.SetActive(value: true);
	}

	public void ACDAOFKOPMB()
	{
		ACMCHBPIFLH.gameObject.SetActive(value: false);
		OCMIJFGFBEA.gameObject.SetActive(value: false);
		GOJBILDFLFL.gameObject.SetActive(value: false);
		GBCDAGCKECJ.gameObject.SetActive(value: false);
	}

	public HIMKENIOIOH NCABDCLLBLF(AAINJJBBNDM IAODALOHIHI, CNIHEGJDDHA DMLAAAJAFLL, int JFDBEBMJNEE, int FDFDMHAIGAM)
	{
		Transform transform = IHCFPJCJIFB;
		switch (FDFDMHAIGAM)
		{
		case 0:
			transform = IHCFPJCJIFB;
			break;
		case 1:
			transform = ACMCHBPIFLH;
			break;
		case 2:
			transform = FFIJGFIFGCF;
			break;
		}
		if (transform == null)
		{
			return null;
		}
		PJONNKFHGCN(IAODALOHIHI, DMLAAAJAFLL, transform, 1);
		if (OGKNHDBOCDN.TryGetValue(transform, out var value))
		{
			value.ONLMOJLMPAL(1);
			bool flag = DMLAAAJAFLL.IHCHOJFOAAJ != 0 && !Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(DMLAAAJAFLL.IHCHOJFOAAJ);
			switch (FDFDMHAIGAM)
			{
			case 0:
				if (flag)
				{
					value.ENNGFELMGOO(OIPDILPKIKJ);
				}
				value.OIACMJMBKGC(HAMJCPFIONN: false);
				value.HLKBHELCHEE(HAMJCPFIONN: true);
				break;
			case 1:
				if (DMLAAAJAFLL.FHGHOBHELNK.Count == 1)
				{
					if (flag)
					{
						value.MNABPNCEFHH(OIPDILPKIKJ);
					}
					value.OIACMJMBKGC(JFDBEBMJNEE != 0);
				}
				else if (DMLAAAJAFLL.FHGHOBHELNK.Count == 2)
				{
					value.OIACMJMBKGC(HAMJCPFIONN: false);
					if (flag)
					{
						value.ENNGFELMGOO(OIPDILPKIKJ);
						value.AFNCKIIMKBA(OIPDILPKIKJ);
					}
					value.HLKBHELCHEE(JFDBEBMJNEE != 0);
					value.OAKEBKAIGGF(JFDBEBMJNEE != 0);
				}
				else if (DMLAAAJAFLL.FHGHOBHELNK.Count >= 3)
				{
					if (flag)
					{
						value.ENNGFELMGOO(OIPDILPKIKJ);
						value.MNABPNCEFHH(OIPDILPKIKJ);
						value.AFNCKIIMKBA(OIPDILPKIKJ);
					}
					value.HLKBHELCHEE(JFDBEBMJNEE != 0);
					value.OIACMJMBKGC(JFDBEBMJNEE != 0);
					value.OAKEBKAIGGF(JFDBEBMJNEE != 0);
				}
				break;
			case 2:
				if (flag)
				{
					value.AFNCKIIMKBA(OIPDILPKIKJ);
				}
				value.OIACMJMBKGC(HAMJCPFIONN: false);
				value.OAKEBKAIGGF(HAMJCPFIONN: true);
				break;
			}
		}
		transform.gameObject.SetActive(value: true);
		GBCDAGCKECJ.gameObject.SetActive(value: true);
		return value;
	}

	public void PJONNKFHGCN(AAINJJBBNDM IAODALOHIHI, CNIHEGJDDHA DMLAAAJAFLL, Transform OFMMBJAKPIN, int LIGNEHLDCCF)
	{
		AELPKJJDEGP.set_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ, DMLAAAJAFLL);
		if (LIGNEHLDCCF == 1)
		{
			if (!OGKNHDBOCDN.ContainsKey(OFMMBJAKPIN))
			{
				HIMKENIOIOH value = new HIMKENIOIOH(OFMMBJAKPIN.GetComponent<ScrollListChild>().JBJILGPFMHJ());
				OGKNHDBOCDN.Add(OFMMBJAKPIN, value);
			}
			OGKNHDBOCDN.get_Item(OFMMBJAKPIN).PKBKGFGNFBL(IAODALOHIHI, DMLAAAJAFLL);
			OGKNHDBOCDN.get_Item(OFMMBJAKPIN).BNDHFEJDJHB(JMIBAFKJDJF: false);
			OGKNHDBOCDN.get_Item(OFMMBJAKPIN).OIACMJMBKGC(HAMJCPFIONN: false);
		}
		else
		{
			if (!JGBKDGIANMN.ContainsKey((int)DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				HIMKENIOIOH value2 = new HIMKENIOIOH(OFMMBJAKPIN.GetComponent<ScrollListChild>().JBJILGPFMHJ());
				JGBKDGIANMN.set_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ, value2);
			}
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).PKBKGFGNFBL(IAODALOHIHI, DMLAAAJAFLL);
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).BNDHFEJDJHB(JMIBAFKJDJF: false);
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).OIACMJMBKGC(HAMJCPFIONN: false);
		}
		OFMMBJAKPIN.gameObject.SetActive(value: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(CNIHEGJDDHA DOIHOGIHGIF, bool GFDABLKFBKG, bool HIHEFJJNAHF)
	{
		if (HIHEFJJNAHF)
		{
			foreach (KeyValuePair<int, HIMKENIOIOH> item in JGBKDGIANMN)
			{
				if (item.Key == (int)DOIHOGIHGIF.IHCHOJFOAAJ)
				{
					item.Value.OCJHPGDFPFE(GFDABLKFBKG);
				}
				else
				{
					item.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
				}
			}
			{
				foreach (KeyValuePair<Transform, HIMKENIOIOH> item2 in OGKNHDBOCDN)
				{
					item2.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
				}
				return;
			}
		}
		foreach (KeyValuePair<int, HIMKENIOIOH> item3 in JGBKDGIANMN)
		{
			item3.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		foreach (KeyValuePair<Transform, HIMKENIOIOH> item4 in OGKNHDBOCDN)
		{
			if (item4.Value.DOIHOGIHGIF.IHCHOJFOAAJ == (int)DOIHOGIHGIF.IHCHOJFOAAJ)
			{
				item4.Value.OCJHPGDFPFE(GFDABLKFBKG);
			}
			else
			{
				item4.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
			}
		}
	}

	private void MPCNKJNKGOL()
	{
		JGBKDGIANMN = new Dictionary<int, HIMKENIOIOH>();
		AELPKJJDEGP = new Dictionary<int, CNIHEGJDDHA>();
		OGKNHDBOCDN = new Dictionary<Transform, HIMKENIOIOH>();
		OIPDILPKIKJ = new Color(0.4f, 0.4f, 0.4f, 230f / 255f);
	}

	public void PAMDEGMEKAI()
	{
		foreach (KeyValuePair<int, HIMKENIOIOH> item in JGBKDGIANMN)
		{
			item.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		foreach (KeyValuePair<Transform, HIMKENIOIOH> item2 in OGKNHDBOCDN)
		{
			item2.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
	}

	public void GIKMPEBGDDF(AAINJJBBNDM IAODALOHIHI, CNIHEGJDDHA DMLAAAJAFLL)
	{
		GOJBILDFLFL.gameObject.SetActive(value: true);
		PJONNKFHGCN(IAODALOHIHI, DMLAAAJAFLL, MCLKBLKIGFP, 3);
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).ONLMOJLMPAL(2);
		if (DMLAAAJAFLL.IHCHOJFOAAJ != 0 && !Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(DMLAAAJAFLL.IHCHOJFOAAJ))
		{
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).AFNCKIIMKBA(OIPDILPKIKJ);
		}
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).OIACMJMBKGC(HAMJCPFIONN: false);
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).OAKEBKAIGGF(HAMJCPFIONN: true);
		GBCDAGCKECJ.gameObject.SetActive(value: true);
	}

	public float OGKBGLCOGIB()
	{
		Transform transform = null;
		foreach (KeyValuePair<Transform, HIMKENIOIOH> item in OGKNHDBOCDN)
		{
			Transform iIOABMACGMK = item.Value.IIOABMACGMK;
			if (iIOABMACGMK.gameObject.activeInHierarchy)
			{
				if (transform == null)
				{
					transform = iIOABMACGMK;
				}
				else if (iIOABMACGMK.position.x > transform.position.x)
				{
					transform = iIOABMACGMK;
				}
			}
		}
		foreach (KeyValuePair<int, HIMKENIOIOH> item2 in JGBKDGIANMN)
		{
			Transform iIOABMACGMK2 = item2.Value.IIOABMACGMK;
			if (iIOABMACGMK2.gameObject.activeInHierarchy)
			{
				if (transform == null)
				{
					transform = iIOABMACGMK2;
				}
				else if (iIOABMACGMK2.position.x > transform.position.x)
				{
					transform = iIOABMACGMK2;
				}
			}
		}
		if (transform == null)
		{
			return 0f;
		}
		return IIOABMACGMK.parent.InverseTransformPoint(transform.position).x;
	}

	public void OCHCKHDLMHK(AAINJJBBNDM IAODALOHIHI, CNIHEGJDDHA DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		if (!JGBKDGIANMN.ContainsKey((int)DMLAAAJAFLL.IHCHOJFOAAJ))
		{
			RectTransform rectTransform = Object.Instantiate(MPAOGACEBNO, OCMIJFGFBEA);
			HIMKENIOIOH value = new HIMKENIOIOH(rectTransform.GetComponent<ScrollListChild>().JBJILGPFMHJ());
			rectTransform.gameObject.SetActive(value: true);
			JGBKDGIANMN.set_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ, value);
			AELPKJJDEGP.set_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ, DMLAAAJAFLL);
		}
		OCMIJFGFBEA.gameObject.SetActive(value: true);
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).PKBKGFGNFBL(IAODALOHIHI, DMLAAAJAFLL);
		if (JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ) != null)
		{
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).OIACMJMBKGC(HAMJCPFIONN: true);
			if (DMLAAAJAFLL.IHCHOJFOAAJ != 0 && !Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).MNABPNCEFHH(OIPDILPKIKJ);
			}
		}
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).ONLMOJLMPAL(2);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACMCHBPIFLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main");
		OCMIJFGFBEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BranchAbove");
		MPAOGACEBNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AboveGO");
		GOJBILDFLFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BranchBlow");
		LEAMIGDFHHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BelowGO");
		MFLNJIICNHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AboveParent");
		MCLKBLKIGFP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BelowParent");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		IOLEJJNPNLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AboveLine");
		KJFENMLFHMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BlowLine");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		GBCDAGCKECJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DaiyanChapterListItem");
		IHCFPJCJIFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main_Up");
		FFIJGFIFGCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Main_Down");
		NOMAILAICGK = EBPOFLJGDIC.GMBACJEEACH<Component>("mCanvas_MainLine");
	}

	public OHGAPPCFKGL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MPCNKJNKGOL();
		BECGLGNGOJH();
	}

	private void BECGLGNGOJH()
	{
		ACMCHBPIFLH.gameObject.SetActive(value: false);
		OCMIJFGFBEA.gameObject.SetActive(value: false);
		GOJBILDFLFL.gameObject.SetActive(value: false);
		MPAOGACEBNO.gameObject.SetActive(value: false);
		LEAMIGDFHHB.gameObject.SetActive(value: false);
		LBJAMBJGDIO.gameObject.SetActive(value: false);
	}

	public void NALMLFBHNBK()
	{
		ACDAOFKOPMB();
		AELPKJJDEGP.Clear();
	}

	public void CMNENPAILLH(AAINJJBBNDM IAODALOHIHI, CNIHEGJDDHA DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		if (!JGBKDGIANMN.ContainsKey((int)DMLAAAJAFLL.IHCHOJFOAAJ))
		{
			AELPKJJDEGP.set_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ, DMLAAAJAFLL);
			RectTransform rectTransform = Object.Instantiate(LEAMIGDFHHB, GOJBILDFLFL);
			rectTransform.gameObject.SetActive(value: true);
			HIMKENIOIOH value = new HIMKENIOIOH(rectTransform.GetComponent<ScrollListChild>().JBJILGPFMHJ());
			JGBKDGIANMN.set_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ, value);
		}
		GOJBILDFLFL.gameObject.SetActive(value: true);
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).PKBKGFGNFBL(IAODALOHIHI, DMLAAAJAFLL);
		if (JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ) != null)
		{
			JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).OIACMJMBKGC(HAMJCPFIONN: true);
			if (DMLAAAJAFLL.IHCHOJFOAAJ != 0 && !Singleton<MGAKAMGODCN>.Instance.MKFCKDOBIEJ(DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).MNABPNCEFHH(OIPDILPKIKJ);
			}
		}
		JGBKDGIANMN.get_Item((int)DMLAAAJAFLL.IHCHOJFOAAJ).ONLMOJLMPAL(2);
	}

	public void PCHJACLDKCP(CNIHEGJDDHA DOIHOGIHGIF)
	{
		if (JGBKDGIANMN.ContainsKey((int)DOIHOGIHGIF.IHCHOJFOAAJ))
		{
			JGBKDGIANMN.get_Item((int)DOIHOGIHGIF.IHCHOJFOAAJ).PCHJACLDKCP();
		}
		foreach (KeyValuePair<Transform, HIMKENIOIOH> item in OGKNHDBOCDN)
		{
			item.Value.PCHJACLDKCP();
		}
	}
}
