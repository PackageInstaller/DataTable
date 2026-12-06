using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDLLBLBKAIL
{
	public Transform EEICGDNBCHC;

	public GameObject MLLNNPOCEDM;

	public LuaBindingNew CHGDHFKLIFB;

	public Text DCLHIBHKHKB;

	public RectTransform MNIMDPJAEFF;

	public Image KNGEOLAIADA;

	public Toggle NOADDMHAKMA;

	public Animator IGLMLAFDFIK;

	private int JIIGJLNFKFP;

	private DMCIOPEEOME BBHJNFABCCG;

	private UnityAction<bool, DMCIOPEEOME> LCFOKDFLPPJ;

	private static readonly int MOMJPJODJGC = Animator.StringToHash("Selected");

	public int EFKMDBBEEEG => JIIGJLNFKFP;

	public DMCIOPEEOME MCHAMAGIGPF => BBHJNFABCCG;

	private int EOIDIEEBECM
	{
		get
		{
			return BBHJNFABCCG.EDMBCCNBMAH;
		}
		set
		{
			BBHJNFABCCG.EDMBCCNBMAH = value;
		}
	}

	public int HJOFBGLFPBO()
	{
		return EOIDIEEBECM;
	}

	public void KOJCCFCEPLK(int HJGGCOELCLL)
	{
		bool flag = EMFAKMDANIO(HJGGCOELCLL);
		NOADDMHAKMA.SetIsOnWithoutNotify(flag);
		IGLMLAFDFIK.SetBool(MOMJPJODJGC, flag);
		if (!flag)
		{
			JFKOOCMNOJE(0);
		}
	}

	public void EFCHJGJMEBI(int BCDLGENOHEG)
	{
		bool flag = FLDOGHBLIDC(BCDLGENOHEG);
		NOADDMHAKMA.SetIsOnWithoutNotify(flag);
		IGLMLAFDFIK.SetBool(MOMJPJODJGC, flag);
	}

	public bool EMFAKMDANIO(int HJGGCOELCLL)
	{
		if (BBHJNFABCCG.JGHOMMNALCB == 0 || HJGGCOELCLL == 0)
		{
			return HJGGCOELCLL == BBHJNFABCCG.JGHOMMNALCB;
		}
		int num = HJGGCOELCLL & (1 << BBHJNFABCCG.JGHOMMNALCB);
		return num != 0;
	}

	public void CBNHIAGIGNK()
	{
	}

	public bool FLDOGHBLIDC(int BCDLGENOHEG)
	{
		if (BBHJNFABCCG.JGHOMMNALCB == 0 || BCDLGENOHEG == 0)
		{
			return BCDLGENOHEG == BBHJNFABCCG.JGHOMMNALCB;
		}
		return BBHJNFABCCG.JGHOMMNALCB == BCDLGENOHEG;
	}

	public void NACJGPJCCJF(UnityAction<bool, DMCIOPEEOME> EKKHGACDHMG)
	{
		LCFOKDFLPPJ = EKKHGACDHMG;
	}

	private void KNMKIAHBLMC()
	{
		DCLHIBHKHKB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name") as Text;
		KNGEOLAIADA = CHGDHFKLIFB.JOKJKBCBJAG("mImg_Num") as Image;
		MNIMDPJAEFF = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Num") as RectTransform;
		NOADDMHAKMA = CHGDHFKLIFB.JOKJKBCBJAG("mToggle_CombatBtnScreenItemV2") as Toggle;
		IGLMLAFDFIK = CHGDHFKLIFB.JOKJKBCBJAG("mAnimator_CombatBtnScreenItemV2") as Animator;
	}

	public void AFEFMOJEIME(int HJGGCOELCLL)
	{
		bool flag = EMFAKMDANIO(HJGGCOELCLL);
		NOADDMHAKMA.isOn = flag;
		if (!flag)
		{
			JFKOOCMNOJE(0);
		}
	}

	public IDLLBLBKAIL(ScrollListChild FPOBJFHKGJI, GameObject LLJMDMEOLKJ = null)
	{
		if (null == LLJMDMEOLKJ)
		{
			MLLNNPOCEDM = Object.Instantiate(FPOBJFHKGJI.childItem.gameObject);
		}
		else
		{
			MLLNNPOCEDM = LLJMDMEOLKJ;
		}
		EEICGDNBCHC = MLLNNPOCEDM.transform;
		EEICGDNBCHC.SetParent(FPOBJFHKGJI.transform, worldPositionStays: false);
		CHGDHFKLIFB = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
		NOADDMHAKMA.onValueChanged.AddListener(NNOOAIPJDMF);
	}

	public void PKBKGFGNFBL(int NBCFIFBPFAE, DMCIOPEEOME MGGHKPDABJC)
	{
		JIIGJLNFKFP = NBCFIFBPFAE;
		BBHJNFABCCG = MGGHKPDABJC;
		DCLHIBHKHKB.text = MGGHKPDABJC.MCMFMJFPMLH;
		JFKOOCMNOJE(0);
	}

	private void NNOOAIPJDMF(bool JNFINIOCLBP)
	{
		LCFOKDFLPPJ?.Invoke(JNFINIOCLBP, BBHJNFABCCG);
		Singleton<MessageSystemEx>.Instance.SendMessage(36002u, this);
	}

	public void JFKOOCMNOJE(int NHJNGLJGMBM)
	{
		EOIDIEEBECM = NHJNGLJGMBM;
		MNIMDPJAEFF.KJKHOEOBEPE(NHJNGLJGMBM != 0);
		if (NHJNGLJGMBM != 0)
		{
			KNGEOLAIADA.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + NHJNGLJGMBM + "_S");
		}
	}

	public void BFGEOJCDCFD(int BCDLGENOHEG)
	{
		NOADDMHAKMA.isOn = FLDOGHBLIDC(BCDLGENOHEG);
	}
}
