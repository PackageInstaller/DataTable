using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLADEMAPNJJ : global::HOPHDNMHBOE<FCCPDPAEGNB>
{
	private Image FEFGPCPMCJH;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	[CompilerGenerated]
	private readonly Transform EIJPCJIILFC__BackingField;

	private List<Image> OHOFDILNFCE = new List<Image>();

	private CanvasGroup LJKBEJMCGEG;

	[CompilerGenerated]
	private FONLMAPHPMB JEBOLGKONBE__BackingField;

	private DPIALEGEHPC ALKPFMPKGIG;

	private string MGGJLFCKDJH;

	private readonly Transform DLBEAAFIMPP;

	private readonly Transform ELBHIMCDDCM;

	private static readonly int FBPKKOMEGMF = Animator.StringToHash("Switch");

	public new Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
	}

	public FONLMAPHPMB IHAAMANEKNM
	{
		[CompilerGenerated]
		get
		{
			return JEBOLGKONBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JEBOLGKONBE__BackingField = value;
		}
	}

	protected override void IBFLLHDMMKE()
	{
		FFMKONOGMHJ.onClick.RemoveAllListeners();
		base.IBFLLHDMMKE();
	}

	public void GHFBIPNAGJM(bool LHAKAMMMCHM)
	{
		FFMKONOGMHJ.interactable = LHAKAMMMCHM;
	}

	public bool KJMBNAFDNBO(int JFDBEBMJNEE, out Transform DHFPKICAKHB)
	{
		ELBHIMCDDCM.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (ELBHIMCDDCM.childCount > JFDBEBMJNEE)
		{
			Transform child = ELBHIMCDDCM.GetChild(JFDBEBMJNEE);
			child.KJKHOEOBEPE(JLDANEKNAAH: true);
			child.GetComponent<RectTransform>().ForceUpdateRectTransforms();
			DHFPKICAKHB = ELBHIMCDDCM.GetChild(JFDBEBMJNEE);
			return true;
		}
		ICGIBJMKKJL.HCACLDKOOCC("没有找到Right 第{0}的连接点 在{1} 地图点", JFDBEBMJNEE, JPCDKDEOKMG.EBGBJJIAFKH.IIAJBGHIJIK);
		DHFPKICAKHB = ELBHIMCDDCM;
		return false;
	}

	public BLADEMAPNJJ(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		FEFGPCPMCJH = componentInChildren.GMBACJEEACH<Image>("mImage_LevelIcon");
		FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		DLBEAAFIMPP = componentInChildren.GMBACJEEACH<Transform>("GrpDecoLineLeft");
		ELBHIMCDDCM = componentInChildren.GMBACJEEACH<Transform>("GrpDecoLineRight");
		OHOFDILNFCE.Add(componentInChildren.GMBACJEEACH<Image>("ImgBgCircle"));
		OHOFDILNFCE.Add(componentInChildren.GMBACJEEACH<Image>("ImgBgDeco"));
		OHOFDILNFCE.Add(componentInChildren.GMBACJEEACH<Image>("ImgCircle1"));
		OHOFDILNFCE.Add(componentInChildren.GMBACJEEACH<Image>("ImgCircle2"));
		LJKBEJMCGEG = componentInChildren.GMBACJEEACH<CanvasGroup>("mCanv_GrpSel");
		EIJPCJIILFC__BackingField = FFMKONOGMHJ.transform;
		for (int i = 0; i < ELBHIMCDDCM.childCount; i++)
		{
			ELBHIMCDDCM.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < DLBEAAFIMPP.childCount; j++)
		{
			DLBEAAFIMPP.GetChild(j).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void JCIJBBHKLCP()
	{
		if (JPCDKDEOKMG != null)
		{
			ALKPFMPKGIG = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.MNLNFIAPEGM(JPCDKDEOKMG.EBGBJJIAFKH.IIAJBGHIJIK);
			NNBCMBBBJCL dataById = LKPKEOCIFAI.CBKEKGMEDHP.GetDataById(ALKPFMPKGIG.IFBNBJDBGCH);
			IHAAMANEKNM = (FONLMAPHPMB)dataById.IHAAMANEKNM;
			FFMKONOGMHJ.onClick.RemoveAllListeners();
			if (JPCDKDEOKMG.EENNBBCACIC == OIPECGCKCCB.UnLock)
			{
				FFMKONOGMHJ.onClick.AddListener(KGOPIKBEOAM);
			}
			DLBEAAFIMPP.gameObject.SetActive(ALKPFMPKGIG.GBPNKCPJGCJ != 1);
			LJKBEJMCGEG.alpha = 0f;
		}
	}

	public override void OOBMAFNFHCM()
	{
		if (JPCDKDEOKMG == null)
		{
			return;
		}
		JCEDKFMAOFI dataById = LKPKEOCIFAI.HOGOHFALMBA.GetDataById((uint)IHAAMANEKNM);
		FFMKONOGMHJ.enabled = JPCDKDEOKMG.EENNBBCACIC == OIPECGCKCCB.UnLock;
		Color color = Color.white;
		if (JPCDKDEOKMG.EENNBBCACIC != OIPECGCKCCB.Lock && ColorUtility.TryParseHtmlString(dataById.HDNAHBCMGOL ?? "", out var color2))
		{
			color = color2;
		}
		foreach (Image item in OHOFDILNFCE)
		{
			item.color = color;
		}
		Sprite iFECOKPIPNB = APCFNMEIDEM.LGJEJJEGPKH(dataById.GOKLNBJEHHO);
		FFMKONOGMHJ.GetComponent<Animator>()?.SetInteger(FBPKKOMEGMF, (int)JPCDKDEOKMG.EENNBBCACIC);
		FEFGPCPMCJH.DMDCAAIMKDO(iFECOKPIPNB);
		uint lCOENBNFJBE = JPCDKDEOKMG.EBGBJJIAFKH.IIAJBGHIJIK;
		FOJOOBLJPJM fOJOOBLJPJM = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE);
		DCLHIBHKHKB.text = LKPKEOCIFAI.GPHGMNIJMFG.GetDataById(fOJOOBLJPJM.IHAAMANEKNM).MOLMKCBPIAH.EFBNCCHMFCE;
	}

	public bool NKJHCBLDKCB(out Transform DHFPKICAKHB)
	{
		DLBEAAFIMPP.KJKHOEOBEPE(JLDANEKNAAH: true);
		for (int i = 0; i < DLBEAAFIMPP.childCount; i++)
		{
			Transform child = DLBEAAFIMPP.GetChild(i);
			if (!child.gameObject.activeInHierarchy)
			{
				child.gameObject.SetActive(value: true);
				child.GetComponent<RectTransform>().ForceUpdateRectTransforms();
				DHFPKICAKHB = child;
				return true;
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC("没有找到Left CanUse的连接点  在{0} 地图点", JPCDKDEOKMG.EBGBJJIAFKH.IIAJBGHIJIK);
		DHFPKICAKHB = DLBEAAFIMPP;
		return false;
	}
}
