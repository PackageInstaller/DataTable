using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBFFOJHDMNH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BMPLNHHPOFB
	{
		public DBFFOJHDMNH _003C_003E4__this;

		public OIJFLKHENML itemData;

		public Action _003C_003E9__2;

		internal unsafe void IANGHEOIOFI()
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCD*/;
		}

		internal unsafe void DEHILHKADFN(object obj)
		{
			_003C_003E4__this.APOCDIBOIOH();
			IJEJOMCEIAJ.CKJIKODGJLJ((uint)itemData.FJOHFBDLKDH[0], MBHBBBGOJGC: false, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xCD*/;
			});
		}

		public BMPLNHHPOFB()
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

		internal unsafe void AJOOANCFHNC()
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCD*/;
		}
	}

	[CompilerGenerated]
	private sealed class FFCEDMCLLNA
	{
		public KOCGKBGPAJM showData;

		public BMPLNHHPOFB CS_0024_003C_003E8__locals1;

		internal void KBKIKHECJCA(object obj)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.APOCDIBOIOH();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinGashaponWeaponDisplayPanel, showData);
		}

		public FFCEDMCLLNA()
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

	private GameObject BLGOHOFGELL;

	private GameObject OMKGJJDOJKM;

	private Button HAPHBIGIMBG;

	private GFButton INADDIKEGLM;

	private Text IFGBBALIPOJ;

	private Image AFHJMEJDGOA;

	private RectTransform GPIEPMLFKAI;

	private GFButton LCDNKKKLHAA;

	private GFButton FGGHLNEHCHH;

	private RectTransform FPKBBHPOEKB;

	private RectTransform OPAKNOAFOML;

	private bool HHAEEMIBHGM;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private RepeatedField<PGCEMCDNEJI> ILJBMFDOJCE;

	private uint OJOMLALPNHM;

	private List<uint> POEDINDGEEO;

	private int GBFDGLCHEBG;

	private ELFHGMIKNKC NHAKKAKOALK;

	private ELFHGMIKNKC KFPDFPOMCNP;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ONGCBKDCHJJ;

	private RectTransform MBMCIEDOFJP;

	private RectTransform OCJJGAOBAFC;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		string lJOKKHADJFE = "Assets/_UI/Gashapon/GashaponSkipPanelV2.prefab";
		OMKGJJDOJKM = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		BLGOHOFGELL = UnityEngine.Object.Instantiate(OMKGJJDOJKM);
		BLGOHOFGELL.transform.SetParent(OCJJGAOBAFC.transform, worldPositionStays: false);
		LuaBindingNew component = BLGOHOFGELL.GetComponent<LuaBindingNew>();
		HAPHBIGIMBG = component.GMBACJEEACH<Button>("mBtn_BgSkip");
		INADDIKEGLM = component.GMBACJEEACH<GFButton>("mBtn_IconSkip");
		IFGBBALIPOJ = component.GMBACJEEACH<Text>("mText_Skip");
		AFHJMEJDGOA = component.GMBACJEEACH<Image>("mImage_Skip");
		GPIEPMLFKAI = component.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		LCDNKKKLHAA = component.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		FGGHLNEHCHH = component.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		FPKBBHPOEKB = component.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		OPAKNOAFOML = component.GMBACJEEACH<RectTransform>("mTrans_Drag");
		INADDIKEGLM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LCDNKKKLHAA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FGGHLNEHCHH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(HAPHBIGIMBG).onClick = KDNCKMFEGJL;
		MHCKECCEIAH.DCCGIKDBLPO(LCDNKKKLHAA).onClick = GDAPGCLPNHM;
		ONGCBKDCHJJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MBMCIEDOFJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HNPDKPBBNJF.EJIOKCJNFOL(GPIEPMLFKAI, JLDANEKNAAH: false);
		GDAPGCLPNHM(null);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KDNCKMFEGJL(GameObject PJIBLJBPEAO)
	{
		LCDNKKKLHAA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	private void GDAPGCLPNHM(GameObject PJIBLJBPEAO)
	{
		DAJCDMAMFBD?.OFCHJEBIIKP();
		POEDINDGEEO = Singleton<DFPIPJGBAHF>.Instance.JMFOCMGBEML(OJOMLALPNHM);
		LCDJLDGEPAB();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void APOCDIBOIOH()
	{
		ONGCBKDCHJJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MBMCIEDOFJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BLGOHOFGELL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OCJJGAOBAFC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ONGCBKDCHJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Special");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		OCJJGAOBAFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRoot");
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

	private unsafe void LCDJLDGEPAB()
	{
		BMPLNHHPOFB CS_0024_003C_003E8__locals13 = new BMPLNHHPOFB();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (GBFDGLCHEBG >= ILJBMFDOJCE.Count)
		{
			APOCDIBOIOH();
			PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(() =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			});
			pBAGCMJFFDJ.HDELJFCBLNC = 500001;
			pBAGCMJFFDJ.LHDBHFGNLEJ = HOFJDJDNLAN.SkinGacha;
			pBAGCMJFFDJ.NBGJBKAKGMN = new List<CPCHHGOFGPK.DFADGOHHMJC>();
			pBAGCMJFFDJ.CEKCHDFLCKG(ILJBMFDOJCE);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
			return;
		}
		uint num = ILJBMFDOJCE[GBFDGLCHEBG].HFECNFHCGGM;
		bool flag = POEDINDGEEO.IndexOf(num) > -1;
		CS_0024_003C_003E8__locals13.itemData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if ((ILJBMFDOJCE[GBFDGLCHEBG].MHKEFAALEGD == null || ILJBMFDOJCE[GBFDGLCHEBG].MHKEFAALEGD.Count <= 0) & flag)
		{
			if ((long)CS_0024_003C_003E8__locals13.itemData.PAPJDGEPNMB == 13)
			{
				NHAKKAKOALK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.APOCDIBOIOH();
					IJEJOMCEIAJ.CKJIKODGJLJ((uint)CS_0024_003C_003E8__locals13.itemData.FJOHFBDLKDH[0], MBHBBBGOJGC: false, () =>
					{
						if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Unknown opcode: 0xCD*/;
					});
				});
			}
			else if ((long)CS_0024_003C_003E8__locals13.itemData.PAPJDGEPNMB == 60 || (long)CS_0024_003C_003E8__locals13.itemData.PAPJDGEPNMB == 61)
			{
				FFCEDMCLLNA CS_0024_003C_003E8__locals15 = new FFCEDMCLLNA();
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals13;
				CS_0024_003C_003E8__locals15.showData = new KOCGKBGPAJM();
				CS_0024_003C_003E8__locals15.showData.HFECNFHCGGM = num;
				CS_0024_003C_003E8__locals15.showData.EKNGGLBKLLF = () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xCD*/;
				};
				KFPDFPOMCNP = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
				{
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.APOCDIBOIOH();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinGashaponWeaponDisplayPanel, CS_0024_003C_003E8__locals15.showData);
				});
			}
			else
			{
				GBFDGLCHEBG++;
				LCDJLDGEPAB();
			}
		}
		else
		{
			GBFDGLCHEBG++;
			LCDJLDGEPAB();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OMKGJJDOJKM);
		DAJCDMAMFBD?.OFCHJEBIIKP();
		NHAKKAKOALK?.OFCHJEBIIKP();
		KFPDFPOMCNP?.OFCHJEBIIKP();
		DAJCDMAMFBD = null;
		NHAKKAKOALK = null;
		KFPDFPOMCNP = null;
	}

	public DBFFOJHDMNH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		GEAJHMLCHFI gEAJHMLCHFI = BLBAOLKJKLI.CEGOMBCLFEM as GEAJHMLCHFI;
		HHAEEMIBHGM = gEAJHMLCHFI.KGNNOLOGODL;
		ILJBMFDOJCE = gEAJHMLCHFI.IAKNFJDIOPL;
		OJOMLALPNHM = gEAJHMLCHFI.BCHKCJMBCJF;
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
}
