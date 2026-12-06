using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DINLJECOCKE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public MLOBFBNHHHG NMFNCAJDPAA;

	private uint KKNKCAKIKIE;

	private int HPCAGNMEBLB;

	private RepeatedField<uint> BMPAGFIFFDE;

	private MIDFACGIAKO OOKFGAFBANN;

	private Dictionary<uint, int> OJHODPDLBKN = new Dictionary<uint, int>();

	private List<uint> FMDLIACGMML = new List<uint>();

	private List<EMMKNCIIMGO> LDOJCMJOCIK = new List<EMMKNCIIMGO>();

	private List<PBBNEEABGOF> OJDIDBJMBDA = new List<PBBNEEABGOF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private ScrollListChild FAHNHJHIINI;

	private Button GFKJCDIECBK;

	private RectTransform EOHECAADGAN;

	private ScrollListChild OLJBLAHIKPN;

	private ScrollListChild FMMEOBBJLJB;

	private ScrollListChild LCFPOKEAPKI;

	[CompilerGenerated]
	private void GLFOCPFHIGE(object BPHHALPPCME)
	{
		FFLGILPNPDG();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void LABKCNMMEEK(GameObject PJIBLJBPEAO)
	{
		GFKJCDIECBK.interactable = false;
		OJDIDBJMBDA.get_Item(0).ABEBJHMCAMM();
		JMNKAHAFJKC(0.25f, (object BPHHALPPCME) =>
		{
			OJDIDBJMBDA.get_Item(1).ABEBJHMCAMM();
		});
		JMNKAHAFJKC(0.5f, (object BPHHALPPCME) =>
		{
			OJDIDBJMBDA.get_Item(2).ABEBJHMCAMM();
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FAHNHJHIINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReward");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		EOHECAADGAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnStart");
		OLJBLAHIKPN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSlot1");
		FMMEOBBJLJB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSlot2");
		LCFPOKEAPKI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSlot3");
	}

	private void MHMILJBELKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HPCAGNMEBLB++;
		if (HPCAGNMEBLB == 3)
		{
			for (int i = 0; i < OJDIDBJMBDA.Count; i++)
			{
				OJDIDBJMBDA.get_Item(i).OCFOHBHOBPH();
			}
			LDOJCMJOCIK.get_Item((int)(KKNKCAKIKIE - 1)).JCAGGFOAOOJ();
			JMNKAHAFJKC(2f, (object BPHHALPPCME) =>
			{
				FFLGILPNPDG();
			});
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnSlotsReelEnd, MHMILJBELKA);
		foreach (EMMKNCIIMGO item in LDOJCMJOCIK)
		{
			item.MHEEICBDOEE();
		}
		LDOJCMJOCIK.Clear();
		LDOJCMJOCIK = null;
		foreach (PBBNEEABGOF oJDIDBJMBDum in OJDIDBJMBDA)
		{
			oJDIDBJMBDum.MHEEICBDOEE();
		}
		OJDIDBJMBDA.Clear();
		OJDIDBJMBDA = null;
		FMDLIACGMML.Clear();
	}

	private void BLNADMDHGNK()
	{
		HPCAGNMEBLB = 0;
		for (int i = 0; i < OOKFGAFBANN.BJHIGAPDGBP.Count; i++)
		{
			CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(OOKFGAFBANN.BJHIGAPDGBP[i]);
			EMMKNCIIMGO eMMKNCIIMGO = new EMMKNCIIMGO(FAHNHJHIINI.GHHMGPGKEBD());
			eMMKNCIIMGO.PKBKGFGNFBL(dataById);
			LDOJCMJOCIK.Add(eMMKNCIIMGO);
		}
		foreach (EMMKNCIIMGO item in LDOJCMJOCIK)
		{
			item.IIOABMACGMK.SetAsFirstSibling();
			if (item.DGFOFDJFBIJ > 0)
			{
				FMDLIACGMML.Add((uint)item.DGFOFDJFBIJ);
			}
		}
		OJDIDBJMBDA.Clear();
		OJDIDBJMBDA.Add(new PBBNEEABGOF(OLJBLAHIKPN.GHHMGPGKEBD()));
		OJDIDBJMBDA.Add(new PBBNEEABGOF(FMMEOBBJLJB.GHHMGPGKEBD()));
		OJDIDBJMBDA.Add(new PBBNEEABGOF(LCFPOKEAPKI.GHHMGPGKEBD()));
		for (int j = 0; j < OJDIDBJMBDA.Count; j++)
		{
			OJDIDBJMBDA.get_Item(j).GNPBBHMMAKN(j, FMDLIACGMML, FMDLIACGMML.get_Item(0), BMPAGFIFFDE[j], 7);
		}
		GFKJCDIECBK.interactable = true;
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

	public DINLJECOCKE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

	[CompilerGenerated]
	private void PDGDNADIHBM(object BPHHALPPCME)
	{
		OJDIDBJMBDA.get_Item(1).ABEBJHMCAMM();
	}

	private void FFLGILPNPDG()
	{
		NMFNCAJDPAA.LBMGENDDBAI = () =>
		{
			Singleton<HNODGCDADKL>.Instance.KIFBIJDKLMC(JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameSlot, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameSlot, null);
				}
			});
		};
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourRewardDialog, NMFNCAJDPAA);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(NMFNCAJDPAA.JHNIONLDMFA);
		KKNKCAKIKIE = dataById.LLHOLOLDGHL;
		OOKFGAFBANN = LKPKEOCIFAI.APCEODIKKOJ.GetDataById(dataById.NLNIODAMACF);
		CKOMICKFLCP dataById2 = LKPKEOCIFAI.KDLKNPHBKKP.GetDataById(dataById.LLHOLOLDGHL);
		if (dataById2 != null)
		{
			OJHODPDLBKN.Clear();
			foreach (uint item in dataById2.BJHIGAPDGBP)
			{
				HBBPAKJGKAG dataById3 = LKPKEOCIFAI.HPCOICGKFDA.GetDataById(item);
				OJHODPDLBKN.Add(item, (int)dataById3.HKBKMKOIBMD);
			}
		}
		uint num = BPEABJHNNOE.OLHNGIBBFEO(OJHODPDLBKN);
		HBBPAKJGKAG dataById4 = LKPKEOCIFAI.HPCOICGKFDA.GetDataById(num);
		BMPAGFIFFDE = dataById4.CJNEODFGAGP;
		JPEAOPCAEDK.EBPLGDHFGAM(BMPAGFIFFDE.ToString());
		BKLNOBHICGJ();
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void OFBDPMBOMDP(object BPHHALPPCME)
	{
		OJDIDBJMBDA.get_Item(2).ABEBJHMCAMM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnSlotsReelEnd, MHMILJBELKA);
		GFKJCDIECBK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			GFKJCDIECBK.interactable = false;
			OJDIDBJMBDA.get_Item(0).ABEBJHMCAMM();
			JMNKAHAFJKC(0.25f, (object BPHHALPPCME) =>
			{
				OJDIDBJMBDA.get_Item(1).ABEBJHMCAMM();
			});
			JMNKAHAFJKC(0.5f, (object BPHHALPPCME) =>
			{
				OJDIDBJMBDA.get_Item(2).ABEBJHMCAMM();
			});
		});
	}
}
