using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCKHDACAGPF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int OHKCIDEALPH;

	private NKGGOFPEMDB HBBGPLCBOGN;

	private UICommonContainer DGKLDCGCLDK;

	private readonly List<Transform> JFAOLFPBIBK = new List<Transform>();

	private readonly List<OHHOMPIBIFI> LKLJBJIJKJL = new List<OHHOMPIBIFI>();

	private readonly List<INKNCPAOFIM> MDAFGAJMBAP = new List<INKNCPAOFIM>();

	private Vector2 IELCECJECBE;

	private readonly float ANCEMJGBPEI = 50f;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild PNJAGENCHNK;

	private RectTransform PKIICNJLGHL;

	private RectTransform OKJNJOILMAL;

	private RectTransform FAFAADHGGLP;

	private ScrollRect BJPPMBGFMIA;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		PNJAGENCHNK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Chapter");
		PKIICNJLGHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Switch");
		OKJNJOILMAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DotItem");
		FAFAADHGGLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPage");
		BJPPMBGFMIA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_ChapterList");
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject PJIBLJBPEAO)
	{
		KFKKOJBDCNC();
	}

	private void KFKKOJBDCNC()
	{
		CPCHHGOFGPK.DFPNIAJFIDH(30007);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void NPONELLBBMF(GameObject PJIBLJBPEAO)
	{
		ONDNFIIFLAJ();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void PBHBCLLKFLP(int CFGFHBDICOJ)
	{
		if (CFGFHBDICOJ.PDGJBGCPCDD())
		{
			BGEPPJKBMOK();
		}
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 OEEPKDMMFMA)
	{
		IELCECJECBE = DMLAAAJAFLL.position;
	}

	private void ILMMGEBFOMP()
	{
		if (OHKCIDEALPH >= LKLJBJIJKJL.Count - 1)
		{
			Debug.Log($"_curSelectItem == {OHKCIDEALPH} in UICombatEXMainPanel.OnClickLeft()!");
			return;
		}
		OHKCIDEALPH++;
		BGEPPJKBMOK();
	}

	[CompilerGenerated]
	private void ONHOONOAHBE(int LFJICLOHMME)
	{
		if (!LFJICLOHMME.PDGJBGCPCDD())
		{
			return;
		}
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.ExStage, (int CFGFHBDICOJ) =>
		{
			if (CFGFHBDICOJ.PDGJBGCPCDD())
			{
				BGEPPJKBMOK();
			}
		});
	}

	private void KPOGOABHMPI()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void EPOPCFGMODG()
	{
		if (OHKCIDEALPH <= 0)
		{
			Debug.Log($"_curSelectItem == {OHKCIDEALPH} in UICombatEXMainPanel.OnClickLeft()!");
			return;
		}
		OHKCIDEALPH--;
		BGEPPJKBMOK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (Transform item in JFAOLFPBIBK)
		{
			Object.Destroy(item.gameObject);
		}
		JFAOLFPBIBK.Clear();
		foreach (OHHOMPIBIFI item2 in LKLJBJIJKJL)
		{
			item2.MHEEICBDOEE();
		}
		LKLJBJIJKJL.Clear();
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

	private void BGEPPJKBMOK()
	{
		for (int i = 0; i < JFAOLFPBIBK.Count; i++)
		{
			JFAOLFPBIBK.get_Item(i).GetChild(0).gameObject.SetActive(i != OHKCIDEALPH);
			JFAOLFPBIBK.get_Item(i).GetChild(1).gameObject.SetActive(i == OHKCIDEALPH);
		}
		if (OHKCIDEALPH > 0)
		{
			HBBGPLCBOGN.DHMMAECJJPA.gameObject.SetActive(value: true);
			bool active = false;
			for (int num = OHKCIDEALPH - 1; num >= 0; num--)
			{
				if (Singleton<MNCPMBBNIBD>.Instance.EBAEPBGGMFI(MDAFGAJMBAP.get_Item(num)))
				{
					active = true;
					break;
				}
			}
			HBBGPLCBOGN.DEIIECLJEFM.parent.gameObject.SetActive(active);
		}
		else
		{
			HBBGPLCBOGN.DHMMAECJJPA.gameObject.SetActive(value: false);
			HBBGPLCBOGN.DEIIECLJEFM.parent.gameObject.SetActive(value: false);
		}
		if (OHKCIDEALPH < LKLJBJIJKJL.Count - 1)
		{
			HBBGPLCBOGN.KHOEHFIDBCE.gameObject.SetActive(value: true);
			bool active2 = false;
			for (int j = OHKCIDEALPH + 1; j < MDAFGAJMBAP.Count; j++)
			{
				if (Singleton<MNCPMBBNIBD>.Instance.EBAEPBGGMFI(MDAFGAJMBAP.get_Item(j)))
				{
					active2 = true;
					break;
				}
			}
			HBBGPLCBOGN.LKMDFIJFGPG.parent.gameObject.SetActive(active2);
		}
		else
		{
			HBBGPLCBOGN.KHOEHFIDBCE.gameObject.SetActive(value: false);
			HBBGPLCBOGN.LKMDFIJFGPG.parent.gameObject.SetActive(value: false);
		}
		MHCKECCEIAH.KDGELADDEMN(LKLJBJIJKJL.get_Item(OHKCIDEALPH).IIOABMACGMK.gameObject.AJCPPGBMDJO(), BJPPMBGFMIA, PNJAGENCHNK.AJCPPGBMDJO(), KOIOGLNOFPH: true, 0.3f);
		LKLJBJIJKJL.get_Item(OHKCIDEALPH).OOBMAFNFHCM();
		for (int k = 0; k < LKLJBJIJKJL.Count; k++)
		{
			LKLJBJIJKJL.get_Item(k).OCJHPGDFPFE(OHKCIDEALPH == k);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void ONDNFIIFLAJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.ExStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		foreach (INKNCPAOFIM item2 in LKPKEOCIFAI.DKLEAIFBAFF.GetList())
		{
			bool flag = true;
			JNPMBMOANCH dataById2 = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(21L);
			if (dataById2 != null)
			{
				foreach (uint item3 in dataById2.BJHIGAPDGBP)
				{
					CEIALKKAAJD dataById3 = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item3);
					if (dataById3.LNJFNFJHPJH == item2.BJHIGAPDGBP && dataById3.OLFFCCHBKAN > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				MDAFGAJMBAP.Add(item2);
				OHHOMPIBIFI oHHOMPIBIFI = new OHHOMPIBIFI(PNJAGENCHNK.GHHMGPGKEBD());
				oHHOMPIBIFI.PKBKGFGNFBL(item2);
				LKLJBJIJKJL.Add(oHHOMPIBIFI);
			}
		}
		JFAOLFPBIBK.Add(OKJNJOILMAL);
		for (int i = 0; i < MDAFGAJMBAP.Count - 1; i++)
		{
			RectTransform item = Object.Instantiate(OKJNJOILMAL, FAFAADHGGLP);
			JFAOLFPBIBK.Add(item);
		}
		DGKLDCGCLDK = PKIICNJLGHL.GetComponent<UICommonContainer>();
		HBBGPLCBOGN = new NKGGOFPEMDB(DGKLDCGCLDK.HFMJBAMEBMN().transform, PKIICNJLGHL);
		HBBGPLCBOGN.FEJIFPHPEGM(EPOPCFGMODG);
		HBBGPLCBOGN.COLOPNEGPOD(ILMMGEBFOMP);
		HBBGPLCBOGN.AJDIFEEMBDC.color = OGHFECDKBND.IMGCEMFKKDC;
		HBBGPLCBOGN.HAHCCLGKKAO.color = OGHFECDKBND.IMGCEMFKKDC;
		for (int j = 0; j < LKLJBJIJKJL.Count; j++)
		{
			if (!LKLJBJIJKJL.get_Item(j).AOGGAFGABJK())
			{
				OHKCIDEALPH = j;
				break;
			}
		}
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONDNFIIFLAJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EOEFCKDNDBN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KPOGOABHMPI();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CNIINIAEBBJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KFKKOJBDCNC();
		};
		MLMKNPCIAIB(HCAAMFHNMPN.OnGetReward, OOBMAFNFHCM);
		DragHelper dragHelper = DragHelper.GMBACJEEACH(BJPPMBGFMIA.gameObject);
		dragHelper.FreeDrag = false;
		dragHelper.onBeginDrag = BONEDDNPILJ;
		dragHelper.onEndDrag = DIHJNMIPNJM;
		OOBMAFNFHCM(null);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OOBMAFNFHCM(null);
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 OEEPKDMMFMA)
	{
		Vector2 position = DMLAAAJAFLL.position;
		float num = position.x - IELCECJECBE.x;
		if (!(Mathf.Abs(position.y - IELCECJECBE.y) > Mathf.Abs(num)) && Mathf.Abs(num) >= ANCEMJGBPEI)
		{
			if (num > 0f)
			{
				EPOPCFGMODG();
			}
			else
			{
				ILMMGEBFOMP();
			}
		}
	}

	public GCKHDACAGPF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void FPABMLAFMEE(GameObject PJIBLJBPEAO)
	{
		KPOGOABHMPI();
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MNCPMBBNIBD>.Instance.BJKOOGPBLIA((int LFJICLOHMME) =>
		{
			if (LFJICLOHMME.PDGJBGCPCDD())
			{
				Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.ExStage, (int CFGFHBDICOJ) =>
				{
					if (CFGFHBDICOJ.PDGJBGCPCDD())
					{
						BGEPPJKBMOK();
					}
				});
			}
		});
	}
}
