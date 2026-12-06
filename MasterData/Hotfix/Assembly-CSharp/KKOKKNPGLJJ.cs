using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKOKKNPGLJJ : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class PJOCNMMMKHJ
	{
		public LIMGFPGJJEF.AILIODMPLIF param;

		public PJOCNMMMKHJ()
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

		internal void DOACMCHNNFC(int ret)
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStorePanel, param);
			}
		}
	}

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private IONLBPFBHCB ECNFCOOPEAB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		ECNFCOOPEAB = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = ECNFCOOPEAB.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = ECNFCOOPEAB.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		foreach (MJHJCPICCOD item in JHDGFPINPLC)
		{
			item.MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		foreach (uint iHCHOJFOAAJ in array)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		Transform transform = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint");
		if (transform != null)
		{
			transform.gameObject.KLCJCELOAKB(Singleton<JALCBCMCHPM>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0);
		}
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			PJOCNMMMKHJ CS_0024_003C_003E8__locals3 = new PJOCNMMMKHJ();
			CS_0024_003C_003E8__locals3.param = new LIMGFPGJJEF.AILIODMPLIF(ECNFCOOPEAB);
			if (ECNFCOOPEAB.DPNEGCDHJHI < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
			{
				PDOCNHDPILG.LMNJKPJOPIG(260044);
			}
			else if (Singleton<JALCBCMCHPM>.Instance.PBOAIIHLMIN == null)
			{
				Singleton<JALCBCMCHPM>.Instance.MEKHKHGCLDC((int ret) =>
				{
					if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStorePanel, CS_0024_003C_003E8__locals3.param);
					}
				});
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStorePanel, CS_0024_003C_003E8__locals3.param);
			}
		};
	}

	public KKOKKNPGLJJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void GPPCFGEOPPG(GameObject BPHHALPPCME)
	{
		PJOCNMMMKHJ CS_0024_003C_003E8__locals3 = new PJOCNMMMKHJ();
		CS_0024_003C_003E8__locals3.param = new LIMGFPGJJEF.AILIODMPLIF(ECNFCOOPEAB);
		if (ECNFCOOPEAB.DPNEGCDHJHI < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			PDOCNHDPILG.LMNJKPJOPIG(260044);
		}
		else if (Singleton<JALCBCMCHPM>.Instance.PBOAIIHLMIN == null)
		{
			Singleton<JALCBCMCHPM>.Instance.MEKHKHGCLDC((int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStorePanel, CS_0024_003C_003E8__locals3.param);
				}
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStorePanel, CS_0024_003C_003E8__locals3.param);
		}
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}
}
