using CommonFrameWork;
using CustomLive2d;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPIMDMOBIMM
{
	private GameObject OAIHIMCDBCG;

	private Animator EFEFMKCFOJG;

	private RuntimeAnimatorController IONNCKMJNFD;

	private RenderTexture JCNCGAEBBLJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Transform FEAAFCDHKHN;

	private Camera GCDPBBODENO;

	private RawImage NEMNLAPJJHH;

	private Canvas ADGOOFJCLJI;

	private Animator LMFKNNMKBON;

	public void EEMGIMBNIMF(int HDLBLNMJEIF)
	{
		ADGOOFJCLJI.sortingOrder = HDLBLNMJEIF;
	}

	public void JKEKJBLGMCE(EOICOPLMKAL DMLAAAJAFLL, DFKIFNDGCDC JJMDAEONCFM)
	{
		global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().LPGHBBNLIFA();
		AIBHALMFJAM aIBHALMFJAM = Singleton<FKFBKLPKHDB>.Instance.EPNFAFBIBBC(JJMDAEONCFM.BJHIGAPDGBP, DMLAAAJAFLL.OMPKIALFHKL);
		if (aIBHALMFJAM == null)
		{
			return;
		}
		if (OAIHIMCDBCG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OAIHIMCDBCG);
			OAIHIMCDBCG = null;
		}
		if (EFEFMKCFOJG != null)
		{
			EFEFMKCFOJG = null;
		}
		if (IONNCKMJNFD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(IONNCKMJNFD);
			IONNCKMJNFD = null;
		}
		string text = $"Assets/ConfigPrefab/{aIBHALMFJAM.IKAPGNMDCNE}.prefab";
		text = text.Replace("Character", "Character_Custom");
		OAIHIMCDBCG = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text, FEAAFCDHKHN);
		if (!(OAIHIMCDBCG != null))
		{
			return;
		}
		OAIHIMCDBCG.transform.localPosition = Vector3.zero;
		CustomLive2dGraphicObject component = OAIHIMCDBCG.GetComponent<CustomLive2dGraphicObject>();
		if (component != null)
		{
			component.enabled = false;
			if (component.ENEIEHCGOAD != null)
			{
				string eLCCGHFPCJJ = (string.IsNullOrEmpty(aIBHALMFJAM.FNOONIMGPFN) ? "Idle" : aIBHALMFJAM.FNOONIMGPFN);
				int currentExpressionIndex = component.ENEIEHCGOAD.CMHGEDJMCAC(eLCCGHFPCJJ);
				component.ENEIEHCGOAD.enabled = true;
				component.ENEIEHCGOAD.CurrentExpressionIndex = currentExpressionIndex;
			}
			if (component.NHCJMFKBDFC != null)
			{
				component.NHCJMFKBDFC.Mean = 6f;
				component.NHCJMFKBDFC.MaximumDeviation = 1f;
				component.NHCJMFKBDFC.Timescale = 10f;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (!string.IsNullOrEmpty(aIBHALMFJAM.CJEHCAOIMIB))
			{
				string[] array = aIBHALMFJAM.CJEHCAOIMIB.Split(',');
				if (array.Length == 4)
				{
					num = int.Parse(array[0]);
					num2 = int.Parse(array[1]);
					num3 = int.Parse(array[2]) * 3;
					num4 = int.Parse(array[3]) * 3;
				}
			}
			if ((bool)JCNCGAEBBLJ)
			{
				GCDPBBODENO.targetTexture = null;
				JCNCGAEBBLJ.Release();
				Object.DestroyImmediate(JCNCGAEBBLJ);
			}
			JCNCGAEBBLJ = new RenderTexture(num3, num4, 16, RenderTextureFormat.ARGB32);
			GCDPBBODENO.targetTexture = JCNCGAEBBLJ;
			GCDPBBODENO.orthographicSize = 36f;
			NEMNLAPJJHH.texture = JCNCGAEBBLJ;
			LHNGKALMHLN.PNKHBCMAHLG(NEMNLAPJJHH.rectTransform, num3 / 3);
			LHNGKALMHLN.BACAOAGGCMG(NEMNLAPJJHH.rectTransform, num4 / 3);
			FEAAFCDHKHN.transform.localPosition = new Vector3(num, num2, 100f);
		}
		else
		{
			LoggerHelper.Info("Live2d GraphicObject == null " + text);
		}
	}

	public void MHEEICBDOEE()
	{
		if (OAIHIMCDBCG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OAIHIMCDBCG);
			OAIHIMCDBCG = null;
		}
		if (EFEFMKCFOJG != null)
		{
			EFEFMKCFOJG = null;
		}
		CriWareAudioController.NIFKNICFMKK();
		if ((bool)JCNCGAEBBLJ)
		{
			GCDPBBODENO.targetTexture = null;
			JCNCGAEBBLJ.Release();
			Object.DestroyImmediate(JCNCGAEBBLJ);
		}
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
		global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().GCOIBHGFMOC();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK?.gameObject?.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BPMHLINNJKM(string BPBPHMEJFID)
	{
		if (LMFKNNMKBON != null)
		{
			LMFKNNMKBON.SetTrigger(BPBPHMEJFID);
		}
	}

	public JPIMDMOBIMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FEAAFCDHKHN = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_Live2dNode");
		GCDPBBODENO = EBPOFLJGDIC.GMBACJEEACH<Camera>("mCameraLive2d");
		NEMNLAPJJHH = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mTrans_RawImage");
		ADGOOFJCLJI = EBPOFLJGDIC.GMBACJEEACH<Canvas>("mCanvas_RoleCanvas");
		LMFKNNMKBON = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpRole");
	}
}
