using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public abstract class PFEJOJFDBCN
{
	public Image HKNPMDEDDLE;

	public RawImage EAMNCOHDJMN;

	public RectTransform PMJCJGMFHCL;

	public Transform MFMGMIKAGDA;

	public RectTransform KFMPKCOFJAC;

	public RectTransform JHAKMLJMHBF;

	public RectTransform PECJBDHOELE;

	public RectTransform BLMMKICKGCM;

	public RectTransform PEAFBEMGLIF;

	public ScrollListChild CNNILNJDAAB;

	protected const int IKFDEMEKCNG = 3;

	public RectTransform[] CKGANNCNEOO = new RectTransform[3];

	public RectTransform[] KPBKPHPHIBG = new RectTransform[3];

	public RectTransform KNPCIPHIPDC;

	public float LCHOENIKHEN;

	public float DGENHKHIEHF;

	public ScrollRectEx LMOBBPMHMOF;

	public Slider KMPLBMFBKNC;

	protected Text ANMAALFOGFO;

	protected Transform LANEAGIGLOP;

	public void ACCABDLKDGA(Vector2 HIBJHKBGELE)
	{
		for (int i = 0; i < 3; i++)
		{
			CKGANNCNEOO[i].anchoredPosition = HIBJHKBGELE;
		}
	}

	protected void BMHIJAOOJCL()
	{
		Vector2 sizeDelta = PMJCJGMFHCL.sizeDelta;
		for (int i = 0; i < 3; i++)
		{
			CKGANNCNEOO[i].sizeDelta = sizeDelta;
		}
	}

	protected abstract void LPGHBBNLIFA(Transform IIOABMACGMK);

	public void FDDHGDLOPOG(string EFAOABPGIJN)
	{
		ANMAALFOGFO.text = EFAOABPGIJN;
	}

	protected void ODPGLFBGPNF(RawImage HOLIGFLIEDK)
	{
		HOLIGFLIEDK.gameObject.SetActive(DMAIBPDOCDD.AOMCEGAEPMB.HKIAAEDONCG);
	}

	public void FEOPNAMCOBN(Sprite IFECOKPIPNB)
	{
		HKNPMDEDDLE.sprite = IFECOKPIPNB;
	}

	protected void BEOFGPMIFGN(LuaBindingNew NMKEGBHPFGC)
	{
		JHAKMLJMHBF = NMKEGBHPFGC.JOKJKBCBJAG("mTrans_QuestArea") as RectTransform;
		PECJBDHOELE = NMKEGBHPFGC.JOKJKBCBJAG("mTrans_FinishArea") as RectTransform;
		BLMMKICKGCM = NMKEGBHPFGC.JOKJKBCBJAG("mTrans_DarkArea") as RectTransform;
		PEAFBEMGLIF = NMKEGBHPFGC.JOKJKBCBJAG("mTrans_Area") as RectTransform;
		CNNILNJDAAB = NMKEGBHPFGC.JOKJKBCBJAG("mScrollListChild_NumRoot") as ScrollListChild;
		EAMNCOHDJMN = NMKEGBHPFGC.JOKJKBCBJAG("mRawImg_Fog") as RawImage;
		ODPGLFBGPNF(EAMNCOHDJMN);
	}

	protected PFEJOJFDBCN(Transform IIOABMACGMK)
	{
		LPGHBBNLIFA(IIOABMACGMK);
	}

	public void HEACOIGPAEO(bool ECACABAAFDJ)
	{
		LANEAGIGLOP?.gameObject.SetActive(ECACABAAFDJ);
	}
}
