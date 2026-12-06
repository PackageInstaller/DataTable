using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2StickerBg : ComScreenItemV2
{
	private List<EJMJEEIHKKG> HFFCLGPGNCJ;

	private List<EJMJEEIHKKG> LAPKPCBLCJN;

	private List<KOHCHKDLFBK> LBMKGBFGPAL;

	private uint NPOCONLNCGL;

	public override string APPKJGCOPBM => "StickerBgSortType";

	protected override object EJJBANCKJDH => LBMKGBFGPAL;

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		LBMKGBFGPAL = new List<KOHCHKDLFBK>();
		foreach (GLGMCDIHMGO value in Enum.GetValues(typeof(GLGMCDIHMGO)))
		{
			LBMKGBFGPAL.Add(new KOHCHKDLFBK
			{
				GLGMCDIHMGO = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	[CompilerGenerated]
	private int PGHODFNAOOJ(EJMJEEIHKKG MDLJCPCEJCM, EJMJEEIHKKG JNMGEKPDOCF)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDLJCPCEJCM.IGODHGLMPKI);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JNMGEKPDOCF.IGODHGLMPKI);
		int num = ((MDLJCPCEJCM.NPBEKPGOBEI != 1) ? 16 : 0);
		int num2 = ((JNMGEKPDOCF.NPBEKPGOBEI != 1) ? 16 : 0);
		int num3 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(MDLJCPCEJCM.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
		int num4 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JNMGEKPDOCF.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
		int num5 = ((MDLJCPCEJCM.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
		int num6 = ((JNMGEKPDOCF.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
		int num7 = ((dataById.LLHOLOLDGHL > dataById2.LLHOLOLDGHL) ? 2 : 0);
		int num8 = ((dataById2.LLHOLOLDGHL > dataById.LLHOLOLDGHL) ? 2 : 0);
		int num9 = ((MDLJCPCEJCM.NPBEKPGOBEI <= JNMGEKPDOCF.NPBEKPGOBEI) ? 1 : 0);
		int num10 = ((JNMGEKPDOCF.NPBEKPGOBEI <= MDLJCPCEJCM.NPBEKPGOBEI) ? 1 : 0);
		int num11 = num + num5 + num3 + num7 + num9;
		int value = num2 + num6 + num4 + num8 + num10;
		return num11.CompareTo(value);
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HFFCLGPGNCJ = (List<EJMJEEIHKKG>)JPFCMHEDDEJ;
		LAPKPCBLCJN = HFFCLGPGNCJ;
		HJGEEPHJFBJ();
		LGCNDICBEGJ();
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}

	public ComScreenItemV2StickerBg()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private int BIBABMNBNCM(EJMJEEIHKKG MDLJCPCEJCM, EJMJEEIHKKG JNMGEKPDOCF)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDLJCPCEJCM.IGODHGLMPKI);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JNMGEKPDOCF.IGODHGLMPKI);
		int num = ((MDLJCPCEJCM.NPBEKPGOBEI != 1) ? 16 : 0);
		int num2 = ((JNMGEKPDOCF.NPBEKPGOBEI != 1) ? 16 : 0);
		int num3 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(MDLJCPCEJCM.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
		int num4 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JNMGEKPDOCF.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
		int num5 = ((MDLJCPCEJCM.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
		int num6 = ((JNMGEKPDOCF.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
		int num7 = ((dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL) ? 2 : 0);
		int num8 = ((dataById2.LLHOLOLDGHL <= dataById.LLHOLOLDGHL) ? 2 : 0);
		int num9 = ((MDLJCPCEJCM.NPBEKPGOBEI >= JNMGEKPDOCF.NPBEKPGOBEI) ? 1 : 0);
		int num10 = ((JNMGEKPDOCF.NPBEKPGOBEI >= MDLJCPCEJCM.NPBEKPGOBEI) ? 1 : 0);
		int num11 = num + num5 + num3 + num7 + num9;
		int value = num2 + num6 + num4 + num8 + num10;
		return num11.CompareTo(value);
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		GLGMCDIHMGO sortId = (GLGMCDIHMGO)SortId;
		if (IsReverse)
		{
			LAPKPCBLCJN.Sort((EJMJEEIHKKG MDLJCPCEJCM, EJMJEEIHKKG JNMGEKPDOCF) =>
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDLJCPCEJCM.IGODHGLMPKI);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JNMGEKPDOCF.IGODHGLMPKI);
				int num = ((MDLJCPCEJCM.NPBEKPGOBEI != 1) ? 16 : 0);
				int num2 = ((JNMGEKPDOCF.NPBEKPGOBEI != 1) ? 16 : 0);
				int num3 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(MDLJCPCEJCM.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
				int num4 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JNMGEKPDOCF.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
				int num5 = ((MDLJCPCEJCM.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
				int num6 = ((JNMGEKPDOCF.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
				int num7 = ((dataById.LLHOLOLDGHL > dataById2.LLHOLOLDGHL) ? 2 : 0);
				int num8 = ((dataById2.LLHOLOLDGHL > dataById.LLHOLOLDGHL) ? 2 : 0);
				int num9 = ((MDLJCPCEJCM.NPBEKPGOBEI <= JNMGEKPDOCF.NPBEKPGOBEI) ? 1 : 0);
				int num10 = ((JNMGEKPDOCF.NPBEKPGOBEI <= MDLJCPCEJCM.NPBEKPGOBEI) ? 1 : 0);
				int num11 = num + num5 + num3 + num7 + num9;
				int value = num2 + num6 + num4 + num8 + num10;
				return num11.CompareTo(value);
			});
		}
		else if (sortId == GLGMCDIHMGO.Rank)
		{
			LAPKPCBLCJN.Sort((EJMJEEIHKKG MDLJCPCEJCM, EJMJEEIHKKG JNMGEKPDOCF) =>
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDLJCPCEJCM.IGODHGLMPKI);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JNMGEKPDOCF.IGODHGLMPKI);
				int num = ((MDLJCPCEJCM.NPBEKPGOBEI != 1) ? 16 : 0);
				int num2 = ((JNMGEKPDOCF.NPBEKPGOBEI != 1) ? 16 : 0);
				int num3 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(MDLJCPCEJCM.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
				int num4 = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JNMGEKPDOCF.IGODHGLMPKI, MDNIILLFDAD: false, 0L) <= 0) ? 8 : 0);
				int num5 = ((MDLJCPCEJCM.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
				int num6 = ((JNMGEKPDOCF.NPBEKPGOBEI != NPOCONLNCGL) ? 4 : 0);
				int num7 = ((dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL) ? 2 : 0);
				int num8 = ((dataById2.LLHOLOLDGHL <= dataById.LLHOLOLDGHL) ? 2 : 0);
				int num9 = ((MDLJCPCEJCM.NPBEKPGOBEI >= JNMGEKPDOCF.NPBEKPGOBEI) ? 1 : 0);
				int num10 = ((JNMGEKPDOCF.NPBEKPGOBEI >= MDLJCPCEJCM.NPBEKPGOBEI) ? 1 : 0);
				int num11 = num + num5 + num3 + num7 + num9;
				int value = num2 + num6 + num4 + num8 + num10;
				return num11.CompareTo(value);
			});
		}
	}

	public override void AKHPANHMLIF()
	{
		if (LBMKGBFGPAL.Count > 0)
		{
			SortId = LBMKGBFGPAL.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(LBMKGBFGPAL.get_Item(0));
		}
	}

	public void EOMIHHDDAEN(uint JAHPAJMKMAA)
	{
		NPOCONLNCGL = JAHPAJMKMAA;
	}

	public override object FNOOFEDENDP()
	{
		List<EJMJEEIHKKG> list = new List<EJMJEEIHKKG>();
		foreach (EJMJEEIHKKG item in LAPKPCBLCJN)
		{
			list.Add(item);
		}
		return list;
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		LBMKGBFGPAL = (List<KOHCHKDLFBK>)LCHDHKPOFMB;
		SortId = LBMKGBFGPAL.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (KOHCHKDLFBK item in LBMKGBFGPAL)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}
}
