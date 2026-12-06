using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJNEPCKIAFC : LAFHHMMEIFI
{
	private Transform NHDDIOPHEOB;

	private Transform HKJFFBOLFLI;

	private AJKNCHEJGEA FJDOPBCEMOH;

	private bool NKHFFHGNOHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Button CDMHCAJBMCM;

	private Button EDMLKGIADFK;

	private Button GFANLAKOCJD;

	private UICountdown IEDAMBOBOGE;

	private Text ALECGJNLLNK;

	private Image BCFJFCFJDNP;

	public void CBGJEAMDAKB()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISakuraLotteryMainPanel, new GFGPCGCIAND.IGHLHNANOEM
		{
			HADLJHNHFNC = FNGJOOCFPDL
		});
	}

	public unsafe void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(CDMHCAJBMCM).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I4
			if (/*Error near IL_0004: Stack underflow*/ == checked(/*Error near IL_0002: Stack underflow*/ * 7))
			{
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
				{
					if (/*Error near IL_003c: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
				if ((int)/*Error near IL_000b: Stack underflow*/ >= (int)(*(ushort*)(int)(*(ushort*)(int)(*(uint*)(nint)/*Error near IL_0007: Stack underflow*/))))
				{
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
				if (uint.MaxValue <= 2u)
				{
					/*Error near IL_000f: Stack underflow*/;
					/*Error near IL_0010: ldloca 51 (out-of-bounds)*/;
					_ = 2;
					/*Error near IL_0013: Invalid metadata token for ldtoken instruction.*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7f;
				/*Error near IL_0026: Unknown opcode: 0xAF*/;
			}
			/*Error near IL_0037: Unknown opcode: 0x77*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(EDMLKGIADFK).onClick = (GameObject o) =>
		{
			//IL_0008: Invalid comparison between Unknown and I4
			sbyte b = (sbyte)3;
			if ((int)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ != b)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		};
		EDMLKGIADFK.transform.Find("mTrans_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: true);
		HKJFFBOLFLI = EDMLKGIADFK.transform.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ButtonEventTriggerListener.GMBACJEEACH(GFANLAKOCJD).onClick = (GameObject BPHHALPPCME) =>
		{
			CBGJEAMDAKB();
		};
		GFANLAKOCJD.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: true);
		NHDDIOPHEOB = GFANLAKOCJD.transform.GetComponent<LuaBindingNew>().GMBACJEEACH<ScrollListChild>("mScrollItem_RedPoint").GHHMGPGKEBD();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	[CompilerGenerated]
	private void LHFEIOAFCHI(object BPHHALPPCME)
	{
		ELGLELLDFOG();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		OOBMAFNFHCM();
		ELGLELLDFOG();
	}

	private void DKGLGKBNCFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = 4;
		/*Error near IL_0001: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public KJNEPCKIAFC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LPGHBBNLIFA();
	}

	private void ELGLELLDFOG()
	{
		if (NKHFFHGNOHA)
		{
			MMIIHANAGME();
			return;
		}
		Singleton<IPEAKAMJFIH>.Instance.FCJANODCMOJ();
		MMIIHANAGME();
		FJDOPBCEMOH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, (object BPHHALPPCME) =>
		{
			ELGLELLDFOG();
		});
	}

	public void OOBMAFNFHCM(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		Sprite sprite = AGPIDGHIFOH();
		if ((bool)sprite)
		{
			BCFJFCFJDNP.sprite = sprite;
		}
		JLANDIPLNBF.text = dataById?.CKDEHPPKOEB?.EFBNCCHMFCE ?? "";
		ALECGJNLLNK.text = (Singleton<IPEAKAMJFIH>.Instance.DOHBJNDAPME ? Singleton<IPEAKAMJFIH>.Instance.GBLIKAILDAG().ToString() : IPEAKAMJFIH.CHHIIJMLDOD());
		IEDAMBOBOGE.GMBABDPHHIL(DFENLGALDEA);
		JMIMJLGFKGJ();
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.GPNEDNDNELJ == 42020)
		{
			NKHFFHGNOHA = true;
			MMIIHANAGME();
		}
	}

	public void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(42020u, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42021u, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, DKGLGKBNCFF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info");
		EDMLKGIADFK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GoLottery");
		GFANLAKOCJD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GoMainPanel");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BCFJFCFJDNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Title");
	}

	private Sprite AGPIDGHIFOH()
	{
		string text = LanguageDataManager.Instance.DOBKABMOGAG(GameRoot.Instance.LanguageType);
		return APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Activity/Lottery/Img_SakuraLotteryItem_Title_" + text + ".png");
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		MMIIHANAGME();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MMIIHANAGME();
		ALFCODKNEDA();
		if (NHDDIOPHEOB != null)
		{
			Object.Destroy(NHDDIOPHEOB);
		}
	}

	private void MMIIHANAGME()
	{
		FJDOPBCEMOH?.OFCHJEBIIKP();
		FJDOPBCEMOH = null;
	}

	public void JMIMJLGFKGJ()
	{
		HKJFFBOLFLI.KJKHOEOBEPE(Singleton<IPEAKAMJFIH>.Instance.GOGEODBKPGJ(FNGJOOCFPDL));
		NHDDIOPHEOB.KJKHOEOBEPE(Singleton<IPEAKAMJFIH>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0);
	}

	[CompilerGenerated]
	private unsafe void GOKKHMCPHLF(GameObject BPHHALPPCME)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0004: Stack underflow*/ == checked(/*Error near IL_0002: Stack underflow*/ * 7))
		{
			if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
			{
				if ((int)/*Error near IL_000b: Stack underflow*/ < (int)(*(ushort*)(int)(*(ushort*)(int)(*(uint*)(nint)/*Error near IL_0007: Stack underflow*/))))
				{
					if (uint.MaxValue <= 2u)
					{
						/*Error near IL_000f: Stack underflow*/;
						/*Error near IL_0010: ldloca 51 (out-of-bounds)*/;
						_ = 2;
						/*Error near IL_0013: Invalid metadata token for ldtoken instruction.*/;
					}
					if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 7f;
					/*Error near IL_0026: Unknown opcode: 0xAF*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_003c: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		/*Error near IL_0037: Unknown opcode: 0x77*/;
	}

	public void LPGHBBNLIFA()
	{
		PCPANOLKFGF();
		HJOMJBKODMC();
		ELGLELLDFOG();
	}

	[CompilerGenerated]
	private void OOHPCPNFMCP(GameObject BPHHALPPCME)
	{
		CBGJEAMDAKB();
	}

	public void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(42020u, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(42021u, OOBMAFNFHCM);
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, DKGLGKBNCFF);
	}
}
