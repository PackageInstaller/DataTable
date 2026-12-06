using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDLHGEDCCKL
{
	private uint JDELLKJPCJH;

	private uint GKOHGOCPPHH;

	private bool MKHBFHMJFOK;

	private List<MJHJCPICCOD> NPFOFOHOBEP = new List<MJHJCPICCOD>();

	private BCDLMLCACPD JCPAGLIEJLJ;

	private AJKNCHEJGEA LHOHBODNCDL;

	private ELFHGMIKNKC GDNEOGBMPII;

	private Action NKMFKDOKDIB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ECBBDDMKFKC;

	private RectTransform NICMLCHPBNN;

	private RectTransform MBMCIEDOFJP;

	private RectTransform FDFLDICCMEP;

	private RectTransform GIILFALPCEI;

	private RectTransform DMDFFAPJPIB;

	private Button GPDECAHCEJH;

	private RectTransform HFGHFMJGDEH;

	public EDLHGEDCCKL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(BCDLMLCACPD GGPEHNGOKKC, uint FFKOCPJABGH, IDHAOOPBNPL ILIEJECHCID, bool INGDNGOJBEE, uint APEJLAGPNBJ)
	{
		JCPAGLIEJLJ = GGPEHNGOKKC;
		JDELLKJPCJH = FFKOCPJABGH;
		GKOHGOCPPHH = ILIEJECHCID.LLGJDPHPFBC;
		ECBBDDMKFKC.text = ((GKOHGOCPPHH < 10) ? $"0{GKOHGOCPPHH}" : GKOHGOCPPHH.ToString());
		bool flag = GKOHGOCPPHH <= APEJLAGPNBJ;
		MKHBFHMJFOK = !INGDNGOJBEE && APEJLAGPNBJ + 1 == GKOHGOCPPHH;
		bool flag2 = INGDNGOJBEE && APEJLAGPNBJ + 1 == GKOHGOCPPHH;
		MBMCIEDOFJP.gameObject.SetActive(!flag && !MKHBFHMJFOK && !flag2);
		NICMLCHPBNN.gameObject.SetActive(flag);
		DMDFFAPJPIB.gameObject.SetActive(flag);
		FDFLDICCMEP.gameObject.SetActive(MKHBFHMJFOK);
		GIILFALPCEI.gameObject.SetActive(flag2);
		bool flag3 = NPFOFOHOBEP.Count == 0;
		for (int i = 0; i < ILIEJECHCID.GJHJLKJGHDK.OMLJOLDNBOE.Count; i++)
		{
			uint num = ILIEJECHCID.GJHJLKJGHDK.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = ILIEJECHCID.GJHJLKJGHDK.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD;
			if (flag3 || i >= NPFOFOHOBEP.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				NPFOFOHOBEP.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = NPFOFOHOBEP.get_Item(i);
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(num);
			mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ, (int)iNBEPFFJIJG);
			mJHJCPICCOD.OEHACFHOMIH(flag);
			mJHJCPICCOD.IGPGPFPFPKL().gameObject.SetActive(!JCPAGLIEJLJ.HIELLFAEBLK);
		}
		for (int j = 0; j < ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE.Count; j++)
		{
			uint num2 = ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE[j];
			uint iNBEPFFJIJG2 = ILIEJECHCID.MJBEIBBKNIN.DNKINNAGKKE[j];
			int num3 = j + ILIEJECHCID.GJHJLKJGHDK.OMLJOLDNBOE.Count;
			MJHJCPICCOD mJHJCPICCOD2;
			if (flag3 || num3 >= NPFOFOHOBEP.Count)
			{
				mJHJCPICCOD2 = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				NPFOFOHOBEP.Add(mJHJCPICCOD2);
			}
			else
			{
				mJHJCPICCOD2 = NPFOFOHOBEP.get_Item(num3);
			}
			OIJFLKHENML oEDJAIAEONJ2 = HOMJKCMHFCE.OMFPOKKFHHO(num2);
			mJHJCPICCOD2.GIPDDBFAEND(oEDJAIAEONJ2, (int)iNBEPFFJIJG2);
			mJHJCPICCOD2.OEHACFHOMIH(flag);
			mJHJCPICCOD2.IGPGPFPFPKL().gameObject.SetActive(!JCPAGLIEJLJ.HIELLFAEBLK);
		}
		if (flag3)
		{
			LHOHBODNCDL?.OFCHJEBIIKP();
			LHOHBODNCDL = null;
			GDNEOGBMPII?.OFCHJEBIIKP();
			GDNEOGBMPII = null;
			if (JCPAGLIEJLJ.HIELLFAEBLK)
			{
				LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
				{
					for (int k = 0; k < NPFOFOHOBEP.Count; k++)
					{
						NPFOFOHOBEP.get_Item(k).IGPGPFPFPKL().gameObject.SetActive(value: true);
					}
					JCPAGLIEJLJ.HIELLFAEBLK = false;
				});
			}
			else
			{
				GDNEOGBMPII = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
				{
					Vector3 localPosition = HFGHFMJGDEH.localPosition;
					localPosition = new Vector3(0f, localPosition.y, localPosition.z);
					HFGHFMJGDEH.localPosition = localPosition;
				});
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(JDELLKJPCJH))
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260007));
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityDialog);
			}
			else if (MKHBFHMJFOK)
			{
				NKMFKDOKDIB?.Invoke();
			}
		};
	}

	public void ELGBDMANPHM(Action EKKHGACDHMG)
	{
		NKMFKDOKDIB = EKKHGACDHMG;
	}

	[CompilerGenerated]
	private void CCEIMBPJLEI(object BPHHALPPCME)
	{
		Vector3 localPosition = HFGHFMJGDEH.localPosition;
		localPosition = new Vector3(0f, localPosition.y, localPosition.z);
		HFGHFMJGDEH.localPosition = localPosition;
	}

	[CompilerGenerated]
	private void HGOHDNDAGLG(object BPHHALPPCME)
	{
		for (int i = 0; i < NPFOFOHOBEP.Count; i++)
		{
			NPFOFOHOBEP.get_Item(i).IGPGPFPFPKL().gameObject.SetActive(value: true);
		}
		JCPAGLIEJLJ.HIELLFAEBLK = false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECBBDDMKFKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Day");
		NICMLCHPBNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CompleteMask");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		FDFLDICCMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanSignIn");
		GIILFALPCEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TomorrowCanGet");
		DMDFFAPJPIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AlreadySignIn");
		GPDECAHCEJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SignIn");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	[CompilerGenerated]
	private void JHJMPGMABJC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(JDELLKJPCJH))
		{
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityDialog);
		}
		else if (MKHBFHMJFOK)
		{
			NKMFKDOKDIB?.Invoke();
		}
	}

	public void MHEEICBDOEE()
	{
		LHOHBODNCDL?.OFCHJEBIIKP();
		LHOHBODNCDL = null;
		GDNEOGBMPII?.OFCHJEBIIKP();
		GDNEOGBMPII = null;
		JEJJJOPFHML();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JEJJJOPFHML()
	{
		for (int i = 0; i < NPFOFOHOBEP.Count; i++)
		{
			NPFOFOHOBEP.get_Item(i).MHEEICBDOEE();
		}
		NPFOFOHOBEP.Clear();
	}
}
