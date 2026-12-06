using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKGMBDEKDBL : global::HOPHDNMHBOE<NKMCHLKBPPN>
{
	private Image AIIOEJGPAMO;

	private Image EGHCMJKBCEP;

	private Image AEHFBDCCOKA;

	private Image DMNCJAGECHH;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private readonly Transform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private uint JEBOLGKONBE__BackingField;

	private FKOJHNAGDJG ALKPFMPKGIG;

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

	public uint IHAAMANEKNM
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

	public GKGMBDEKDBL(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		AIIOEJGPAMO = componentInChildren.GMBACJEEACH<Image>("mImage_NodeIcon");
		FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		DLBEAAFIMPP = componentInChildren.GMBACJEEACH<Transform>("GrpDecoLineLeft");
		ELBHIMCDDCM = componentInChildren.GMBACJEEACH<Transform>("GrpDecoLineRight");
		EGHCMJKBCEP = componentInChildren.GMBACJEEACH<Image>("mImage_BgIcon");
		AEHFBDCCOKA = componentInChildren.GMBACJEEACH<Image>("mImage_RoundIcon");
		DMNCJAGECHH = componentInChildren.GMBACJEEACH<Image>("mImg_Type");
		KNLOEPNJDIK = componentInChildren.GMBACJEEACH<Animator>("mAnimator_Root");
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
		ICGIBJMKKJL.HCACLDKOOCC("没有找到Left CanUse的连接点  在{0} 地图点", JPCDKDEOKMG.EBGBJJIAFKH.OMLLHNECHED);
		DHFPKICAKHB = DLBEAAFIMPP;
		return false;
	}

	protected override void JCIJBBHKLCP()
	{
		if (JPCDKDEOKMG != null)
		{
			IHAAMANEKNM = JPCDKDEOKMG.EBGBJJIAFKH.IHAAMANEKNM;
			KNLOEPNJDIK.Rebind();
			KNLOEPNJDIK.NPLHKJDDACM(FFMKONOGMHJ.interactable ? "Normal" : "Disabled");
			FFMKONOGMHJ.onClick.RemoveAllListeners();
			FFMKONOGMHJ.onClick.AddListener(KGOPIKBEOAM);
			uint num = uint.Parse(LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(JPCDKDEOKMG.EBGBJJIAFKH.OMLLHNECHED).HLONONMPEDJ);
			DLBEAAFIMPP.gameObject.SetActive(num != 1);
		}
	}

	public bool KJMBNAFDNBO(int JFDBEBMJNEE, out Transform DHFPKICAKHB)
	{
		ELBHIMCDDCM.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (ELBHIMCDDCM.childCount > JFDBEBMJNEE)
		{
			Transform child = ELBHIMCDDCM.GetChild(JFDBEBMJNEE);
			child.KJKHOEOBEPE(JLDANEKNAAH: true);
			child.GetComponent<RectTransform>().ForceUpdateRectTransforms();
			DHFPKICAKHB = child;
			return true;
		}
		ICGIBJMKKJL.HCACLDKOOCC("没有找到Right 第{0}的连接点 在{1} 地图点", JFDBEBMJNEE, JPCDKDEOKMG.EBGBJJIAFKH.OMLLHNECHED);
		DHFPKICAKHB = ELBHIMCDDCM;
		return false;
	}

	public void LIFGEAPPCNK(bool LHAKAMMMCHM)
	{
		FFMKONOGMHJ.interactable = LHAKAMMMCHM;
	}

	public void PMIBPHFKOAG(bool LHAKAMMMCHM)
	{
		FFMKONOGMHJ.enabled = LHAKAMMMCHM;
	}

	protected override void IBFLLHDMMKE()
	{
		FFMKONOGMHJ.onClick.RemoveAllListeners();
		base.IBFLLHDMMKE();
	}

	public override void OOBMAFNFHCM()
	{
		if (JPCDKDEOKMG != null)
		{
			CFEAMNMAPBE dataById = LKPKEOCIFAI.HBOKCIPFMGE.GetDataById(IHAAMANEKNM);
			KNLOEPNJDIK.SetInteger(FBPKKOMEGMF, (int)JPCDKDEOKMG.EENNBBCACIC);
			FFMKONOGMHJ.enabled = JPCDKDEOKMG.EENNBBCACIC == OIPECGCKCCB.UnLock;
			AIIOEJGPAMO.NOKAKOLECDM(MCMDOCNFDEG.FAAFPNFCDEJ(dataById.GOKLNBJEHHO));
			DMNCJAGECHH.NOKAKOLECDM(MCMDOCNFDEG.EBFKLCINHCF(dataById.GKALGLFGNAE));
			EGHCMJKBCEP.NOKAKOLECDM(MCMDOCNFDEG.EBFKLCINHCF(dataById.EINFKHNPIFB));
			AEHFBDCCOKA.NOKAKOLECDM(MCMDOCNFDEG.EBFKLCINHCF(dataById.KILAFLLFOPO));
			DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
	}
}
