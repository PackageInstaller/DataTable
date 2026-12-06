using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KMPFLAKLOMF
{
	public enum FBFOMFLBAKJ
	{
		None = -1,
		Direction,
		Resource,
		Buff,
		Max
	}

	public enum GALMBLKPHGP
	{
		Hide,
		MainPlayer,
		CanSelect,
		Selected
	}

	private RectTransform JPPMFDNCDEM;

	private Text EBGFGKFPJHD;

	private Animator KPBODNPELKG;

	private Animator OIKEFCGILKA;

	private RectTransform HMJENNKJMBJ;

	private Text BOPLNCOPDNA;

	private bool DOCLBLOBDOL;

	private const float FNFOEJOLLJF = 0.5f;

	private List<KDIKNDHONGM> BMAKHOGKFLG = new List<KDIKNDHONGM>();

	private Dictionary<int, ScrollListChild> LNOPOENBDKM = new Dictionary<int, ScrollListChild>(7);

	private Dictionary<int, List<EMHDJIPBPLJ>> PONPMJBEHMA = new Dictionary<int, List<EMHDJIPBPLJ>>(2);

	private Dictionary<EMHDJIPBPLJ, AJKNCHEJGEA> HDAIGMJIDGF = new Dictionary<EMHDJIPBPLJ, AJKNCHEJGEA>(2);

	private GameObject MPHOANDFPGC;

	private RectTransform HIOANICBEIA;

	private RectTransform COJLCCPGMBF;

	private HIKBIPGBMCJ EEEDHAJELCN;

	private Camera NAMBEENFFOC;

	private Camera HIKMGPECLEF;

	private LuaBindingNew DIKHFOOAMAC;

	private RectTransform FOJENGJOCBF;

	private ScrollListChild EILPCDPPPMD;

	private RectTransform HMOMHHOFHLE;

	private RectTransform BOONMEEBPGN;

	private RectTransform ONCEGMBIICD;

	private RectTransform AMHBBFLDHPE;

	private Animator MMOFMNHNBNA;

	private CanvasGroup LCIKCAPNAHD;

	private Vector3 NHMOKFNJBPF;

	private Vector3 DDFCELCPNPF;

	private Transform AAIFNCANJIO;

	private Vector3 IFOPIKCDKFB;

	private Transform DGDPEKGFBLA;

	private Vector3 GOEJAFCJPBL;

	private Transform FENIIAINECP;

	private Vector3 AFJCHEJEEIL;

	private const float JBELCLLFPND = 1f;

	private AJKNCHEJGEA AEHNJFHGBID;

	private AJKNCHEJGEA MPMFIIFLALD;

	private bool AMLBDHGNJNJ;

	private EMHDJIPBPLJ MHLOIIDEOGE;

	private bool OHIKFBLCABH;

	public GameObject LLJMDMEOLKJ => MPHOANDFPGC;

	public Transform PPJGFEAOAKE => HIOANICBEIA;

	public HIKBIPGBMCJ HLENOEFFOKD => EEEDHAJELCN;

	private void NKJDELGFHBB(bool DODIOJALIDM)
	{
		Animator animator = null;
		animator = ((!DOCLBLOBDOL) ? KPBODNPELKG : OIKEFCGILKA);
		if (DODIOJALIDM)
		{
			animator.ResetTrigger("FadeOut");
			animator.SetTrigger("FadeIn");
		}
		else
		{
			animator.ResetTrigger("FadeIn");
			animator.SetTrigger("FadeOut");
		}
	}

	private bool DHHBEIAGJEB(FBFOMFLBAKJ FPOPELPHALP)
	{
		foreach (KeyValuePair<EMHDJIPBPLJ, AJKNCHEJGEA> item in HDAIGMJIDGF)
		{
			if (item.Key.PAPJDGEPNMB == FPOPELPHALP)
			{
				return true;
			}
		}
		return false;
	}

	private void KLPFKAPGPMH(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is EMHDJIPBPLJ eMHDJIPBPLJ && eMHDJIPBPLJ.JFDGPGHLCKL())
		{
			AJKNCHEJGEA value = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, GCFOMAILEEM, eMHDJIPBPLJ);
			HDAIGMJIDGF.set_Item(eMHDJIPBPLJ, value);
		}
	}

	private void MNOMBCNAIHK(FBFOMFLBAKJ FPOPELPHALP, bool JMIBAFKJDJF = false)
	{
		if (LNOPOENBDKM.TryGetValue((int)FPOPELPHALP, out var value))
		{
			value.gameObject.SetActive(JMIBAFKJDJF);
		}
	}

	public void MHEEICBDOEE()
	{
		if (HDAIGMJIDGF != null)
		{
			foreach (KeyValuePair<EMHDJIPBPLJ, AJKNCHEJGEA> item in HDAIGMJIDGF)
			{
				item.Value.OFCHJEBIIKP();
			}
			HDAIGMJIDGF.Clear();
		}
		ACPOHJODNLC();
		HIOANICBEIA.DOKill();
		AAIFNCANJIO = null;
		DGDPEKGFBLA = null;
		FENIIAINECP = null;
		BMAKHOGKFLG = null;
	}

	private void OEHOPJJANOL(EMHDJIPBPLJ PJIBLJBPEAO, string EFAOABPGIJN, Sprite HJANMMINPGN, bool BOGGAFBDAMH, int NJFJAFGJMBC, string MMDKNPEHOJJ, object LCHDHKPOFMB = null)
	{
		PJIBLJBPEAO.FJCKNDEFDKB(EFAOABPGIJN, HJANMMINPGN, BOGGAFBDAMH, NJFJAFGJMBC, MMDKNPEHOJJ, LCHDHKPOFMB);
	}

	public void BGFJCDBAAID(HIKBIPGBMCJ HLENOEFFOKD)
	{
		EEEDHAJELCN = HLENOEFFOKD;
		HJCDAIMKLLP();
		PKCIKMMAODB();
	}

	public void GOACLMCLFDB()
	{
		if (AMLBDHGNJNJ)
		{
			ACPOHJODNLC();
			NKJDELGFHBB(DODIOJALIDM: false);
			MPMFIIFLALD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				PIFJPKKBCPL();
			});
		}
	}

	private void CIONJNGMHLO(EMHDJIPBPLJ PJIBLJBPEAO, bool ENMFKAFBMLE = true)
	{
		if (PJIBLJBPEAO != null)
		{
			if (ENMFKAFBMLE && !DHHBEIAGJEB(PJIBLJBPEAO.PAPJDGEPNMB))
			{
				MNOMBCNAIHK(PJIBLJBPEAO.PAPJDGEPNMB);
			}
			if (!PONPMJBEHMA.TryGetValue((int)PJIBLJBPEAO.PAPJDGEPNMB, out var value))
			{
				value = new List<EMHDJIPBPLJ>(2);
				PONPMJBEHMA.set_Item((int)PJIBLJBPEAO.PAPJDGEPNMB, value);
			}
			if (value.IndexOf(PJIBLJBPEAO) <= 0)
			{
				PJIBLJBPEAO.BNMIMODLHDJ();
				value.Add(PJIBLJBPEAO);
			}
		}
	}

	private void EMAFCJDJKIN(bool CNMPPIAAKKG)
	{
		DOCLBLOBDOL = CNMPPIAAKKG;
		JPPMFDNCDEM.gameObject.SetActive(!CNMPPIAAKKG);
		HMJENNKJMBJ.gameObject.SetActive(CNMPPIAAKKG);
	}

	private void JEECHHBMPHO(Transform HIDKJCPJMJL, KDIKNDHONGM FOKABPCGHLP, bool OHNCOMDIJKM)
	{
		_ = HIDKJCPJMJL.GetComponent<LuaBindingNew>() == null;
	}

	public void OIEGKCNALMB(bool DODIOJALIDM)
	{
		HIOANICBEIA.DOKill();
		if (DODIOJALIDM)
		{
			LCIKCAPNAHD.alpha = 0f;
			LCIKCAPNAHD.DOFade(1f, KNEIEALBCIK.JIPCFPLIMHH).SetTarget(HIOANICBEIA);
		}
		else
		{
			LCIKCAPNAHD.alpha = 1f;
			LCIKCAPNAHD.DOFade(0f, KNEIEALBCIK.JIPCFPLIMHH).SetTarget(HIOANICBEIA);
		}
	}

	private void HJCDAIMKLLP()
	{
		FOJENGJOCBF.gameObject.SetActive(value: true);
		LCIKCAPNAHD.alpha = 1f;
		EILPCDPPPMD.gameObject.SetActive(value: false);
		PDLOOBJEMJK(EILPCDPPPMD.transform, NMBFAHLNFFF: false);
		HMOMHHOFHLE.gameObject.SetActive(value: false);
		PIFJPKKBCPL();
		Vector3 vector = EEEDHAJELCN.GGGDINFACOE();
		Vector3 vector2 = EEEDHAJELCN.HEBKNOICEHN.DIGBPALPCIE();
		NHMOKFNJBPF = vector - vector2;
		GKPPCAGHNML();
		Vector3 vector3 = EEEDHAJELCN.MEAPNABCPIA();
		DDFCELCPNPF = vector3 - vector2;
		IFOPIKCDKFB = IGCJJFELAGP.DABFGEAIMIC(Singleton<CKLDCNIBFAG>.Instance.KMFFABBJMBM.GGPFGKMLBBL.PIMEIHCEJHL);
		GOEJAFCJPBL = IGCJJFELAGP.DABFGEAIMIC(Singleton<CKLDCNIBFAG>.Instance.KMFFABBJMBM.GGPFGKMLBBL.IGDLNELNFPG);
		AFJCHEJEEIL = IGCJJFELAGP.DABFGEAIMIC(Singleton<CKLDCNIBFAG>.Instance.KMFFABBJMBM.GGPFGKMLBBL.CKMPIELLBMH);
	}

	private void GKPPCAGHNML()
	{
		AAIFNCANJIO = null;
		DGDPEKGFBLA = null;
		FENIIAINECP = null;
		GFSpine componentInChildren = EEEDHAJELCN.HEBKNOICEHN.GBNCDMBLKMC().GetComponentInChildren<GFSpine>();
		if (!(componentInChildren == null))
		{
			SkeletonUtilityBone skeletonUtilityBone = componentInChildren.AIJDBFHKCBJ("Ui_Upper");
			if (skeletonUtilityBone == null)
			{
				Debug.LogError("没有找到" + EEEDHAJELCN.LOFOELMBDBM + "的Ui_Upper骨骼");
			}
			else
			{
				AAIFNCANJIO = skeletonUtilityBone.transform;
			}
			SkeletonUtilityBone skeletonUtilityBone2 = componentInChildren.AIJDBFHKCBJ("Ui_Left");
			if (skeletonUtilityBone2 == null)
			{
				Debug.LogError("没有找到" + EEEDHAJELCN.LOFOELMBDBM + "的Ui_Left骨骼");
			}
			else
			{
				DGDPEKGFBLA = skeletonUtilityBone2.transform;
			}
			SkeletonUtilityBone skeletonUtilityBone3 = componentInChildren.AIJDBFHKCBJ("Ui_Right");
			if (skeletonUtilityBone3 == null)
			{
				Debug.LogError("没有找到" + EEEDHAJELCN.LOFOELMBDBM + "的Ui_Right骨骼");
			}
			else
			{
				FENIIAINECP = skeletonUtilityBone3.transform;
			}
		}
	}

	[CompilerGenerated]
	private void NEIFCPBKDPA(object BPHHALPPCME)
	{
		PIFJPKKBCPL();
	}

	private void ACPOHJODNLC()
	{
		if (AEHNJFHGBID != null)
		{
			AEHNJFHGBID.OFCHJEBIIKP();
			AEHNJFHGBID = null;
		}
		if (MPMFIIFLALD != null)
		{
			MPMFIIFLALD.OFCHJEBIIKP();
			MPMFIIFLALD = null;
		}
	}

	private void KGNFMLMHINL()
	{
		foreach (KeyValuePair<int, ScrollListChild> item in LNOPOENBDKM)
		{
			if (!(item.Value == null))
			{
				PDLOOBJEMJK(item.Value.transform, NMBFAHLNFFF: false);
				item.Value.gameObject.SetActive(value: false);
			}
		}
	}

	[CompilerGenerated]
	private void AHFDDFHHOJA(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC5*/;
	}

	public void JHPBPHNNDNB(bool NMBFAHLNFFF)
	{
		OHIKFBLCABH = NMBFAHLNFFF;
		MPHOANDFPGC.transform.localScale = (NMBFAHLNFFF ? Vector3.one : Vector3.zero);
	}

	private void MJOENEFMINF()
	{
		if (LNOPOENBDKM.Count > 0)
		{
			Debug.LogError("重复初始化UI Binding");
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			ScrollListChild scrollListChild = DIKHFOOAMAC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tips_" + (FBFOMFLBAKJ)i);
			if (scrollListChild == null)
			{
				Debug.LogErrorFormat("没有找到对应的Tips UI Binding ：{0}", (FBFOMFLBAKJ)i);
			}
			else
			{
				PDLOOBJEMJK(scrollListChild.transform, NMBFAHLNFFF: false);
				scrollListChild.transform.gameObject.SetActive(value: false);
				LNOPOENBDKM.set_Item(i, scrollListChild);
			}
		}
	}

	public void NALMLFBHNBK()
	{
		ACPOHJODNLC();
		BJGPDCFDJPH();
		FOJENGJOCBF.gameObject.SetActive(value: false);
		PIFJPKKBCPL();
		KGNFMLMHINL();
		HIOANICBEIA.DOKill();
		AAIFNCANJIO = null;
		DGDPEKGFBLA = null;
		FENIIAINECP = null;
		BMAKHOGKFLG.Clear();
	}

	public void BJJNKHJJBOO(List<KDIKNDHONGM> EJPEBFLLLEB)
	{
		bool flag = EJPEBFLLLEB != null && EJPEBFLLLEB.Count > 0;
		EILPCDPPPMD.gameObject.SetActive(flag);
		if (flag)
		{
			int childCount = EILPCDPPPMD.transform.childCount;
			PDLOOBJEMJK(EILPCDPPPMD.transform, NMBFAHLNFFF: false);
			for (int num = EJPEBFLLLEB.Count - 1; num >= 0; num--)
			{
				Transform transform = null;
				transform = ((num < childCount) ? EILPCDPPPMD.transform.GetChild(num) : Object.Instantiate(EILPCDPPPMD.childItem.gameObject, EILPCDPPPMD.transform, worldPositionStays: false).transform);
				transform.gameObject.SetActive(value: true);
				JEECHHBMPHO(transform, EJPEBFLLLEB.get_Item(num), IJFFBNDNFGK(EJPEBFLLLEB.get_Item(num).BDOGLAMLBCD));
			}
			BMAKHOGKFLG.Clear();
			BMAKHOGKFLG.AddRange(EJPEBFLLLEB);
		}
	}

	private bool IJFFBNDNFGK(uint DEMPKCAIHNO)
	{
		if (BMAKHOGKFLG == null)
		{
			return true;
		}
		foreach (KDIKNDHONGM item in BMAKHOGKFLG)
		{
			if (item.BDOGLAMLBCD == DEMPKCAIHNO)
			{
				return false;
			}
		}
		return true;
	}

	public void FMHIONDHBMO(FBFOMFLBAKJ FPOPELPHALP, string EFAOABPGIJN, int NJFJAFGJMBC, string MMDKNPEHOJJ, Sprite HJANMMINPGN = null, object LCHDHKPOFMB = null)
	{
		BJGPDCFDJPH();
		if (MHLOIIDEOGE == null)
		{
			MHLOIIDEOGE = DLHHIDGNPEE(FPOPELPHALP);
		}
		OEHOPJJANOL(MHLOIIDEOGE, EFAOABPGIJN, HJANMMINPGN, BOGGAFBDAMH: true, NJFJAFGJMBC, MMDKNPEHOJJ, LCHDHKPOFMB);
	}

	public void PKCIKMMAODB()
	{
		if (OHIKFBLCABH)
		{
			Vector3 vector = EEEDHAJELCN.HEBKNOICEHN.DIGBPALPCIE();
			Vector3 position = ((!(AAIFNCANJIO != null)) ? (vector + NHMOKFNJBPF) : AAIFNCANJIO.TransformPoint(KNEIEALBCIK.LKECDCGEOCK.HasValue ? KNEIEALBCIK.LKECDCGEOCK.Value : IFOPIKCDKFB));
			Vector3 vector2 = NAMBEENFFOC.WorldToScreenPoint(position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(COJLCCPGMBF, vector2, HIKMGPECLEF, out var localPoint);
			HIOANICBEIA.anchoredPosition = localPoint;
			if (AMLBDHGNJNJ && DGDPEKGFBLA != null && FENIIAINECP != null)
			{
				Vector3 position2 = ((EEEDHAJELCN.PPMLNBIEDPI() == KNEIEALBCIK.FPLOKCHOLEE.Left || DOCLBLOBDOL) ? DGDPEKGFBLA.TransformPoint(KNEIEALBCIK.EFAHFAOCCGF.HasValue ? KNEIEALBCIK.EFAHFAOCCGF.Value : GOEJAFCJPBL) : FENIIAINECP.TransformPoint(KNEIEALBCIK.HEFMBDBGEFA.HasValue ? KNEIEALBCIK.HEFMBDBGEFA.Value : AFJCHEJEEIL));
				Vector3 vector3 = NAMBEENFFOC.WorldToScreenPoint(position2);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(HIOANICBEIA, vector3, HIKMGPECLEF, out localPoint);
				ELPJFHLLOGC().anchoredPosition = localPoint;
			}
		}
	}

	private void PDLOOBJEMJK(Transform NMMILDIJDLE, bool NMBFAHLNFFF)
	{
		if (!(NMMILDIJDLE == null))
		{
			int childCount = NMMILDIJDLE.childCount;
			for (int i = 0; i < childCount; i++)
			{
				NMMILDIJDLE.GetChild(i).gameObject.SetActive(NMBFAHLNFFF);
			}
		}
	}

	private EMHDJIPBPLJ DLHHIDGNPEE(FBFOMFLBAKJ PAPJDGEPNMB)
	{
		MNOMBCNAIHK(PAPJDGEPNMB, JMIBAFKJDJF: true);
		if (!PONPMJBEHMA.TryGetValue((int)PAPJDGEPNMB, out var value))
		{
			value = new List<EMHDJIPBPLJ>(2);
			PONPMJBEHMA.set_Item((int)PAPJDGEPNMB, value);
		}
		if (value.Count > 0)
		{
			EMHDJIPBPLJ result = value.get_Item(0);
			value.RemoveAt(0);
			return result;
		}
		if (!LNOPOENBDKM.TryGetValue((int)PAPJDGEPNMB, out var value2))
		{
			Debug.LogErrorFormat("显示提示失败，没有对应的UI Binding：{0}", PAPJDGEPNMB);
			return null;
		}
		Transform transform = Object.Instantiate(value2.childItem, value2.transform, worldPositionStays: false);
		return new EMHDJIPBPLJ(PAPJDGEPNMB, transform.gameObject);
	}

	private void BECGLGNGOJH()
	{
		DIKHFOOAMAC = HIOANICBEIA.GetComponent<LuaBindingNew>();
		FOJENGJOCBF = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_TipRoot");
		JPPMFDNCDEM = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_BubbleRoot");
		HMJENNKJMBJ = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_BubbleRoot2");
		EILPCDPPPMD = DIKHFOOAMAC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tips_Buff");
		EBGFGKFPJHD = DIKHFOOAMAC.GMBACJEEACH<Text>("mText_BubbleTipText");
		BOPLNCOPDNA = DIKHFOOAMAC.GMBACJEEACH<Text>("mText_BubbleTipText2");
		HMOMHHOFHLE = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_ArrowTag");
		BOONMEEBPGN = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_ArrowMainPlayerTag");
		ONCEGMBIICD = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_ArrowCanSelectTag");
		AMHBBFLDHPE = DIKHFOOAMAC.GMBACJEEACH<RectTransform>("mTrans_ArrowSelectedTag");
		MMOFMNHNBNA = DIKHFOOAMAC.GMBACJEEACH<Animator>("mAnimator_Arrow");
		LCIKCAPNAHD = DIKHFOOAMAC.GMBACJEEACH<CanvasGroup>("mCG_Root");
		KPBODNPELKG = DIKHFOOAMAC.GMBACJEEACH<Animator>("mAnim_BubbleRoot");
		OIKEFCGILKA = DIKHFOOAMAC.GMBACJEEACH<Animator>("mAnim_BubbleRoot2");
	}

	[CompilerGenerated]
	private void FOCJGFPLMJE(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC5*/;
	}

	private RectTransform ELPJFHLLOGC()
	{
		if (!DOCLBLOBDOL)
		{
			return JPPMFDNCDEM;
		}
		return HMJENNKJMBJ;
	}

	public void AMKAHIJEOOK(bool GJNONNLBMBE)
	{
		foreach (KeyValuePair<EMHDJIPBPLJ, AJKNCHEJGEA> item in HDAIGMJIDGF)
		{
			item.Value.OFCHJEBIIKP();
			CIONJNGMHLO(item.Key);
		}
		HDAIGMJIDGF.Clear();
		if (MHLOIIDEOGE != null)
		{
			bool flag = MHLOIIDEOGE.JFDGPGHLCKL();
			if (!GJNONNLBMBE & flag)
			{
				AJKNCHEJGEA value = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, GCFOMAILEEM, MHLOIIDEOGE);
				HDAIGMJIDGF.set_Item(MHLOIIDEOGE, value);
			}
			else
			{
				CIONJNGMHLO(MHLOIIDEOGE);
			}
			MHLOIIDEOGE = null;
		}
	}

	public void BKCLCHLOECI(string EFAOABPGIJN, bool KNPNOAIMMHI = true, bool CNMPPIAAKKG = false)
	{
		ACPOHJODNLC();
		if (AMLBDHGNJNJ)
		{
			PIFJPKKBCPL();
		}
		EBGFGKFPJHD.text = EFAOABPGIJN;
		BOPLNCOPDNA.text = EFAOABPGIJN;
		EMAFCJDJKIN(CNMPPIAAKKG);
		AMLBDHGNJNJ = true;
		if (KNPNOAIMMHI)
		{
			AEHNJFHGBID = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.2f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC5*/;
			});
		}
		NKJDELGFHBB(DODIOJALIDM: true);
	}

	public void PIFJPKKBCPL()
	{
		ACPOHJODNLC();
		JPPMFDNCDEM.gameObject.SetActive(value: false);
		HMJENNKJMBJ.gameObject.SetActive(value: false);
		AMLBDHGNJNJ = false;
		DOCLBLOBDOL = false;
	}

	public void BJGPDCFDJPH()
	{
		foreach (KeyValuePair<EMHDJIPBPLJ, AJKNCHEJGEA> item in HDAIGMJIDGF)
		{
			item.Value.OFCHJEBIIKP();
			CIONJNGMHLO(item.Key, ENMFKAFBMLE: false);
		}
		HDAIGMJIDGF.Clear();
		if (MHLOIIDEOGE != null)
		{
			CIONJNGMHLO(MHLOIIDEOGE, ENMFKAFBMLE: false);
			MHLOIIDEOGE = null;
		}
		KGNFMLMHINL();
	}

	public void KKIKJGGMGHL(GALMBLKPHGP LCHEENAAGGA)
	{
		HMOMHHOFHLE.gameObject.SetActive(LCHEENAAGGA != GALMBLKPHGP.Hide);
		if (LCHEENAAGGA != GALMBLKPHGP.Hide)
		{
			BOONMEEBPGN.gameObject.SetActive(LCHEENAAGGA == GALMBLKPHGP.MainPlayer);
			ONCEGMBIICD.gameObject.SetActive(LCHEENAAGGA == GALMBLKPHGP.CanSelect);
			AMHBBFLDHPE.gameObject.SetActive(LCHEENAAGGA == GALMBLKPHGP.Selected);
			if (LCHEENAAGGA == GALMBLKPHGP.Selected)
			{
				HMOMHHOFHLE.gameObject.SetActive(value: false);
				HMOMHHOFHLE.gameObject.SetActive(value: true);
				MMOFMNHNBNA.ResetTrigger("FadeOut");
				MMOFMNHNBNA.SetTrigger("FadeIn");
			}
		}
	}

	public void OCMILCBCJEP(GameObject PJIBLJBPEAO, RectTransform NMMILDIJDLE)
	{
		MPHOANDFPGC = PJIBLJBPEAO;
		HIOANICBEIA = MPHOANDFPGC.GetComponent<RectTransform>();
		COJLCCPGMBF = NMMILDIJDLE;
		NAMBEENFFOC = Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB;
		HIKMGPECLEF = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
		BECGLGNGOJH();
		MJOENEFMINF();
	}

	public void MELDENGCGGA(Sprite GNKHAJGJEML, bool KNPNOAIMMHI = true, bool CNMPPIAAKKG = false)
	{
		ACPOHJODNLC();
		if (AMLBDHGNJNJ)
		{
			PIFJPKKBCPL();
		}
		EMAFCJDJKIN(CNMPPIAAKKG);
		AMLBDHGNJNJ = true;
		if (KNPNOAIMMHI)
		{
			AEHNJFHGBID = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.2f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC5*/;
			});
		}
		NKJDELGFHBB(DODIOJALIDM: true);
	}

	public void AJEODGCDBDF(FBFOMFLBAKJ FPOPELPHALP, string EFAOABPGIJN, int NJFJAFGJMBC, string MMDKNPEHOJJ, Sprite HJANMMINPGN = null, object LCHDHKPOFMB = null)
	{
		if (MHLOIIDEOGE != null)
		{
			Debug.LogError("当前正在显示常驻提示，暂时屏蔽其他提示");
			return;
		}
		EMHDJIPBPLJ eMHDJIPBPLJ = DLHHIDGNPEE(FPOPELPHALP);
		OEHOPJJANOL(eMHDJIPBPLJ, EFAOABPGIJN, HJANMMINPGN, BOGGAFBDAMH: false, NJFJAFGJMBC, MMDKNPEHOJJ, LCHDHKPOFMB);
		AJKNCHEJGEA value = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, KLPFKAPGPMH, eMHDJIPBPLJ);
		HDAIGMJIDGF.set_Item(eMHDJIPBPLJ, value);
	}

	private void GCFOMAILEEM(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is EMHDJIPBPLJ eMHDJIPBPLJ)
		{
			HDAIGMJIDGF.Remove(eMHDJIPBPLJ);
			CIONJNGMHLO(eMHDJIPBPLJ);
		}
	}
}
