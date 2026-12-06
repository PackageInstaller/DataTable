using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOHNJLLJBAC : LAFHHMMEIFI
{
	private bool AALMGMGEKNG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private GFButton HHLCCPMCHCB;

	private RectTransform HENGGBNAGAO;

	private Text JNIFLDMOINM;

	private ScrollListChild JLBFFDBJBKG;

	private CanvasGroup KIDCMLGHFJD;

	private CanvasGroup OKCJBOLFEFA;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void LPGHBBNLIFA()
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(IHFNCJFDNOJ));
	}

	private void IHFNCJFDNOJ(GameObject ILBHDFODPJI)
	{
		if (AALMGMGEKNG)
		{
			return;
		}
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(FNGJOOCFPDL))
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityDialog);
			return;
		}
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var INGDNGOJBEE, out var APEJLAGPNBJ);
		if (INGDNGOJBEE)
		{
			return;
		}
		NPGEAAOLJCC dataById = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(FNGJOOCFPDL);
		if (APEJLAGPNBJ >= dataById.BJHIGAPDGBP.Count)
		{
			return;
		}
		IDHAOOPBNPL dataById2 = LKPKEOCIFAI.OBKMHBMKKKP.GetDataById(dataById.BJHIGAPDGBP[(int)APEJLAGPNBJ]);
		LPNFGIFOKLH.FCILEIKPBAI fCILEIKPBAI = default;
		for (int i = 0; i < dataById2.GJHJLKJGHDK.OMLJOLDNBOE.Count; i++)
		{
			uint num = dataById2.GJHJLKJGHDK.OMLJOLDNBOE[i];
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num).PAPJDGEPNMB == 8)
			{
				if (fCILEIKPBAI.JGADINCEKHB == null)
				{
					fCILEIKPBAI.JGADINCEKHB = new List<LPNFGIFOKLH.FDENLHEFCDH>();
				}
				fCILEIKPBAI.JGADINCEKHB.Add(new LPNFGIFOKLH.FDENLHEFCDH
				{
					HFECNFHCGGM = num
				});
			}
		}
		if (fCILEIKPBAI.JGADINCEKHB != null)
		{
			fCILEIKPBAI.EKNGGLBKLLF = PDHKJJMHNDG;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonRewardBoxDialog, fCILEIKPBAI);
		}
		else
		{
			AALMGMGEKNG = true;
			Singleton<MLNAEGGEIGI>.Instance.KACEHGJNFHL(FNGJOOCFPDL, GNHBEOGMBJL);
		}
	}

	public void MHEEICBDOEE()
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Remove(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(IHFNCJFDNOJ));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void NKBBMHCPDNH()
	{
		DOPAPPKHGJA(ODLJDGMOEGK: true);
	}

	private void PDHKJJMHNDG(List<LPNFGIFOKLH.ONMNEJFKIOG> PNAOOLOAKGA)
	{
		List<IENNOOMMLBM> list = new List<IENNOOMMLBM>();
		for (int i = 0; i < PNAOOLOAKGA.Count; i++)
		{
			LPNFGIFOKLH.ONMNEJFKIOG oNMNEJFKIOG = PNAOOLOAKGA.get_Item(i);
			IENNOOMMLBM item = new IENNOOMMLBM
			{
				KOKKEMABOMA = oNMNEJFKIOG.HFECNFHCGGM,
				MNGOCKFLFFC = oNMNEJFKIOG.AAEFJDFEPPA
			};
			list.Add(item);
		}
		AALMGMGEKNG = true;
		Singleton<MLNAEGGEIGI>.Instance.CLONFAFKKBC(FNGJOOCFPDL, list, GNHBEOGMBJL);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		HENGGBNAGAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_RedPoint");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		JLBFFDBJBKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_Rewards");
		KIDCMLGHFJD = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mTran_Received");
		OKCJBOLFEFA = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mTran_Receive");
	}

	private void GNHBEOGMBJL(int JENJHNLHGFO)
	{
		AALMGMGEKNG = false;
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				DOPAPPKHGJA(ODLJDGMOEGK: true);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public BOHNJLLJBAC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LPGHBBNLIFA();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JNIFLDMOINM.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(FNGJOOCFPDL).BJHIGAPDGBP;
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var INGDNGOJBEE, out var APEJLAGPNBJ);
		IDHAOOPBNPL dataById2 = LKPKEOCIFAI.OBKMHBMKKKP.GetDataById((APEJLAGPNBJ >= repeatedField.Count) ? repeatedField[repeatedField.Count - 1] : repeatedField[(int)APEJLAGPNBJ]);
		JLBFFDBJBKG.PNIJEOPHBEE();
		for (int i = 0; i < dataById2.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			uint num = dataById2.MJBEIBBKNIN.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = dataById2.MJBEIBBKNIN.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(JLBFFDBJBKG.JBJILGPFMHJ());
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(num);
			mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ, (int)iNBEPFFJIJG);
			mJHJCPICCOD.FJMNGEOGJKF(INGDNGOJBEE);
		}
		DOPAPPKHGJA(INGDNGOJBEE);
	}

	private void DOPAPPKHGJA(bool ODLJDGMOEGK)
	{
		HENGGBNAGAO.KJKHOEOBEPE(!ODLJDGMOEGK);
		OKCJBOLFEFA.KJKHOEOBEPE(!ODLJDGMOEGK);
		KIDCMLGHFJD.KJKHOEOBEPE(ODLJDGMOEGK);
	}
}
