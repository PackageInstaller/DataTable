using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCFIPHHEONJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EILEKCIAFOI
	{
		public int JONOLPJOCKG;

		public int CBJNDIILHBB;

		public ALFOOBAFOFO PHKHLAHNGKB;

		public EILEKCIAFOI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private int LALPKBAFPDG;

	private int EINAHBABDDE;

	private uint AECGAIEEJOD;

	private List<GOCIBECLJDA> MOLLBAIAKEA = new List<GOCIBECLJDA>();

	private Dictionary<uint, int> PHKHNNCIDCE = new Dictionary<uint, int>();

	private ALFOOBAFOFO DLLEBAHNOFO;

	private float HBCHKMLMKAI = -54f;

	private float NBNECABGAGK = 112f;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button AHPKDCHMMLK;

	private Button EFNGIBDCLCK;

	private ScrollListChild KAJIADBBMCL;

	private Text MDPHBEDHNFI;

	private VerticalLayoutGroup DCAENCALCPB;

	private Image FOBCCEGPHCE;

	public ALFOOBAFOFO FCGMIKMDMCE
	{
		get
		{
			if (DLLEBAHNOFO != null)
			{
				return DLLEBAHNOFO;
			}
			return Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(LALPKBAFPDG);
		}
	}

	public bool PPDKKLPAAIC => DLLEBAHNOFO != null;

	private GOCIBECLJDA JMGKCIPBNEI(uint KOKKEMABOMA)
	{
		GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(KOKKEMABOMA);
		return MOLLBAIAKEA.get_Item((int)dataById.OFEAMDIDEMG);
	}

	public void LLOGDGPNFNJ(uint KOKKEMABOMA)
	{
		AECGAIEEJOD = KOKKEMABOMA;
		JMGKCIPBNEI(AECGAIEEJOD).IIOABMACGMK.SetAsLastSibling();
		HOEONJGOGON();
	}

	public KCFIPHHEONJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		EILEKCIAFOI eILEKCIAFOI = BLBAOLKJKLI.CEGOMBCLFEM as EILEKCIAFOI;
		LALPKBAFPDG = eILEKCIAFOI.JONOLPJOCKG;
		EINAHBABDDE = eILEKCIAFOI.CBJNDIILHBB;
		AECGAIEEJOD = 0u;
		DLLEBAHNOFO = eILEKCIAFOI.PHKHLAHNGKB;
	}

	[CompilerGenerated]
	private void HDKCCCCLDPL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected unsafe override void HEKGDJBHLCE()
	{
		//Discarded unreachable code: IL_0012, IL_001e
		//IL_0031: Invalid comparison between F4 and Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_001e*/;
		}
		((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = *(byte*)(nint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != (/*Error near IL_000a: Stack underflow*/ ^ *(sbyte*)(nint)/*Error near IL_0009: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nint)unchecked(/*Error near IL_000d: Stack underflow*/ % /*Error near IL_000d: Stack underflow*/);
			/*Error near IL_000e: Unknown opcode: 0xF0*/;
		}
	}

	private bool KFOLGANNBLH()
	{
		List<uint> list = FCGMIKMDMCE.GBAGPFHFPKB(EINAHBABDDE).DHNKCLMLGLN();
		bool result = false;
		foreach (KeyValuePair<uint, int> item in PHKHNNCIDCE)
		{
			if (list.get_Item(item.Value) != item.Key)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HOEONJGOGON()
	{
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			uint num = 0u;
			foreach (KeyValuePair<uint, int> item in PHKHNNCIDCE)
			{
				if (item.Value == i)
				{
					num = item.Key;
				}
			}
			int jFDBEBMJNEE = i;
			GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(num);
			GOCIBECLJDA gOCIBECLJDA = JMGKCIPBNEI(num);
			if (AECGAIEEJOD != 0)
			{
				gOCIBECLJDA.LPPAJJGAGKC(jFDBEBMJNEE, (AECGAIEEJOD == num) ? GOCIBECLJDA.LKMBJIJPDKA.Draging : GOCIBECLJDA.LKMBJIJPDKA.DragingNormal);
			}
			else if (dataById.JGAEACFOCNA == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) > 0)
			{
				gOCIBECLJDA.LPPAJJGAGKC(jFDBEBMJNEE, (!flag) ? GOCIBECLJDA.LKMBJIJPDKA.Using : GOCIBECLJDA.LKMBJIJPDKA.Normal);
				flag = true;
			}
			else
			{
				gOCIBECLJDA.LPPAJJGAGKC(jFDBEBMJNEE, GOCIBECLJDA.LKMBJIJPDKA.NoNum);
			}
		}
	}

	private void PFGNIPBMFKJ(GameObject PJIBLJBPEAO)
	{
		List<uint> list = FCGMIKMDMCE.GBAGPFHFPKB(EINAHBABDDE).DHNKCLMLGLN();
		if (KFOLGANNBLH())
		{
			foreach (KeyValuePair<uint, int> item in PHKHNNCIDCE)
			{
				list.set_Item(item.Value, item.Key);
			}
			if (PPDKKLPAAIC)
			{
				FCGMIKMDMCE.GBAGPFHFPKB(EINAHBABDDE).BBMCDCFNJII.Clear();
				FCGMIKMDMCE.GBAGPFHFPKB(EINAHBABDDE).BBMCDCFNJII.AddRange(list);
			}
			else
			{
				Singleton<CHBCOICEBKF>.Instance.EHLNHCEOLPH((uint)LALPKBAFPDG, (uint)EINAHBABDDE, list);
			}
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public void FIKBFIPGNJJ()
	{
		GOCIBECLJDA gOCIBECLJDA = JMGKCIPBNEI(AECGAIEEJOD);
		foreach (KeyValuePair<uint, int> item in PHKHNNCIDCE)
		{
			if (item.Key == AECGAIEEJOD)
			{
				gOCIBECLJDA.PDPOEGBNICF(item.Value);
			}
		}
		AECGAIEEJOD = 0u;
		HOEONJGOGON();
	}

	[CompilerGenerated]
	private void OFFEHFLMIBG(object GLMFLEDLPEK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FENBNFIADNK(GameObject PJIBLJBPEAO)
	{
		if (KFOLGANNBLH())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(823107), null, (object GLMFLEDLPEK) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}, null, HFAKLOGEFPC);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected unsafe override void CADMIGPKNIM()
	{
		//Discarded unreachable code: IL_0012, IL_001e
		//IL_0031: Invalid comparison between F4 and Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_001e*/;
		}
		((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = *(byte*)(nint)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != (/*Error near IL_000a: Stack underflow*/ ^ *(sbyte*)(nint)/*Error near IL_0009: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nint)unchecked(/*Error near IL_000d: Stack underflow*/ % /*Error near IL_000d: Stack underflow*/);
			/*Error near IL_000e: Unknown opcode: 0xF0*/;
		}
	}

	public float GDMEHLILANI(int JFDBEBMJNEE)
	{
		return HBCHKMLMKAI - (float)JFDBEBMJNEE * NBNECABGAGK;
	}

	protected override void LKOLLIOIEBI()
	{
		if (AECGAIEEJOD == 0 || !RectTransformUtility.ScreenPointToWorldPointInRectangle(EANLGNOHIBE.GetComponent<RectTransform>(), GFInput.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var worldPoint))
		{
			return;
		}
		GOCIBECLJDA gOCIBECLJDA = JMGKCIPBNEI(AECGAIEEJOD);
		RectTransform component = gOCIBECLJDA.IIOABMACGMK.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		component.position = worldPoint;
		anchoredPosition.y = Mathf.Clamp(component.anchoredPosition.y, GDMEHLILANI(2), GDMEHLILANI(0));
		component.anchoredPosition = anchoredPosition;
		int value = ECMDNNNJOMB(anchoredPosition.y);
		value = Mathf.Clamp(value, 0, 2);
		if (PHKHNNCIDCE.get_Item(AECGAIEEJOD) == value)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item in PHKHNNCIDCE)
		{
			if (item.Value == value)
			{
				PHKHNNCIDCE.set_Item(item.Key, PHKHNNCIDCE.get_Item(AECGAIEEJOD));
				JMGKCIPBNEI(item.Key).PDPOEGBNICF(PHKHNNCIDCE.get_Item(item.Key));
				break;
			}
		}
		PHKHNNCIDCE.set_Item(AECGAIEEJOD, value);
		gOCIBECLJDA.PFCMEJCNCJO(value);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public int ECMDNNNJOMB(float DICDPMKDPDN)
	{
		return (int)Mathf.Round((HBCHKMLMKAI - DICDPMKDPDN) / NBNECABGAGK);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI(FENBNFIADNK);
		DFKHKPJCBEP.HNHNMLLJGOI(FENBNFIADNK);
		EFNGIBDCLCK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		AHPKDCHMMLK.HNHNMLLJGOI(PFGNIPBMFKJ);
		for (int num = 0; num < 3; num++)
		{
			MOLLBAIAKEA.Add(new GOCIBECLJDA(KAJIADBBMCL.GHHMGPGKEBD(), this));
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(DCAENCALCPB.GetComponent<RectTransform>());
		DCAENCALCPB.enabled = false;
		EIMCGCHFEJM eIMCGCHFEJM = FCGMIKMDMCE.GBAGPFHFPKB(EINAHBABDDE);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(eIMCGCHFEJM.INPCDELNIBI().NKJEENJHGMG);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.JAPCCMLLBPK(eIMCGCHFEJM.HMLOCELPAKD);
		List<uint> list = eIMCGCHFEJM.DHNKCLMLGLN();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			uint num3 = list.get_Item(num2);
			PHKHNNCIDCE.set_Item(num3, num2);
			GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(num3);
			MOLLBAIAKEA.get_Item((int)dataById.OFEAMDIDEMG).PKBKGFGNFBL(num3);
		}
		HOEONJGOGON();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCAENCALCPB = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mVerticalLayoutGroup_GrpList");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}
}
