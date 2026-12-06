using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEFACLCAPJA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OJDHJGLMAOB
	{
		public uint BBADBPKMNDA;

		public List<EOICOPLMKAL> KHCIOABMCFN;

		public uint HJIEKEMOAPE;

		public Action FFEFOLFDGBN;

		public Action GIGPFOJDCLM;

		public OJDHJGLMAOB()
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

	[CompilerGenerated]
	private sealed class OMFEJFDLNEF
	{
		public HashSet<uint> gunIdSet;

		public DEFACLCAPJA _003C_003E4__this;

		public OMFEJFDLNEF()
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

		internal void KEBIEMPKDCL(int ret)
		{
			if (ret == -1000001)
			{
				Singleton<EFEPLNMFCBB>.Instance.DDFPHIHBBLJ(gunIdSet);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(597075));
				_003C_003E4__this.FFEFOLFDGBN?.Invoke();
				_003C_003E4__this.OBBAHOMKLNP();
			}
		}
	}

	private uint BBADBPKMNDA;

	private List<EOICOPLMKAL> KHCIOABMCFN;

	private uint HJIEKEMOAPE;

	private Action FFEFOLFDGBN;

	private Action GIGPFOJDCLM;

	private List<PJNPACGBAKN> IAOKGBOPDJI = new List<PJNPACGBAKN>();

	private bool KLEMKELAGJD;

	private List<PMFDKBNEPMJ> NJLFDEFJCHJ = new List<PMFDKBNEPMJ>();

	private bool FLLBBIHJCJE;

	private AJKNCHEJGEA EFAIGMCHBIF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HEHCDNHGMAD;

	private ScrollListChild BLOFFJJCCGM;

	private Button EKLHLCICAGO;

	private Button HLBCLDBCECP;

	private Button GDAFPBPJKPG;

	private Text ALECGJNLLNK;

	private RectTransform ACBFPKDJDFN;

	private ScrollListChild FAALMOIFKAC;

	private Button BPHMLOGBGNI;

	private Text LDIMAGLOLCN;

	private Image GCLAMIDCKEG;

	public DEFACLCAPJA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is OJDHJGLMAOB oJDHJGLMAOB)
		{
			BBADBPKMNDA = oJDHJGLMAOB.BBADBPKMNDA;
			KHCIOABMCFN = oJDHJGLMAOB.KHCIOABMCFN;
			HJIEKEMOAPE = oJDHJGLMAOB.HJIEKEMOAPE;
			FFEFOLFDGBN = oJDHJGLMAOB.FFEFOLFDGBN;
			GIGPFOJDCLM = oJDHJGLMAOB.GIGPFOJDCLM;
		}
	}

	private void FNDPOPNPFMI(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (PJNPACGBAKN item in IAOKGBOPDJI)
		{
			item?.MHEEICBDOEE();
		}
		IAOKGBOPDJI.Clear();
		foreach (PMFDKBNEPMJ item2 in NJLFDEFJCHJ)
		{
			item2?.MHEEICBDOEE();
		}
		NJLFDEFJCHJ.Clear();
		EFAIGMCHBIF?.OFCHJEBIIKP();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42052u, PMGGCCDFGJA);
	}

	private void DBAJCGGFNIK()
	{
		foreach (PJNPACGBAKN item in IAOKGBOPDJI)
		{
			item?.MHEEICBDOEE();
		}
		IAOKGBOPDJI.Clear();
		foreach (EOICOPLMKAL item2 in KHCIOABMCFN)
		{
			PJNPACGBAKN pJNPACGBAKN = new PJNPACGBAKN(BLOFFJJCCGM.GHHMGPGKEBD());
			pJNPACGBAKN.NIGNJNAMHBK(item2);
			IAOKGBOPDJI.Add(pJNPACGBAKN);
		}
	}

	[CompilerGenerated]
	private void PPGAJHAIELA(GameObject BPHHALPPCME)
	{
		GIGPFOJDCLM?.Invoke();
		OBBAHOMKLNP();
	}

	private void DLOFEACKEEJ()
	{
		FLLBBIHJCJE = false;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject BPHHALPPCME) =>
		{
			OMFEJFDLNEF CS_0024_003C_003E8__locals10 = new OMFEJFDLNEF();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			if (FLLBBIHJCJE)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597120));
				OBBAHOMKLNP();
			}
			else
			{
				CS_0024_003C_003E8__locals10.gunIdSet = new HashSet<uint>();
				foreach (EOICOPLMKAL item2 in KHCIOABMCFN)
				{
					if (item2 != null)
					{
						uint item = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK((uint)item2.ABJMLBBDLJF);
						if (!CS_0024_003C_003E8__locals10.gunIdSet.Contains(item))
						{
							CS_0024_003C_003E8__locals10.gunIdSet.Add(item);
						}
					}
				}
				bool flag = true;
				foreach (uint item3 in CS_0024_003C_003E8__locals10.gunIdSet)
				{
					if (Singleton<EFEPLNMFCBB>.Instance.EGGPPHPGBEE(item3))
					{
						LoggerHelper.Info($"[EndlessTower] 人形id:{item3} 正在请求中！接口请求未发送");
						flag = false;
						break;
					}
				}
				if (flag)
				{
					Singleton<EFEPLNMFCBB>.Instance.MGGJMCCDJFH(CS_0024_003C_003E8__locals10.gunIdSet);
					Singleton<EFEPLNMFCBB>.Instance.GNJGFEABDLN(BBADBPKMNDA, CS_0024_003C_003E8__locals10.gunIdSet, (int ret) =>
					{
						if (ret == -1000001)
						{
							Singleton<EFEPLNMFCBB>.Instance.DDFPHIHBBLJ(CS_0024_003C_003E8__locals10.gunIdSet);
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(597075));
							CS_0024_003C_003E8__locals10._003C_003E4__this.FFEFOLFDGBN?.Invoke();
							CS_0024_003C_003E8__locals10._003C_003E4__this.OBBAHOMKLNP();
						}
					});
				}
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(BPHMLOGBGNI).onClick = ONDGNIFBBPK;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject BPHHALPPCME) =>
		{
			GIGPFOJDCLM?.Invoke();
			OBBAHOMKLNP();
		};
	}

	private void CALFKFGPOJI()
	{
		GCLAMIDCKEG.EJIOKCJNFOL(HJIEKEMOAPE != 0);
		LDIMAGLOLCN.EJIOKCJNFOL(HJIEKEMOAPE != 0);
		ALECGJNLLNK.text = ((HJIEKEMOAPE != 0) ? HJIEKEMOAPE.ToString() : HOMJKCMHFCE.OEFJKLGKDEC(597123));
		HEHCDNHGMAD.text = HOMJKCMHFCE.OEFJKLGKDEC(597070);
	}

	private void PMGGCCDFGJA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FLLBBIHJCJE = true;
	}

	private void ALENJHLFKGK()
	{
		KLEMKELAGJD = false;
		ACBFPKDJDFN.EJIOKCJNFOL(JMIBAFKJDJF: false);
		foreach (PMFDKBNEPMJ item in NJLFDEFJCHJ)
		{
			item?.MHEEICBDOEE();
		}
		NJLFDEFJCHJ.Clear();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		for (int i = 1; i <= dataById2.DHAMAEPBMCP; i++)
		{
			DKJDDJAKLLF dataById3 = LKPKEOCIFAI.EECCMNLIOJH.GetDataById(i);
			if (dataById3 != null && dataById3.FDGIKCFGPLB.OMLJOLDNBOE.Count != 0)
			{
				PMFDKBNEPMJ pMFDKBNEPMJ = new PMFDKBNEPMJ(FAALMOIFKAC.GHHMGPGKEBD());
				NJLFDEFJCHJ.Add(pMFDKBNEPMJ);
				pMFDKBNEPMJ.PKBKGFGNFBL((uint)i, dataById3.FDGIKCFGPLB.DNKINNAGKKE[0]);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void KMFEOOLKCKE(GameObject BPHHALPPCME)
	{
		OMFEJFDLNEF CS_0024_003C_003E8__locals10 = new OMFEJFDLNEF();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (FLLBBIHJCJE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597120));
			OBBAHOMKLNP();
			return;
		}
		CS_0024_003C_003E8__locals10.gunIdSet = new HashSet<uint>();
		foreach (EOICOPLMKAL item2 in KHCIOABMCFN)
		{
			if (item2 != null)
			{
				uint item = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK((uint)item2.ABJMLBBDLJF);
				if (!CS_0024_003C_003E8__locals10.gunIdSet.Contains(item))
				{
					CS_0024_003C_003E8__locals10.gunIdSet.Add(item);
				}
			}
		}
		bool flag = true;
		foreach (uint item3 in CS_0024_003C_003E8__locals10.gunIdSet)
		{
			if (Singleton<EFEPLNMFCBB>.Instance.EGGPPHPGBEE(item3))
			{
				LoggerHelper.Info($"[EndlessTower] 人形id:{item3} 正在请求中！接口请求未发送");
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		Singleton<EFEPLNMFCBB>.Instance.MGGJMCCDJFH(CS_0024_003C_003E8__locals10.gunIdSet);
		Singleton<EFEPLNMFCBB>.Instance.GNJGFEABDLN(BBADBPKMNDA, CS_0024_003C_003E8__locals10.gunIdSet, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<EFEPLNMFCBB>.Instance.DDFPHIHBBLJ(CS_0024_003C_003E8__locals10.gunIdSet);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(597075));
				CS_0024_003C_003E8__locals10._003C_003E4__this.FFEFOLFDGBN?.Invoke();
				CS_0024_003C_003E8__locals10._003C_003E4__this.OBBAHOMKLNP();
			}
		});
	}

	[CompilerGenerated]
	private void JMOHIJJJFCC(GameObject BPHHALPPCME)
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

	private void ONDGNIFBBPK(GameObject BPHHALPPCME)
	{
		KLEMKELAGJD = !KLEMKELAGJD;
		ACBFPKDJDFN.EJIOKCJNFOL(KLEMKELAGJD);
		if (!KLEMKELAGJD)
		{
			return;
		}
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPNAMLNEDMJ) =>
		{
			VerticalLayoutGroup component = FAALMOIFKAC.transform.GetComponent<VerticalLayoutGroup>();
			if (!(component == null))
			{
				float num = 0f;
				{
					IEnumerator enumerator = component.transform.GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							num = ((RectTransform)enumerator.Current).rect.height;
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				if (num != 0f)
				{
					HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
					if (hMGNKIMGGFL != null && hMGNKIMGGFL.PHLDJPJEFPJ != null)
					{
						uint num2 = hMGNKIMGGFL.PHLDJPJEFPJ.DNOKAONNHLI;
						float y = (component.spacing + num) * (float)num2;
						RectTransform component2 = FAALMOIFKAC.transform.GetComponent<RectTransform>();
						Vector2 anchoredPosition = component2.anchoredPosition;
						anchoredPosition.y = y;
						component2.anchoredPosition = anchoredPosition;
						for (int i = 0; i < NJLFDEFJCHJ.Count; i++)
						{
							NJLFDEFJCHJ.get_Item(i)?.JFHNEMIAJJC(num2 == i);
						}
					}
				}
			}
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	[CompilerGenerated]
	private void OPPGMJCKFDN(object BPNAMLNEDMJ)
	{
		VerticalLayoutGroup component = FAALMOIFKAC.transform.GetComponent<VerticalLayoutGroup>();
		if (component == null)
		{
			return;
		}
		float num = 0f;
		IEnumerator enumerator = component.transform.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				num = ((RectTransform)enumerator.Current).rect.height;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (num == 0f)
		{
			return;
		}
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL != null && hMGNKIMGGFL.PHLDJPJEFPJ != null)
		{
			uint num2 = hMGNKIMGGFL.PHLDJPJEFPJ.DNOKAONNHLI;
			float y = (component.spacing + num) * (float)num2;
			RectTransform component2 = FAALMOIFKAC.transform.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component2.anchoredPosition;
			anchoredPosition.y = y;
			component2.anchoredPosition = anchoredPosition;
			for (int i = 0; i < NJLFDEFJCHJ.Count; i++)
			{
				NJLFDEFJCHJ.get_Item(i)?.JFHNEMIAJJC(num2 == i);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CALFKFGPOJI();
		DLOFEACKEEJ();
		DBAJCGGFNIK();
		ALENJHLFKGK();
		Singleton<MessageSystemEx>.Instance.AddListener(42052u, PMGGCCDFGJA);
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HEHCDNHGMAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectTip");
		BLOFFJJCCGM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_BoxContent");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ACBFPKDJDFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostTips");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BPHMLOGBGNI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnDetails");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}
}
