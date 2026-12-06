using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EINGOIHFMKN : global::ONKMKGKDLOA<GFGPCGCIAND>
{
	[CompilerGenerated]
	private sealed class BLKHHGGOOLM
	{
		public Action callback;

		public TweenCallback _003C_003E9__0;

		public BLKHHGGOOLM()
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

		internal void IEKAOADGBJK()
		{
			callback?.Invoke();
		}
	}

	private const float KHKEODLELDA = 0.5f;

	private uint LNELHJPOFHG;

	private List<MGIJNOJKAHI> MODBLPNBFGM;

	private bool PJMJCOCCLEE;

	private Tweener CNPANDPECGB;

	private List<BLDKGJCOCHB> MOLLBAIAKEA = new List<BLDKGJCOCHB>();

	private Dictionary<uint, bool> KCGCJMFJIDK = new Dictionary<uint, bool>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Text ALECGJNLLNK;

	private GFButton CLGCPGOHAND;

	private ScrollRect ODDKEKFADEO;

	private RectTransform HMAJJMHLANH;

	private VerticalLayoutGroup EDMNABLELLF;

	private RectTransform OOMFNDCEKIO;

	private SuperGridScrollerController CMKMNMPAKDE;

	private AutoScrollFade DGCBHFJCAIB;

	private LoopGridView ALGAPJHFDDC;

	private void PNFICOAAOCJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		if (!KCGCJMFJIDK.ContainsKey(num))
		{
			return;
		}
		bool[] array = (bool[])IHIJNGMLPPK.NGKDJOAJPGD;
		if (array.Length >= 2)
		{
			bool flag = array[0];
			bool b = array[1];
			KCGCJMFJIDK.set_Item(num, flag);
			if (b && !flag)
			{
				BDELEGBBKJP(num);
			}
		}
	}

	public void BBAHFHJFANH()
	{
		if (MODBLPNBFGM == null)
		{
			return;
		}
		MODBLPNBFGM.Sort((MGIJNOJKAHI a, MGIJNOJKAHI b) =>
		{
			//IL_0003: Invalid comparison between F8 and I8
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_0042: Invalid comparison between I4 and Unknown
			//IL_0009: Invalid comparison between Unknown and I4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and F4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_0042: Invalid comparison between I4 and Unknown
			long num2 = default;
			if (4.0 > (double)num2)
			{
				if ((int)/*Error near IL_003f: Stack underflow*/ < 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (6 != (int)/*Error near IL_0040: ldarga 54 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = (sbyte)/*Error near IL_0008: Stack underflow*/;
			if ((int)/*Error near IL_000b: Stack underflow*/ < checked((int)/*Error near IL_0009: Stack underflow*/))
			{
				if (/*Error near IL_0040: Stack underflow*/ != /*Error near IL_0040: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ != /*Error near IL_0040: ldarga 54 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if ((float)/*Error near IL_0010: Stack underflow*/ <= (float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/))
			{
				if (/*Error near IL_0043: Stack underflow*/ <= /*Error near IL_0043: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001a: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0021: Stack underflow*/ > (/*Error near IL_001f: Stack underflow*/ ^ (sbyte)unchecked(/*Error near IL_001d: Stack underflow*/ + /*Error near IL_001d: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0025: Stack underflow*/ <= /*Error near IL_0025: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (6 != 37)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002f: Stack underflow*/ >= /*Error near IL_002f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_0032: Stack underflow*/ >= 8)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0036: Stack underflow*/ < checked((int)((byte[])/*Error near IL_0033: Stack underflow*/)[/*Error near IL_0033: Stack underflow*/]))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003b: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_003c: Stack underflow*/)[/*Error near IL_003c: Stack underflow*/] = (sbyte)/*Error near IL_003c: Stack underflow*/;
			if ((int)/*Error near IL_003f: Stack underflow*/ < checked((int)/*Error near IL_003d: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (6 != (int)/*Error near IL_0040: ldarga 54 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		foreach (BLDKGJCOCHB item in MOLLBAIAKEA)
		{
			uint num = item.CMHGEDJMCAC();
			MGIJNOJKAHI mGIJNOJKAHI = MODBLPNBFGM.get_Item((int)num);
			item.PKBKGFGNFBL(num, mGIJNOJKAHI, (uint AMBEGJFIDFJ) =>
			{
				BBAHFHJFANH();
				MBHCLBHCJLA(AMBEGJFIDFJ);
			}, NHMFPJEJNME(mGIJNOJKAHI.IHCHOJFOAAJ));
		}
	}

	private uint JGLFNEIKHEO()
	{
		return LKPKEOCIFAI.PMHGDGJBHCI.GetDataById(LNELHJPOFHG)?.DLFAELDIDAA ?? 0;
	}

	protected override void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
		OOBMAFNFHCM();
		IIOABMACGMK.KJKHOEOBEPE(IFBAPAGJAPD);
		if (IFBAPAGJAPD)
		{
			ODDKEKFADEO.verticalNormalizedPosition = 1f;
			OHFINPJHGHO();
		}
		else
		{
			CBNHIAGIGNK();
		}
	}

	private List<MGIJNOJKAHI> BBAIGINAABA()
	{
		List<MGIJNOJKAHI> list = new List<MGIJNOJKAHI>();
		uint num = JGLFNEIKHEO();
		foreach (uint item in LKPKEOCIFAI.KFJEFNGEJHB.GetDataById(num).BJHIGAPDGBP)
		{
			MGIJNOJKAHI dataById = LKPKEOCIFAI.FAPJEDJJJEP.GetDataById(item);
			if (dataById.CJLDGMOBGAM == 1)
			{
				list.Add(dataById);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void DDBEPECNOMF(uint AMBEGJFIDFJ)
	{
		BBAHFHJFANH();
		MBHCLBHCJLA(AMBEGJFIDFJ);
	}

	private bool NHMFPJEJNME(uint AMBEGJFIDFJ)
	{
		if (KCGCJMFJIDK.TryGetValue(AMBEGJFIDFJ, out var value))
		{
			return value;
		}
		return false;
	}

	public void EJMAFPADIFG(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
	}

	[CompilerGenerated]
	private void DLIEECIJGHC(uint AMBEGJFIDFJ)
	{
		BBAHFHJFANH();
		MBHCLBHCJLA(AMBEGJFIDFJ);
	}

	public void CBNHIAGIGNK()
	{
		foreach (uint item in KCGCJMFJIDK.Keys.ToList())
		{
			KCGCJMFJIDK.set_Item(item, true);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		HMAJJMHLANH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PhaseContainer");
		EDMNABLELLF = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mVerticalLayoutGroup_PhaseContainer");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		ALGAPJHFDDC = EBPOFLJGDIC.GMBACJEEACH<LoopGridView>("mLoopGridView_GrpList");
	}

	public void OHFINPJHGHO()
	{
		BBAHFHJFANH();
	}

	public void EKIFFOHJCLB()
	{
		if (PJMJCOCCLEE)
		{
			return;
		}
		PJMJCOCCLEE = true;
		EJMAFPADIFG();
		MODBLPNBFGM = BBAIGINAABA();
		uint num = 0u;
		foreach (MGIJNOJKAHI item in MODBLPNBFGM)
		{
			BLDKGJCOCHB bLDKGJCOCHB = new BLDKGJCOCHB(FAALMOIFKAC.GHHMGPGKEBD(), LNELHJPOFHG);
			KCGCJMFJIDK.set_Item(item.IHCHOJFOAAJ, true);
			bLDKGJCOCHB.PKBKGFGNFBL(num++, item, (uint AMBEGJFIDFJ) =>
			{
				BBAHFHJFANH();
				MBHCLBHCJLA(AMBEGJFIDFJ);
			}, NHMFPJEJNME(item.IHCHOJFOAAJ));
			MOLLBAIAKEA.Add(bLDKGJCOCHB);
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE < MODBLPNBFGM.Count)
		{
			(FDMMKGKDJHI.DMLAAAJAFLL as BLDKGJCOCHB)?.PKBKGFGNFBL((uint)JFDBEBMJNEE, MODBLPNBFGM.get_Item(JFDBEBMJNEE), (uint AMBEGJFIDFJ) =>
			{
				BBAHFHJFANH();
				MBHCLBHCJLA(AMBEGJFIDFJ);
			}, NHMFPJEJNME(MODBLPNBFGM.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ));
		}
	}

	protected override void IBFLLHDMMKE()
	{
		base.IBFLLHDMMKE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42022u, PNFICOAAOCJ);
		CNPANDPECGB?.Kill();
		foreach (BLDKGJCOCHB item in MOLLBAIAKEA)
		{
			item.MHEEICBDOEE();
		}
	}

	public EINGOIHFMKN(RectTransform IIHMKDNGOAA, uint BBADBPKMNDA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND).onClick = (GameObject o) =>
		{
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(260519);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(HOMJKCMHFCE.OEFJKLGKDEC(260520));
			stringBuilder.AppendLine();
			if (Singleton<IPEAKAMJFIH>.Instance.DOHBJNDAPME)
			{
				long num = Singleton<IPEAKAMJFIH>.Instance.GBLIKAILDAG();
				int num2 = Singleton<IPEAKAMJFIH>.Instance.GFDIEMNFLJJ();
				stringBuilder.AppendLine(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260523), num));
				stringBuilder.AppendLine(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260522), num2));
			}
			else
			{
				stringBuilder.AppendLine(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260523), IPEAKAMJFIH.CHHIIJMLDOD()));
				stringBuilder.AppendLine(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260522), IPEAKAMJFIH.CHHIIJMLDOD()));
			}
			string fCMKJABEDAA = stringBuilder.ToString();
			KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ mBHMHOMOJKJ = KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(fGEANDDHBBM, fCMKJABEDAA);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISakuraLotteryMessageBox, mBHMHOMOJKJ);
		};
		Singleton<MessageSystemEx>.Instance.AddListener(42022u, PNFICOAAOCJ);
	}

	[CompilerGenerated]
	private void INHLNMIKJAC(uint AMBEGJFIDFJ)
	{
		BBAHFHJFANH();
		MBHCLBHCJLA(AMBEGJFIDFJ);
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		BLDKGJCOCHB item = (BLDKGJCOCHB)(FJBGLHBOJJI.DMLAAAJAFLL = new BLDKGJCOCHB(FJBGLHBOJJI.HEBBAPGFALO, LNELHJPOFHG));
		MOLLBAIAKEA.Add(item);
	}

	public void FCIDLIGNAAA(uint AMBEGJFIDFJ, Action JJKNCOLEFOO = null)
	{
		BLKHHGGOOLM CS_0024_003C_003E8__locals2 = new BLKHHGGOOLM();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		if (MOLLBAIAKEA.Count == 0)
		{
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(HMAJJMHLANH);
		float num = 0f;
		float spacing = EDMNABLELLF.spacing;
		for (int i = 0; i < MOLLBAIAKEA.Count; i++)
		{
			BLDKGJCOCHB bLDKGJCOCHB = MOLLBAIAKEA.get_Item(i);
			if (!bLDKGJCOCHB.IFJABGMAMOB(AMBEGJFIDFJ))
			{
				num += bLDKGJCOCHB.IGPGPFPFPKL().rect.height + spacing;
				continue;
			}
			float num2 = bLDKGJCOCHB.OLPCJBFGPNI(AMBEGJFIDFJ);
			float height = HMAJJMHLANH.rect.height;
			float height2 = OOMFNDCEKIO.rect.height;
			float num3 = height - height2;
			if (!(num3 <= 0f))
			{
				num = Mathf.Min(Mathf.Abs(num + num2), num3);
				CNPANDPECGB?.Kill();
				CNPANDPECGB = HMAJJMHLANH.DOAnchorPos(new Vector2(HMAJJMHLANH.anchoredPosition.x, num), 0.5f).OnComplete(() =>
				{
					CS_0024_003C_003E8__locals2.callback?.Invoke();
				});
			}
			break;
		}
	}

	private void BDELEGBBKJP(uint AMBEGJFIDFJ)
	{
		FCIDLIGNAAA(AMBEGJFIDFJ);
	}

	public void MBHCLBHCJLA(uint AMBEGJFIDFJ)
	{
		foreach (BLDKGJCOCHB item in MOLLBAIAKEA)
		{
			if (item.IFJABGMAMOB(AMBEGJFIDFJ))
			{
				item.CLABKPOANCK(AMBEGJFIDFJ);
				break;
			}
		}
	}

	public override void OOBMAFNFHCM()
	{
		EKIFFOHJCLB();
		BBAHFHJFANH();
		string text = HOMJKCMHFCE.OEFJKLGKDEC(260512);
		if (Singleton<IPEAKAMJFIH>.Instance.DOHBJNDAPME)
		{
			int num = Singleton<IPEAKAMJFIH>.Instance.GJKBMNKADOB();
			ALECGJNLLNK.text = $"{text} {num}";
		}
		else
		{
			ALECGJNLLNK.text = text + " " + IPEAKAMJFIH.CHHIIJMLDOD();
		}
	}
}
