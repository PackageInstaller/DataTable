using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEBNPEJKMBE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class GIMFEGIIFKL
	{
		public int JFDBEBMJNEE;

		public int MHNEDBJJAJC;

		public int CGHLOLKOIKH;

		public GIMFEGIIFKL()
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
	private sealed class MCKABNFLCJO
	{
		public GIMFEGIIFKL enemyData;

		internal void JJFIJCHEOJF(GameObject go)
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO(enemyData.MHNEDBJJAJC, enemyData.CGHLOLKOIKH);
		}

		public MCKABNFLCJO()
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

	private List<GIMFEGIIFKL> JIELGCJKMNM = new List<GIMFEGIIFKL>();

	private int GJJGFHGGOGN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private ScrollListChild JPDAKALFDKB;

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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		DFKHKPJCBEP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		HMMLGNGIBMB();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void IFGKEIDLGJN(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HMMLGNGIBMB()
	{
		string text = (string)MMCIMBBDCPD.CEGOMBCLFEM;
		if (text == null)
		{
			LoggerHelper.Error("b_boss_id 配置异常");
			return;
		}
		string[] array = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		GJJGFHGGOGN = array.Length;
		JIELGCJKMNM.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array2.Length; j++)
			{
				string[] array3 = array2[j].Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length >= 2)
				{
					GIMFEGIIFKL gIMFEGIIFKL = new GIMFEGIIFKL();
					gIMFEGIIFKL.JFDBEBMJNEE = i;
					gIMFEGIIFKL.MHNEDBJJAJC = array3[0].BGEHJPHGIKO();
					gIMFEGIIFKL.CGHLOLKOIKH = array3[1].BGEHJPHGIKO();
					JIELGCJKMNM.Add(gIMFEGIIFKL);
				}
			}
		}
		JPDAKALFDKB.transform.IMOPKEPAJEB(JPDAKALFDKB.childItem.gameObject, JIELGCJKMNM.Count, MOEBEFNCCPG);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void FKFAHJMFBFN(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		JPDAKALFDKB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Enemy");
	}

	public MEBNPEJKMBE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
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

	private void MOEBEFNCCPG(int JFDBEBMJNEE, Transform OPAMKIIHLCD)
	{
		MCKABNFLCJO CS_0024_003C_003E8__locals8 = new MCKABNFLCJO();
		if (OPAMKIIHLCD == null)
		{
			return;
		}
		LuaBindingNew component = OPAMKIIHLCD.GetComponent<LuaBindingNew>();
		if (component == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.enemyData = JIELGCJKMNM.get_Item(JFDBEBMJNEE);
		Image image = component.GMBACJEEACH<Image>("mImage_Icon");
		Text text = component.GMBACJEEACH<Text>("mText_Level");
		Text text2 = component.GMBACJEEACH<Text>("mText_Name");
		GFButton aAKDAINNPBB = component.GMBACJEEACH<GFButton>("mBtn_Root");
		RectTransform aAKDAINNPBB2 = component.GMBACJEEACH<RectTransform>("mTrans_LeftLayoutIcon");
		Text text3 = component.GMBACJEEACH<Text>("mText_Num");
		text.text = HOMJKCMHFCE.OEFJKLGKDEC(901061).LDCKJACLBFO(CS_0024_003C_003E8__locals8.enemyData.CGHLOLKOIKH);
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(CS_0024_003C_003E8__locals8.enemyData.MHNEDBJJAJC, ignoreEmpty: true);
		if (dataById != null)
		{
			image.sprite = APCFNMEIDEM.EGJBNPIIMNB(dataById.NBAJHIOHHID, dataById.OMBMBNHHFID());
			text2.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			MODJOHAABAE dataById2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(CS_0024_003C_003E8__locals8.enemyData.MHNEDBJJAJC);
			if (dataById2 != null)
			{
				image.sprite = APCFNMEIDEM.EGJBNPIIMNB(dataById2.NBAJHIOHHID);
				text2.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			}
			else
			{
				LoggerHelper.Error("Enemy和EnemyParent表没有找到id：" + CS_0024_003C_003E8__locals8.enemyData.MHNEDBJJAJC);
			}
		}
		aAKDAINNPBB2.KJKHOEOBEPE(GJJGFHGGOGN >= 2);
		text3.text = (CS_0024_003C_003E8__locals8.enemyData.JFDBEBMJNEE + 1).ToString("D2");
		aAKDAINNPBB.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO(CS_0024_003C_003E8__locals8.enemyData.MHNEDBJJAJC, CS_0024_003C_003E8__locals8.enemyData.CGHLOLKOIKH);
		});
	}
}
