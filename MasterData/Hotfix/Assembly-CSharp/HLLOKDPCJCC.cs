using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLLOKDPCJCC : LAFHHMMEIFI
{
	private struct PDOBFGFKDKE
	{
		public Text ECKBBCJGDMI;

		public long DNKNKPIAHHK;
	}

	[CompilerGenerated]
	private sealed class PPGMKHCNCDG
	{
		public HLLOKDPCJCC _003C_003E4__this;

		public uint i;

		public Animation aniReceive;

		public int index;

		public Action _003C_003E9__2;

		public Action<object> _003C_003E9__3;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void EMKHBPJKBOK()
		{
			if (!(_003C_003E4__this.IIOABMACGMK == null))
			{
				aniReceive.Play();
			}
		}

		public PPGMKHCNCDG()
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

		internal void KMHDNAIIAMP(int code)
		{
			if (code != -1000001)
			{
				return;
			}
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				if (!(_003C_003E4__this.IIOABMACGMK == null))
				{
					aniReceive.Play();
				}
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			if (_003C_003E4__this.DAGAGEBEPCF != null)
			{
				_003C_003E4__this.DAGAGEBEPCF.OFCHJEBIIKP();
				_003C_003E4__this.DAGAGEBEPCF = null;
			}
			_003C_003E4__this.DAGAGEBEPCF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object n) =>
			{
				_003C_003E4__this.GKHIABNLNHG(index);
			});
		}

		internal void DLOLNMHNOLD(GameObject o)
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(101u, MDNIILLFDAD: false, 0L);
			uint num2 = PLNOKHGIEKN.DHHGAJOIBII(101u);
			uint num3 = Singleton<IELGJANLMHK>.Instance.LMHFIMKPCFA(_003C_003E4__this.FNGJOOCFPDL, i);
			if (num2 - num < num3)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(207));
				return;
			}
			Singleton<IELGJANLMHK>.Instance.GGIFMHLAMII(i, (int code) =>
			{
				if (code == -1000001)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
					{
						if (!(_003C_003E4__this.IIOABMACGMK == null))
						{
							aniReceive.Play();
						}
					});
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
					if (_003C_003E4__this.DAGAGEBEPCF != null)
					{
						_003C_003E4__this.DAGAGEBEPCF.OFCHJEBIIKP();
						_003C_003E4__this.DAGAGEBEPCF = null;
					}
					_003C_003E4__this.DAGAGEBEPCF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object n) =>
					{
						_003C_003E4__this.GKHIABNLNHG(index);
					});
				}
			});
		}

		internal void OKOMPJDGHGE(object n)
		{
			_003C_003E4__this.GKHIABNLNHG(index);
		}
	}

	private Dictionary<int, Transform> FEDBDKKLNEB = new Dictionary<int, Transform>();

	private ScrollListChild[] IKMBNBKNGJM = new ScrollListChild[2];

	private Dictionary<int, PDOBFGFKDKE> NPDMMFGDOCF = new Dictionary<int, PDOBFGFKDKE>();

	private ELFHGMIKNKC ONLFHIEELIE;

	private ELFHGMIKNKC OPGNFJILAEI;

	private AJKNCHEJGEA LDOCLHFANED;

	private AJKNCHEJGEA DAGAGEBEPCF;

	private const int FDLONCPJKKI = 101;

	private const int KOCEOOHCNOF = 170001;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild BDKDAMEGDOI;

	private ScrollListChild HANHFNHABLN;

	private Text JLANDIPLNBF;

	public HLLOKDPCJCC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		foreach (KeyValuePair<int, Transform> item in FEDBDKKLNEB)
		{
			UnityEngine.Object.Destroy(item.Value.gameObject);
		}
		FEDBDKKLNEB.Clear();
		if (LDOCLHFANED != null)
		{
			LDOCLHFANED.OFCHJEBIIKP();
			LDOCLHFANED = null;
		}
		if (ONLFHIEELIE != null)
		{
			ONLFHIEELIE.OFCHJEBIIKP();
			ONLFHIEELIE = null;
		}
		if (OPGNFJILAEI != null)
		{
			OPGNFJILAEI.OFCHJEBIIKP();
			OPGNFJILAEI = null;
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.transform.parent.gameObject.SetActive(dataById.HBMLFNDPLMN != 1);
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		IKMBNBKNGJM = new ScrollListChild[2] { BDKDAMEGDOI, HANHFNHABLN };
		if (FEDBDKKLNEB.Count != 0)
		{
			return;
		}
		if (ONLFHIEELIE != null)
		{
			ONLFHIEELIE.OFCHJEBIIKP();
			ONLFHIEELIE = null;
		}
		if (OPGNFJILAEI != null)
		{
			OPGNFJILAEI.OFCHJEBIIKP();
			OPGNFJILAEI = null;
		}
		ONLFHIEELIE = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(10, (object BPHHALPPCME) =>
		{
			GKEBJICLJMC(0);
		});
		OPGNFJILAEI = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(13, (object BPHHALPPCME) =>
		{
			GKEBJICLJMC(1);
			if (LDOCLHFANED != null)
			{
				LDOCLHFANED.OFCHJEBIIKP();
				LDOCLHFANED = null;
			}
			NDLKBPFGHHA();
			LDOCLHFANED = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object DGFEBFLBECB) =>
			{
				NDLKBPFGHHA();
			}, null, -1);
		});
	}

	[CompilerGenerated]
	private void LLNAPEKOFMM(object DGFEBFLBECB)
	{
		NDLKBPFGHHA();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KeyValuePair<int, Transform> item in FEDBDKKLNEB)
		{
			UnityEngine.Object.Destroy(item.Value.gameObject);
		}
		FEDBDKKLNEB.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		BDKDAMEGDOI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Stamina1");
		HANHFNHABLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Stamina2");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void FNLEEGNGIMN(object BPHHALPPCME)
	{
		GKEBJICLJMC(1);
		if (LDOCLHFANED != null)
		{
			LDOCLHFANED.OFCHJEBIIKP();
			LDOCLHFANED = null;
		}
		NDLKBPFGHHA();
		LDOCLHFANED = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object DGFEBFLBECB) =>
		{
			NDLKBPFGHHA();
		}, null, -1);
	}

	[CompilerGenerated]
	private void DNHGHIJJHOL(object BPHHALPPCME)
	{
		GKEBJICLJMC(0);
	}

	public void MHEEICBDOEE()
	{
	}

	private void GKEBJICLJMC(int JFDBEBMJNEE)
	{
		Transform value = IKMBNBKNGJM[JFDBEBMJNEE].GHHMGPGKEBD();
		if (FEDBDKKLNEB.ContainsKey(JFDBEBMJNEE))
		{
			FEDBDKKLNEB.set_Item(JFDBEBMJNEE, value);
		}
		else
		{
			FEDBDKKLNEB.Add(JFDBEBMJNEE, value);
		}
		GKHIABNLNHG(JFDBEBMJNEE);
	}

	private void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		PPGMKHCNCDG CS_0024_003C_003E8__locals24 = new PPGMKHCNCDG();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.index = JFDBEBMJNEE;
		if (!FEDBDKKLNEB.TryGetValue(CS_0024_003C_003E8__locals24.index, out var value))
		{
			return;
		}
		Transform transform = value.Find("Btn_Item/ImgNormal");
		Transform transform2 = value.Find("Btn_Item/ImgCan");
		Transform transform3 = value.Find("Btn_Item/Trans_Mask");
		Transform transform4 = value.Find("Btn_Item/Trans_Received");
		CS_0024_003C_003E8__locals24.aniReceive = value.Find("Btn_Item/Trans_Received").GetComponent<Animation>();
		Text component = value.Find("GrpState/Trans_LeftTime").GetComponent<Text>();
		Text component2 = value.Find("GrpState/Trans_Received").GetComponent<Text>();
		GFButton component3 = value.Find("GrpState/BtnReceive/Btn_Receive").GetComponent<GFButton>();
		Text component4 = value.Find("GrpTimeTip/Text_TimeTip").GetComponent<Text>();
		Text component5 = value.Find("Btn_Item/GrpNum/Text_Num").GetComponent<Text>();
		Transform transform5 = value.Find("Btn_Item");
		CS_0024_003C_003E8__locals24.i = (uint)(CS_0024_003C_003E8__locals24.index + 1);
		bool flag = Singleton<IELGJANLMHK>.Instance.KNOPNGPJEJN(CS_0024_003C_003E8__locals24.i);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = Singleton<IELGJANLMHK>.Instance.JHDIGHNHOFE(CS_0024_003C_003E8__locals24.i);
		MHCKECCEIAH.DCCGIKDBLPO(component3).onClick = (GameObject o) =>
		{
			int num3 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(101u, MDNIILLFDAD: false, 0L);
			uint num4 = PLNOKHGIEKN.DHHGAJOIBII(101u);
			uint num5 = Singleton<IELGJANLMHK>.Instance.LMHFIMKPCFA(CS_0024_003C_003E8__locals24._003C_003E4__this.FNGJOOCFPDL, CS_0024_003C_003E8__locals24.i);
			if (num4 - num3 < num5)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(207));
			}
			else
			{
				Singleton<IELGJANLMHK>.Instance.GGIFMHLAMII(CS_0024_003C_003E8__locals24.i, (int code) =>
				{
					if (code == -1000001)
					{
						PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
						{
							if (!(CS_0024_003C_003E8__locals24._003C_003E4__this.IIOABMACGMK == null))
							{
								CS_0024_003C_003E8__locals24.aniReceive.Play();
							}
						});
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
						if (CS_0024_003C_003E8__locals24._003C_003E4__this.DAGAGEBEPCF != null)
						{
							CS_0024_003C_003E8__locals24._003C_003E4__this.DAGAGEBEPCF.OFCHJEBIIKP();
							CS_0024_003C_003E8__locals24._003C_003E4__this.DAGAGEBEPCF = null;
						}
						CS_0024_003C_003E8__locals24._003C_003E4__this.DAGAGEBEPCF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object n) =>
						{
							CS_0024_003C_003E8__locals24._003C_003E4__this.GKHIABNLNHG(CS_0024_003C_003E8__locals24.index);
						});
					}
				});
			}
		};
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(101L);
		int iNBEPFFJIJG = 0;
		if (oIJFLKHENML != null)
		{
			iNBEPFFJIJG = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(oIJFLKHENML.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L);
		}
		bool fHLACNJDNDM = true;
		bool nIIFDJDJMNP = oIJFLKHENML != null && oIJFLKHENML.FJOHFBDLKDH.Count == 3 && oIJFLKHENML.FJOHFBDLKDH[1] > 0;
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform5.gameObject, oIJFLKHENML, iNBEPFFJIJG, fHLACNJDNDM, nIIFDJDJMNP, 0uL, null, null, FGIKNNIFKND: false, IDLJBCFKIDJ: true);
		component4.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260166, Singleton<IELGJANLMHK>.Instance.KHLOELAKKNE(FNGJOOCFPDL, CS_0024_003C_003E8__locals24.i)));
		component5.text = Singleton<IELGJANLMHK>.Instance.LMHFIMKPCFA(FNGJOOCFPDL, CS_0024_003C_003E8__locals24.i).ToString();
		transform.gameObject.SetActive(value: false);
		transform2.gameObject.SetActive(value: false);
		transform3.gameObject.SetActive(value: false);
		transform4.gameObject.SetActive(value: false);
		component.gameObject.SetActive(value: false);
		component2.gameObject.SetActive(value: false);
		component3.transform.parent.gameObject.SetActive(value: false);
		if (num < num2)
		{
			if (NPDMMFGDOCF.ContainsKey(CS_0024_003C_003E8__locals24.index))
			{
				NPDMMFGDOCF.set_Item(CS_0024_003C_003E8__locals24.index, new PDOBFGFKDKE
				{
					ECKBBCJGDMI = component,
					DNKNKPIAHHK = num2
				});
			}
			else
			{
				NPDMMFGDOCF.Add(CS_0024_003C_003E8__locals24.index, new PDOBFGFKDKE
				{
					ECKBBCJGDMI = component,
					DNKNKPIAHHK = num2
				});
			}
			transform.gameObject.SetActive(value: true);
			transform3.gameObject.SetActive(value: true);
			component.gameObject.SetActive(value: true);
		}
		else if (flag)
		{
			transform4.gameObject.SetActive(value: true);
			component2.gameObject.SetActive(value: true);
			transform3.gameObject.SetActive(value: true);
			transform.gameObject.SetActive(value: true);
		}
		else
		{
			transform2.gameObject.SetActive(value: true);
			component3.transform.parent.gameObject.SetActive(value: true);
		}
	}

	private void NDLKBPFGHHA()
	{
		foreach (KeyValuePair<int, PDOBFGFKDKE> item in NPDMMFGDOCF)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long dNKNKPIAHHK = item.Value.DNKNKPIAHHK;
			if (num > dNKNKPIAHHK)
			{
				GKHIABNLNHG(item.Key);
			}
			else
			{
				item.Value.ECKBBCJGDMI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260164), NJLJGIPKOMP.JAHIEIOIAOO(dNKNKPIAHHK));
			}
		}
	}
}
