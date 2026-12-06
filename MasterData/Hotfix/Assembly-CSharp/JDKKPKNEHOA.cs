using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDKKPKNEHOA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NECCEDDJBCD
	{
		private Text NEPMFJFBPAG;

		private Text MIMGHGNCBCP;

		private Image OKIBCJPDNPI;

		private GameObject FGIAILLPFEB;

		public NECCEDDJBCD(Transform OIAPNLFMIFI, Transform IIHMKDNGOAA, uint JDIOPLGDMBD)
		{
			FGIAILLPFEB = Object.Instantiate(OIAPNLFMIFI.gameObject, IIHMKDNGOAA, worldPositionStays: false);
			LuaBindingNew component = FGIAILLPFEB.GetComponent<LuaBindingNew>();
			NEPMFJFBPAG = component.GMBACJEEACH<Text>("mText_ExLv");
			MIMGHGNCBCP = component.GMBACJEEACH<Text>("mText_Type");
			OKIBCJPDNPI = component.GMBACJEEACH<Image>("mImg_Icon");
			MBDIDLLOBNH dataById = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(JDIOPLGDMBD);
			MIMGHGNCBCP.text = dataById.MFDGJNDEAPN.EFBNCCHMFCE;
			NEPMFJFBPAG.text = dataById.JJDBINEHHEK.ToString();
		}

		public void GCOIBHGFMOC()
		{
			Object.Destroy(FGIAILLPFEB);
		}
	}

	private LuaBindingNew EBPOFLJGDIC;

	private Button ENLBHBDBHGN;

	private Button EBKJPOHGDOK;

	private ScrollListChild GJLLICNGNLB;

	private List<NECCEDDJBCD> IECLFCNNIAO = new List<NECCEDDJBCD>();

	private GameObject OMBPDPPKGKP;

	private GameObject OIOJHEFIPDM;

	private List<uint> KEFMNDOJNKH = new List<uint>();

	private int HOHNNDCCCDA(uint JPCOPJPNLCI, uint MNBIFOMOPAC)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ulong)/*Error near IL_0003: Stack underflow*/;
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject PJIBLJBPEAO)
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

	private void KIIINOKOCAI()
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FHGGJCMAKPP { MNLOBDNHMLN: not null } fHGGJCMAKPP))
		{
			return;
		}
		foreach (uint item2 in fHGGJCMAKPP.MNLOBDNHMLN)
		{
			KEFMNDOJNKH.Add(item2);
		}
		KEFMNDOJNKH.Sort(HOHNNDCCCDA);
		foreach (uint item3 in KEFMNDOJNKH)
		{
			NECCEDDJBCD item = new NECCEDDJBCD(GJLLICNGNLB.childItem, GJLLICNGNLB.transform, item3);
			IECLFCNNIAO.Add(item);
		}
		OIOJHEFIPDM.SetActive(KEFMNDOJNKH.Count == 0);
		OMBPDPPKGKP.SetActive(KEFMNDOJNKH.Count > 0);
	}

	public JDKKPKNEHOA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KIIINOKOCAI();
		ENLBHBDBHGN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		EBKJPOHGDOK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
	}

	protected override void FALCDMCOLAO()
	{
		foreach (NECCEDDJBCD item in IECLFCNNIAO)
		{
			item.GCOIBHGFMOC();
		}
		IECLFCNNIAO.Clear();
		KEFMNDOJNKH.Clear();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ENLBHBDBHGN = EBPOFLJGDIC.GMBACJEEACH<Transform>("m_BtnClose").GetComponent<UIContainer>().BAELAHFIHKD();
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("m_BtnCloseBg");
		OMBPDPPKGKP = EBPOFLJGDIC.GMBACJEEACH<Transform>("m_GrpList").gameObject;
		OIOJHEFIPDM = EBPOFLJGDIC.GMBACJEEACH<Transform>("m_GrpNone").gameObject;
		GJLLICNGNLB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGripListContent");
		OIOJHEFIPDM.SetActive(value: true);
		OMBPDPPKGKP.SetActive(value: false);
	}

	[CompilerGenerated]
	private void HEGOKAMJJMO(GameObject PJIBLJBPEAO)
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
}
