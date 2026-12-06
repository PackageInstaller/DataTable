using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLHALNDGIIB
{
	[CompilerGenerated]
	private sealed class HLJNHLKJDEB
	{
		public ICLJCJOMKOF proData;

		public int index;

		public LLHALNDGIIB _003C_003E4__this;

		public HLJNHLKJDEB()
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

		internal void JDJFPOIFGLN(int v)
		{
			proData.OMCENHKINID = v;
			AEHEKFDGHAJ.ACEMNNMHIFI(_003C_003E4__this.DHDMGMGFANC.CMCBGNBKMDB, v, index);
			_003C_003E4__this.PLFDOBOADHM?.Invoke(_003C_003E4__this.DHDMGMGFANC);
		}
	}

	private int GBFDGLCHEBG;

	private HANBDHEDOIM DHDMGMGFANC;

	private Action<HANBDHEDOIM> PLFDOBOADHM;

	private List<NBPEGMNCFAO> GKNODLGGJEB = new List<NBPEGMNCFAO>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton OHNCKNFLILE;

	private Animator MFIENFBGJEP;

	private ScrollListChild JJGICLFADDA;

	private void NEOPDOGAIGH(GameObject PJIBLJBPEAO)
	{
		DHDMGMGFANC.CPFDFBDLDFF = !DHDMGMGFANC.CPFDFBDLDFF;
		AEHEKFDGHAJ.ACEMNNMHIFI(DHDMGMGFANC.CMCBGNBKMDB, DHDMGMGFANC.CPFDFBDLDFF ? 1 : 0);
		MFIENFBGJEP.SetBool("Bool", DHDMGMGFANC.CPFDFBDLDFF);
		PLFDOBOADHM?.Invoke(DHDMGMGFANC);
		IPPHGLHMOEI();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void IPPHGLHMOEI()
	{
		JJGICLFADDA.KJKHOEOBEPE(DHDMGMGFANC.CPFDFBDLDFF && DHDMGMGFANC.KMLDPOFBAGJ != null && DHDMGMGFANC.KMLDPOFBAGJ.Count > 0);
		if (DHDMGMGFANC.KMLDPOFBAGJ == null)
		{
			return;
		}
		for (int i = 0; i < DHDMGMGFANC.KMLDPOFBAGJ.Count; i++)
		{
			HLJNHLKJDEB CS_0024_003C_003E8__locals11 = new HLJNHLKJDEB();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			if (GKNODLGGJEB.Count <= i)
			{
				GKNODLGGJEB.Add(new NBPEGMNCFAO(JJGICLFADDA.GHHMGPGKEBD()));
			}
			CS_0024_003C_003E8__locals11.proData = DHDMGMGFANC.KMLDPOFBAGJ.get_Item(i);
			CS_0024_003C_003E8__locals11.index = i;
			GKNODLGGJEB.get_Item(CS_0024_003C_003E8__locals11.index).PKBKGFGNFBL(CS_0024_003C_003E8__locals11.index, CS_0024_003C_003E8__locals11.proData, (int v) =>
			{
				CS_0024_003C_003E8__locals11.proData.OMCENHKINID = v;
				AEHEKFDGHAJ.ACEMNNMHIFI(CS_0024_003C_003E8__locals11._003C_003E4__this.DHDMGMGFANC.CMCBGNBKMDB, v, CS_0024_003C_003E8__locals11.index);
				CS_0024_003C_003E8__locals11._003C_003E4__this.PLFDOBOADHM?.Invoke(CS_0024_003C_003E8__locals11._003C_003E4__this.DHDMGMGFANC);
			});
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OHNCKNFLILE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnSwitch");
		MFIENFBGJEP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mBtnSwitchAnima");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_GrpInfo");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, HANBDHEDOIM KMKCGDKEBMJ, Action<HANBDHEDOIM> OJCIGHKHDPB)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		DHDMGMGFANC = KMKCGDKEBMJ;
		PLFDOBOADHM = OJCIGHKHDPB;
		DCLHIBHKHKB.text = DHDMGMGFANC.MOLMKCBPIAH;
		MFIENFBGJEP.SetBool("Bool", DHDMGMGFANC.CPFDFBDLDFF);
		IPPHGLHMOEI();
	}

	public LLHALNDGIIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(OHNCKNFLILE).onClick = NEOPDOGAIGH;
	}
}
