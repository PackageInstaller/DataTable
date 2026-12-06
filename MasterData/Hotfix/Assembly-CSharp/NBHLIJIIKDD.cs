using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBHLIJIIKDD : MOPLMMDAMPK
{
	[CompilerGenerated]
	private sealed class FBIHDMGHABB
	{
		public LayoutElement layoutElement;

		public NBHLIJIIKDD _003C_003E4__this;

		public FBIHDMGHABB()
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

		internal void IONALCKIEOG(object obj)
		{
			if (layoutElement != null)
			{
				Vector2 vector = HNPDKPBBNJF.LMCJEDNDHFI(_003C_003E4__this.MDPHBEDHNFI.transform.gameObject);
				layoutElement.minWidth = Mathf.CeilToInt(vector.x) + 4;
			}
		}
	}

	public Button ILBHDFODPJI;

	public uint BIHGBDDFFIH;

	public Animator JODIKCJCEIP;

	public Transform HPIHCFMCCNA;

	public Transform GIPKLBDAFIB;

	public Transform GAFJEMGGHGC;

	private bool OLNJLCGMCGL;

	private GameObject HOODHEPCCMM;

	private Image BLOLOFAOMFI;

	private Sprite LLDIPGINMJJ;

	private Image OGFAJINCFKM;

	private Sprite PDEGPILAHHA;

	private List<Object> IDPMABGKKPB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private RectTransform NGAHDLCHJLE;

	private RectTransform HDNOCBKKKCH;

	private Text MDPHBEDHNFI;

	private Text BIFLHCKBIDJ;

	private RectTransform NABPEJGNHFA;

	private GFButton BHMBNPHKLKN;

	private Animator IIELBLPBLKC;

	private RectTransform DMDKOPNEBHL;

	private RectTransform MPHCPDEGMGF;

	private RectTransform OPMCAAFEACI;

	private RectTransform BJAOFFDKHPN;

	private Image CODCGNDDHPH;

	private RectTransform DHEGKBFDILJ;

	private Text ALMFHJPKJKH;

	public void DMMONLCCNNI()
	{
		if (JJOLCIIBHAF.HBFGNBDOMEE(out var FCMKJABEDAA))
		{
			DHEGKBFDILJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			ALMFHJPKJKH.text = FCMKJABEDAA;
		}
		else
		{
			DHEGKBFDILJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BIFLHCKBIDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Random");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		DMDKOPNEBHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointNode");
		MPHCPDEGMGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivitieOpen");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		BJAOFFDKHPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyBuff");
		CODCGNDDHPH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EventIcon");
		DHEGKBFDILJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text_New");
		ALMFHJPKJKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Notice");
	}

	public void PKBKGFGNFBL(JABCCHKOALH DMLAAAJAFLL)
	{
		FBIHDMGHABB CS_0024_003C_003E8__locals5 = new FBIHDMGHABB();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		BIHGBDDFFIH = DMLAAAJAFLL.BJHIGAPDGBP;
		MDPHBEDHNFI.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		CS_0024_003C_003E8__locals5.layoutElement = MDPHBEDHNFI.transform.GetComponent<LayoutElement>();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object obj) =>
		{
			if (CS_0024_003C_003E8__locals5.layoutElement != null)
			{
				Vector2 vector = HNPDKPBBNJF.LMCJEDNDHFI(CS_0024_003C_003E8__locals5._003C_003E4__this.MDPHBEDHNFI.transform.gameObject);
				CS_0024_003C_003E8__locals5.layoutElement.minWidth = Mathf.CeilToInt(vector.x) + 4;
			}
		});
		int num = Random.Range(10, 99);
		int num2 = Random.Range(1000, 9999);
		int num3 = Random.Range(10, 99);
		BIFLHCKBIDJ.text = $"//.{num}.{num2}.{num3}";
		CNOJEBGJKCK();
	}

	public void PMOAKGBKGMM(Object BPNAMLNEDMJ)
	{
		if (IDPMABGKKPB == null)
		{
			IDPMABGKKPB = new List<Object>();
		}
		IDPMABGKKPB.Add(BPNAMLNEDMJ);
	}

	public void BIPHEMFGAFD(ScrollListChild NMMILDIJDLE)
	{
		GameObject gameObject = (HOODHEPCCMM = Object.Instantiate(GHNBFGMBPMD.IMKLEAPEFAC("CommandCenter/Btn_CommandCenterLeftTabItem.prefab", this)));
		CABFAEFNFJI(HOODHEPCCMM.transform);
		ILBHDFODPJI = BHMBNPHKLKN;
		HPIHCFMCCNA = HDNOCBKKKCH;
		JODIKCJCEIP = IIELBLPBLKC;
		JODIKCJCEIP.keepAnimatorControllerStateOnDisable = true;
		HPIHCFMCCNA = HDNOCBKKKCH;
		GIPKLBDAFIB = DMDKOPNEBHL;
		GAFJEMGGHGC = MPHCPDEGMGF;
		if (NMMILDIJDLE != null)
		{
			MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		}
	}

	public NBHLIJIIKDD()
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

	public void HEDIGFCNGPL()
	{
		if (BIHGBDDFFIH == 13000 && !OLNJLCGMCGL)
		{
			OPMCAAFEACI.KJKHOEOBEPE(Singleton<HAICIEFCEOB>.Instance.KGJPLIIPIBB());
		}
	}

	public void NFEKOHPJLAA()
	{
		int num = Singleton<ELCLECKEIGP>.Instance.CFMAALMNJFH();
		bool jLDANEKNAAH = (num & 2) > 0;
		bool jLDANEKNAAH2 = (num & 4) > 0;
		BJAOFFDKHPN.KJKHOEOBEPE(OLNJLCGMCGL);
		CODCGNDDHPH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (BLOLOFAOMFI == null)
		{
			BLOLOFAOMFI = Object.Instantiate(CODCGNDDHPH, BJAOFFDKHPN);
			LLDIPGINMJJ = APCFNMEIDEM.GBFPPEEJKLD("Enter/Icon_DormEnterPanel_Event1");
		}
		if (OGFAJINCFKM == null)
		{
			OGFAJINCFKM = Object.Instantiate(CODCGNDDHPH, BJAOFFDKHPN);
			PDEGPILAHHA = APCFNMEIDEM.GBFPPEEJKLD("Enter/Icon_DormEnterPanel_Event2");
		}
		BLOLOFAOMFI.KJKHOEOBEPE(jLDANEKNAAH);
		OGFAJINCFKM.KJKHOEOBEPE(jLDANEKNAAH2);
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(HOODHEPCCMM);
	}

	public void CNOJEBGJKCK()
	{
		OLNJLCGMCGL = !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(BIHGBDDFFIH);
		NGAHDLCHJLE.KJKHOEOBEPE(OLNJLCGMCGL);
		NABPEJGNHFA.KJKHOEOBEPE(!OLNJLCGMCGL);
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.SetBool("Unlock", !OLNJLCGMCGL);
		}
	}
}
