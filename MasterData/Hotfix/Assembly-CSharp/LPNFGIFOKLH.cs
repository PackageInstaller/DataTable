using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPNFGIFOKLH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct FCILEIKPBAI
	{
		public List<FDENLHEFCDH> JGADINCEKHB;

		public Action<List<ONMNEJFKIOG>> EKNGGLBKLLF;
	}

	public struct FDENLHEFCDH
	{
		public uint HFECNFHCGGM;

		public bool BAGOAGCKDPI;

		public int CBLHHMLLKCE;
	}

	public class ONMNEJFKIOG
	{
		public uint HFECNFHCGGM;

		public bool BAGOAGCKDPI;

		public int CBLHHMLLKCE;

		public uint[] AAEFJDFEPPA;

		public ONMNEJFKIOG()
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
	private sealed class AGHCKJNMIDO
	{
		public BDCFEFAFCFP boxItem;

		public LPNFGIFOKLH _003C_003E4__this;

		internal void KFKKMEGAJNL()
		{
			_003C_003E4__this.CFHIPHDPNFF(boxItem, _003C_003E4__this.IBCKIMOONKB);
		}

		public AGHCKJNMIDO()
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

	private List<BDCFEFAFCFP> IBCKIMOONKB = new List<BDCFEFAFCFP>();

	private FCILEIKPBAI AJPEPFHABLL;

	private List<FDENLHEFCDH> AIDOPEPCGKL;

	private int DNEKFNHDPJB;

	private List<ONMNEJFKIOG> GODOFGIADCN = new List<ONMNEJFKIOG>();

	private int OCLFBCIOGKE;

	private List<uint> NJKGFMOBDJI = new List<uint>();

	private LuaBindingNew NFMHAIJJHAD;

	private Text ALECGJNLLNK;

	private Text KBOMLNAKKAE;

	private Button GDAFPBPJKPG;

	private Animator IIELBLPBLKC;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Button PKPJMBOFBBJ;

	private ScrollListChild JDDFHDLEILD;

	private Text HOCBFALEKIO;

	private Dictionary<int, int> HLDHDAEBLLE(List<ONMNEJFKIOG> AEGBDPPNNHC)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ONMNEJFKIOG item in AEGBDPPNNHC)
		{
			uint[] aAEFJDFEPPA = item.AAEFJDFEPPA;
			foreach (uint key in aAEFJDFEPPA)
			{
				if (dictionary.ContainsKey((int)key))
				{
					dictionary.get_Item((int)key)++;
				}
				else
				{
					dictionary.Add((int)key, 1);
				}
			}
		}
		return dictionary;
	}

	private void MNHEJLIKPGH(GameObject PJIBLJBPEAO)
	{
		if (LLDFJGIDKGG() && DNEKFNHDPJB < AIDOPEPCGKL.Count)
		{
			DNEKFNHDPJB++;
			NJKGFMOBDJI.Clear();
			HPHCIDJOCGM();
		}
	}

	private void HPHCIDJOCGM()
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AIDOPEPCGKL.get_Item(DNEKFNHDPJB).HFECNFHCGGM);
		if (oIJFLKHENML == null)
		{
			return;
		}
		KBOMLNAKKAE.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
		string[] array = oIJFLKHENML.DPPENLJMBCA.Split(';');
		OCLFBCIOGKE = int.Parse(array[0]);
		HOCBFALEKIO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192115), OCLFBCIOGKE);
		if (AIDOPEPCGKL.Count > 1)
		{
			string text = $"<color=#F0AF14>{DNEKFNHDPJB + 1}</color>/{AIDOPEPCGKL.Count}";
			ALECGJNLLNK.text = text;
			ALECGJNLLNK.gameObject.SetActive(value: true);
		}
		else
		{
			ALECGJNLLNK.gameObject.SetActive(value: false);
		}
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(array[1]);
		for (int i = 0; i < IBCKIMOONKB.Count; i++)
		{
			IBCKIMOONKB.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		for (int j = 0; j < list.Count; j++)
		{
			AGHCKJNMIDO CS_0024_003C_003E8__locals10 = new AGHCKJNMIDO();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			MPCAEBJJGFD mPCAEBJJGFD = list.get_Item(j);
			if (j >= IBCKIMOONKB.Count)
			{
				CS_0024_003C_003E8__locals10.boxItem = new BDCFEFAFCFP(JDDFHDLEILD.JBJILGPFMHJ());
				IBCKIMOONKB.Add(CS_0024_003C_003E8__locals10.boxItem);
			}
			else
			{
				CS_0024_003C_003E8__locals10.boxItem = IBCKIMOONKB.get_Item(j);
			}
			CS_0024_003C_003E8__locals10.boxItem.FPNPPHIPMGF(ECACABAAFDJ: true);
			CS_0024_003C_003E8__locals10.boxItem.PKBKGFGNFBL(j, (uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG);
			CS_0024_003C_003E8__locals10.boxItem.JPPFKIJODAG(() =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals10.boxItem, CS_0024_003C_003E8__locals10._003C_003E4__this.IBCKIMOONKB);
			});
		}
		bool flag = DNEKFNHDPJB == AIDOPEPCGKL.Count - 1;
		PKPJMBOFBBJ.transform.parent.gameObject.SetActive(!flag);
		AHPKDCHMMLK.transform.parent.gameObject.SetActive(flag);
	}

	private void CFHIPHDPNFF(BDCFEFAFCFP KNBEELKLIEN, List<BDCFEFAFCFP> OCFKJACLEHD)
	{
		if (KNBEELKLIEN.IGCFMDGKKEH)
		{
			KNBEELKLIEN.IGCFMDGKKEH = !KNBEELKLIEN.IGCFMDGKKEH;
			NJKGFMOBDJI.Remove(KNBEELKLIEN.HFECNFHCGGM);
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		else if (OCLFBCIOGKE == 1)
		{
			NJKGFMOBDJI.Clear();
			foreach (BDCFEFAFCFP item in OCFKJACLEHD)
			{
				item.IGCFMDGKKEH = false;
				item.OOBMAFNFHCM();
			}
			NJKGFMOBDJI.Add(KNBEELKLIEN.HFECNFHCGGM);
			KNBEELKLIEN.IGCFMDGKKEH = true;
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		else if (NJKGFMOBDJI.Count >= OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192115), OCLFBCIOGKE));
		}
		else
		{
			KNBEELKLIEN.IGCFMDGKKEH = !KNBEELKLIEN.IGCFMDGKKEH;
			NJKGFMOBDJI.Add(KNBEELKLIEN.HFECNFHCGGM);
			KNBEELKLIEN.OOBMAFNFHCM();
		}
	}

	public LPNFGIFOKLH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is FCILEIKPBAI aJPEPFHABLL)
		{
			AJPEPFHABLL = aJPEPFHABLL;
		}
		else
		{
			AJPEPFHABLL = new FCILEIKPBAI
			{
				JGADINCEKHB = new List<FDENLHEFCDH>()
			};
		}
		AIDOPEPCGKL = AJPEPFHABLL.JGADINCEKHB;
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (GODOFGIADCN.Count >= AIDOPEPCGKL.Count || LLDFJGIDKGG())
		{
			AJPEPFHABLL.EKNGGLBKLLF?.Invoke(GODOFGIADCN);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		HPHCIDJOCGM();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private bool LLDFJGIDKGG()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
			return false;
		}
		FDENLHEFCDH fDENLHEFCDH = AIDOPEPCGKL.get_Item(DNEKFNHDPJB);
		ONMNEJFKIOG oNMNEJFKIOG = new ONMNEJFKIOG();
		oNMNEJFKIOG.CBLHHMLLKCE = fDENLHEFCDH.CBLHHMLLKCE;
		oNMNEJFKIOG.BAGOAGCKDPI = fDENLHEFCDH.BAGOAGCKDPI;
		oNMNEJFKIOG.HFECNFHCGGM = fDENLHEFCDH.HFECNFHCGGM;
		oNMNEJFKIOG.AAEFJDFEPPA = NJKGFMOBDJI.ToArray();
		GODOFGIADCN.Add(oNMNEJFKIOG);
		return true;
	}

	private void CABFAEFNFJI()
	{
		NFMHAIJJHAD = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = NFMHAIJJHAD.GMBACJEEACH<Text>("mText_Num");
		KBOMLNAKKAE = NFMHAIJJHAD.GMBACJEEACH<Text>("mText_TitleText");
		GDAFPBPJKPG = NFMHAIJJHAD.GMBACJEEACH<Button>("mBtn_Close");
		IIELBLPBLKC = NFMHAIJJHAD.GMBACJEEACH<Animator>("mAni_Root");
		MDOKDHOMPNJ = NFMHAIJJHAD.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = NFMHAIJJHAD.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = NFMHAIJJHAD.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		PKPJMBOFBBJ = NFMHAIJJHAD.GMBACJEEACH<Button>("mBtn_BtnNext");
		JDDFHDLEILD = NFMHAIJJHAD.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		HOCBFALEKIO = NFMHAIJJHAD.GMBACJEEACH<Text>("mText_Hint");
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(PKPJMBOFBBJ).onClick = MNHEJLIKPGH;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
	}
}
