using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LAKBNJOKOPJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LGLCGIKHDJK
	{
		public uint COPHNIIMEGK;

		public long ONICPOLHFEP;

		public LGLCGIKHDJK(uint FFKOCPJABGH, long HAKHMKADMOO)
		{
			COPHNIIMEGK = FFKOCPJABGH;
			ONICPOLHFEP = HAKHMKADMOO;
		}
	}

	[CompilerGenerated]
	private sealed class AJJLPBANFDE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LAKBNJOKOPJ _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAE*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xAE*/;
			}
		}

		[DebuggerHidden]
		public AJJLPBANFDE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			LAKBNJOKOPJ lAKBNJOKOPJ = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				lAKBNJOKOPJ.GKDOPPAEJOG();
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private uint LNELHJPOFHG;

	private long ODAHENDGBND;

	private Animator GNDMAADLEOH;

	private bool PDJLMMFIECF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private GFButton BENGFNJACME;

	private GFButton NPCNKHCIPEJ;

	private GFButton GGMOOAPGDEF;

	private GFButton HBKIENBOAFH;

	private Text BENCIODCELI;

	private UICountdown AEAEMNGPIFA;

	private RectTransform HDNOCBKKKCH;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GKDOPPAEJOG()
	{
		LGBMNMMHLLL dataById = LKPKEOCIFAI.MPLIFJJBOAJ.GetDataById(LNELHJPOFHG);
		uint num = dataById.CMNEKKIPHJM;
		if (num != 0)
		{
			KECMOMBLHJL.CJCFMJDCPML(num, (Action ACCGGGPIHAM, bool FMDHHEJLPML) =>
			{
				GNDMAADLEOH.SetBool("FadeIn", PDJLMMFIECF);
				GNDMAADLEOH.SetBool("FadeInNormal", !PDJLMMFIECF);
				if (!Singleton<KPJKINEKOFP>.Instance.KKEACBCCELD(LNELHJPOFHG))
				{
					Singleton<KPJKINEKOFP>.Instance.BIGMKKCBIGJ(LNELHJPOFHG, (int FBALCCPOKGO) =>
					{
						if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
						{
							MAIFJPCNBGP();
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						}
					});
				}
			});
		}
		else
		{
			LoggerHelper.Error($"avg_param：{dataById.CMNEKKIPHJM}不是有效的avg剧情id，请检查配置");
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public LAKBNJOKOPJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		base.FALCDMCOLAO();
	}

	private void ELGCHINMIFK(GameObject PJIBLJBPEAO)
	{
	}

	private void CIBHKKGJLFC()
	{
		GNDMAADLEOH = MLLNNPOCEDM.NAGJNDMIAFA("Root").GetComponent<Animator>();
		PDJLMMFIECF = true;
		LGBMNMMHLLL dataById = LKPKEOCIFAI.MPLIFJJBOAJ.GetDataById(LNELHJPOFHG);
		BENCIODCELI.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(ODAHENDGBND);
		AEAEMNGPIFA.LANABCFKEAD((bool NBGPKFCBCMC) =>
		{
			_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
			/*Error near IL_0002: Unknown opcode: 0xC4*/;
		});
		MAIFJPCNBGP();
	}

	protected override void ALOHINJCNFG()
	{
		GNDMAADLEOH.SetBool("FadeIn", PDJLMMFIECF);
		GNDMAADLEOH.SetBool("FadeInNormal", !PDJLMMFIECF);
		if (PDJLMMFIECF)
		{
			PDJLMMFIECF = false;
			if (!Singleton<KPJKINEKOFP>.Instance.KKEACBCCELD(LNELHJPOFHG))
			{
				Singleton<KOOODOBOGBA>.Instance.BAEBDOKBFOI.StartCoroutine(JBOMKHJOEFD());
			}
		}
		base.ALOHINJCNFG();
	}

	[IteratorStateMachine(typeof(AJJLPBANFDE))]
	private IEnumerator JBOMKHJOEFD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AJJLPBANFDE(0)
		{
			_003C_003E4__this = this
		};
	}

	private void LJHJDMKCOKH(GameObject PJIBLJBPEAO)
	{
		GKDOPPAEJOG();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(BENGFNJACME).onClick = IOEFMKIFDEL;
		MHCKECCEIAH.DCCGIKDBLPO(NPCNKHCIPEJ).onClick = ALFNCAFNCHJ;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(HBKIENBOAFH).onClick = LJHJDMKCOKH;
	}

	[CompilerGenerated]
	private void JNJKNCEEDEP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			MAIFJPCNBGP();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	private void ALFNCAFNCHJ(GameObject PJIBLJBPEAO)
	{
		LGBMNMMHLLL dataById = LKPKEOCIFAI.MPLIFJJBOAJ.GetDataById(LNELHJPOFHG);
		string text = dataById.CKHEDPKDDPC;
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			LoggerHelper.Error($"活动id:{LNELHJPOFHG}, 未配置有效的h5 url, h5_param：{dataById.CKHEDPKDDPC}不是有效的，请检查配置");
		}
		else
		{
			HELGKFALMAF.FJCKNDEFDKB(text + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token), DBCBNIIACHO.OutSourceURL);
		}
	}

	private void PEFEECLIDJG()
	{
	}

	private void MAIFJPCNBGP()
	{
		HDNOCBKKKCH.gameObject.SetActive(value: false);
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

	[CompilerGenerated]
	private void HOHNKJAHGCM(Action ACCGGGPIHAM, bool FMDHHEJLPML)
	{
		GNDMAADLEOH.SetBool("FadeIn", PDJLMMFIECF);
		GNDMAADLEOH.SetBool("FadeInNormal", !PDJLMMFIECF);
		if (Singleton<KPJKINEKOFP>.Instance.KKEACBCCELD(LNELHJPOFHG))
		{
			return;
		}
		Singleton<KPJKINEKOFP>.Instance.BIGMKKCBIGJ(LNELHJPOFHG, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				MAIFJPCNBGP();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	[CompilerGenerated]
	private void COEOOHNFGED(bool NBGPKFCBCMC)
	{
		_ = ((byte[])/*Error near IL_0002: Stack underflow*/)[(object)null];
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	[CompilerGenerated]
	private void OHDOPBIAIMN(Action ACCGGGPIHAM, bool FMDHHEJLPML)
	{
		GNDMAADLEOH.SetBool("FadeIn", PDJLMMFIECF);
		GNDMAADLEOH.SetBool("FadeInNormal", !PDJLMMFIECF);
	}

	private void AJADEGGCNOK()
	{
	}

	private void IOEFMKIFDEL(GameObject PJIBLJBPEAO)
	{
		LGBMNMMHLLL dataById = LKPKEOCIFAI.MPLIFJJBOAJ.GetDataById(LNELHJPOFHG);
		uint num = dataById.BBIPMHEICGL;
		if (num != 0)
		{
			KECMOMBLHJL.CJCFMJDCPML(num, (Action ACCGGGPIHAM, bool FMDHHEJLPML) =>
			{
				GNDMAADLEOH.SetBool("FadeIn", PDJLMMFIECF);
				GNDMAADLEOH.SetBool("FadeInNormal", !PDJLMMFIECF);
			});
		}
		else
		{
			LoggerHelper.Error($"avg_param：{dataById.CMNEKKIPHJM}不是有效的avg剧情id，请检查配置");
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		LGLCGIKHDJK lGLCGIKHDJK = MMCIMBBDCPD.CEGOMBCLFEM as LGLCGIKHDJK;
		LNELHJPOFHG = lGLCGIKHDJK.COPHNIIMEGK;
		ODAHENDGBND = lGLCGIKHDJK.ONICPOLHFEP;
		CIBHKKGJLFC();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		BENGFNJACME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Letter");
		NPCNKHCIPEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Bind");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		HBKIENBOAFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Avg");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUserImportRewardViewDialog, LNELHJPOFHG);
	}
}
