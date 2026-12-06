using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKGJFACFKPA
{
	private struct EIMOOMMIDPH
	{
		public GameObject BPNAMLNEDMJ;

		public Image PAAGKCEAOCH;
	}

	[CompilerGenerated]
	private sealed class IHBGBMLNHLK
	{
		public EKGJFACFKPA _003C_003E4__this;

		public Action callback;

		public Action _003C_003E9__2;

		internal void EMBIMIECPKG()
		{
			if (!_003C_003E4__this.HIKHKGEHNFI && _003C_003E4__this.CKJGEHFDJBN.AGIAEBKPEIM.OMLJOLDNBOE.Count > 0)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					_003C_003E4__this.AEDICJKBKML();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, _003C_003E4__this.KHPNDKKKENF);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, _003C_003E4__this.KHPNDKKKENF);
			}
		}

		internal void KEPPHEHMGDO(int x)
		{
			object[] lCHDHKPOFMB = new object[2] { callback, _003C_003E4__this.CKJGEHFDJBN };
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordDialog, lCHDHKPOFMB);
		}

		public IHBGBMLNHLK()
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

		internal void OALNECOFPGK()
		{
			_003C_003E4__this.AEDICJKBKML();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, _003C_003E4__this.KHPNDKKKENF);
		}
	}

	private bool AJFOPBEKJPA;

	private bool MLAEJJNBIAI;

	private string HAFJAMEHHNM;

	private Action HGPCEMIIBBI;

	private BGHLHDGGANB CKJGEHFDJBN;

	private CLHFHGJABNF KHPNDKKKENF;

	private bool GFDABLKFBKG;

	private bool HIKHKGEHNFI;

	private List<EIMOOMMIDPH> APJJIFEMKOD = new List<EIMOOMMIDPH>();

	private int EAAGLBKHBFC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform KOIABIFAFBG;

	private RectTransform FOAMHCANCNA;

	private RectTransform HDNOCBKKKCH;

	private RectTransform ONJEPNEHPFF;

	private RectTransform DLABECIBKKA;

	private Text NKFLLBODAHL;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	public void KBHKCIHMBBK(bool GFDABLKFBKG)
	{
		this.GFDABLKFBKG = GFDABLKFBKG;
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void ONLONDDNLBG()
	{
		IHBGBMLNHLK CS_0024_003C_003E8__locals10 = new IHBGBMLNHLK();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		AJFOPBEKJPA = false;
		CS_0024_003C_003E8__locals10.callback = () =>
		{
			if (!CS_0024_003C_003E8__locals10._003C_003E4__this.HIKHKGEHNFI && CS_0024_003C_003E8__locals10._003C_003E4__this.CKJGEHFDJBN.AGIAEBKPEIM.OMLJOLDNBOE.Count > 0)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.AEDICJKBKML();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, CS_0024_003C_003E8__locals10._003C_003E4__this.KHPNDKKKENF);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, CS_0024_003C_003E8__locals10._003C_003E4__this.KHPNDKKKENF);
			}
		};
		if (!HIKHKGEHNFI && CKJGEHFDJBN.AGIAEBKPEIM.OMLJOLDNBOE.Count > 0)
		{
			Singleton<CBKFICBBIIB>.Instance.JMCOEJPPOCK(CKJGEHFDJBN.IHCHOJFOAAJ, (int x) =>
			{
				object[] lCHDHKPOFMB2 = new object[2]
				{
					CS_0024_003C_003E8__locals10.callback,
					CS_0024_003C_003E8__locals10._003C_003E4__this.CKJGEHFDJBN
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordDialog, lCHDHKPOFMB2);
			});
		}
		else
		{
			object[] lCHDHKPOFMB = new object[2] { CS_0024_003C_003E8__locals10.callback, CKJGEHFDJBN };
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrRecordDialog, lCHDHKPOFMB);
		}
		uint gLMHFKJLMDP = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		GOAJGOGHIPC gOAJGOGHIPC = new GOAJGOGHIPC(gLMHFKJLMDP, CKJGEHFDJBN.IHCHOJFOAAJ, !HIKHKGEHNFI);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnPlayGunDiary, null, gOAJGOGHIPC);
	}

	[CompilerGenerated]
	private void CHEHOIPIOAB(GameObject MDLJCPCEJCM)
	{
		if (MLAEJJNBIAI)
		{
			HGPCEMIIBBI?.Invoke();
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HAFJAMEHHNM);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KOIABIFAFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextLock");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ONJEPNEHPFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GoldConsume");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		NKFLLBODAHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleName");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void AEDICJKBKML()
	{
		HIKHKGEHNFI = Singleton<CBKFICBBIIB>.Instance.LPLCEHLBPLL(CKJGEHFDJBN.IHCHOJFOAAJ);
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		foreach (uint item2 in CKJGEHFDJBN.AGIAEBKPEIM.OMLJOLDNBOE)
		{
			list.Add(item2);
			list2.Add(CKJGEHFDJBN.AGIAEBKPEIM.DNKINNAGKKE[(int)item2]);
		}
		ONJEPNEHPFF.gameObject.SetActive(!HIKHKGEHNFI && list.Count > 0);
		HDNOCBKKKCH.gameObject.SetActive(!HIKHKGEHNFI && MLAEJJNBIAI && list.Count > 0);
		if (HIKHKGEHNFI)
		{
			return;
		}
		int num = 1;
		if (list.Count > 0)
		{
			uint dOIGOCDGIPI = list.get_Item(0);
			if (APJJIFEMKOD.Count < num)
			{
				EIMOOMMIDPH item = default;
				item.BPNAMLNEDMJ = UnityEngine.Object.Instantiate(DLABECIBKKA.gameObject, ONJEPNEHPFF);
				item.PAAGKCEAOCH = item.BPNAMLNEDMJ.transform.Find("Img_Icon").GetComponent<Image>();
				APJJIFEMKOD.Add(item);
			}
			Image pAAGKCEAOCH = APJJIFEMKOD.get_Item(num).PAAGKCEAOCH;
			APJJIFEMKOD.get_Item(num).BPNAMLNEDMJ.SetActive(value: true);
			pAAGKCEAOCH.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
		}
	}

	public EKGJFACFKPA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (MLAEJJNBIAI)
			{
				HGPCEMIIBBI?.Invoke();
			}
			else
			{
				PDOCNHDPILG.DBMKKEFBMDF(HAFJAMEHHNM);
			}
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BAIMCHGAJMC(Action GLOMABFJPLO)
	{
		HGPCEMIIBBI = GLOMABFJPLO;
	}

	public void HAJNPCDFAPI()
	{
		if (!AJFOPBEKJPA)
		{
			AJFOPBEKJPA = true;
			EAAGLBKHBFC = 0;
			if (CKJGEHFDJBN.NACIJHEKJAI != null && CKJGEHFDJBN.NACIJHEKJAI.Count > 0)
			{
				BFHJFJAJPAC();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog);
			}
			else
			{
				ONLONDDNLBG();
			}
		}
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, int JFDBEBMJNEE, CLHFHGJABNF KHPNDKKKENF)
	{
		CKJGEHFDJBN = LKPKEOCIFAI.EBEMCMFFEDP.GetDataById(IHCHOJFOAAJ);
		this.KHPNDKKKENF = KHPNDKKKENF;
		NKFLLBODAHL.text = CKJGEHFDJBN.FGEANDDHBBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = $"{JFDBEBMJNEE:00}";
		IJPPPMOLOPN();
		AEDICJKBKML();
	}

	public void IJPPPMOLOPN()
	{
		MLAEJJNBIAI = Singleton<CBKFICBBIIB>.Instance.LKFOKFDEBBA(CKJGEHFDJBN.IHCHOJFOAAJ);
		if (!MLAEJJNBIAI)
		{
			LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(CKJGEHFDJBN.FJPEDDJOIPP, ignoreEmpty: true);
			if (dataById != null)
			{
				HAFJAMEHHNM = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
			}
		}
		BDOHHLOOFPP.SetBool("UnLock", MLAEJJNBIAI);
	}

	public void BFHJFJAJPAC()
	{
		KECMOMBLHJL.CJCFMJDCPML(CKJGEHFDJBN.NACIJHEKJAI[EAAGLBKHBFC], (Action a, bool b) =>
		{
		});
	}
}
