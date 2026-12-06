using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class KGAJOCOHMPP : NLPBKEDKMMO
{
	[CompilerGenerated]
	private bool EJNMNJBLEBI__BackingField;

	private List<DMKMMCGGAKC> CCCLIPJNIPN = new List<DMKMMCGGAKC>();

	private List<string> GHMMJKOJLCP = new List<string>();

	public bool IHFGDHGIMHD
	{
		[CompilerGenerated]
		get
		{
			return EJNMNJBLEBI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EJNMNJBLEBI__BackingField = value;
		}
	}

	private List<string> IJJDLEJKPBG()
	{
		List<DMKMMCGGAKC> list = new List<DMKMMCGGAKC>();
		string arg = HCCMOBCGMGA();
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		List<DMKMMCGGAKC> list2 = new List<DMKMMCGGAKC>
		{
			DMKMMCGGAKC.CN,
			DMKMMCGGAKC.JA_JP,
			DMKMMCGGAKC.KO_KR
		};
		int num = (KBEBLHEANKM.LHPJEEKKJCE() ? 3 : 2);
		for (int i = 0; i < num; i++)
		{
			if (list2.get_Item(i) != (DMKMMCGGAKC)Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL)
			{
				list.Add(list2.get_Item(i));
			}
		}
		CCCLIPJNIPN = list;
		List<string> list3 = new List<string>();
		foreach (DMKMMCGGAKC item3 in list)
		{
			string arg2 = CNLHNBMHPNB(item3);
			string path2 = $"{arg}/{arg2}";
			string path3 = $"{arg}/Voice/{arg2}";
			string item = Path.Combine(path, FFHMEDHDOCG.MKPLGHLIBOA, path2);
			string item2 = Path.Combine(path, FFHMEDHDOCG.MKPLGHLIBOA, path3);
			list3.Add(item);
			list3.Add(item2);
		}
		return list3;
	}

	protected override void CGCFEGAGNJK()
	{
		base.CGCFEGAGNJK();
	}

	protected override void GMCLLBHDDGA()
	{
		ResUtils.PDMNIFOLHCD(ResUtils.HALJBLCHNNH.Deleted);
		foreach (DMKMMCGGAKC item in CCCLIPJNIPN)
		{
			ResUtils.FGEGOENLNND(item, ResUtils.HALJBLCHNNH.Deleted);
		}
		LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
		foreach (OKEHCODINGJ item2 in LKPKEOCIFAI.OOBIKNFMOIL.GetList())
		{
			ResUtils.CKECBFIMIAE(item2, ResUtils.HALJBLCHNNH.Deleted);
		}
		if (IHFGDHGIMHD)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(104322));
		}
		base.GMCLLBHDDGA();
	}

	private unsafe string CNLHNBMHPNB(DMKMMCGGAKC IHOFADGHMLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: Unknown opcode: 0xEE*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ != /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0022: Read out of bounds.*/;
	}

	public override void EALIIENGOPM()
	{
		base.EALIIENGOPM();
		ResUtils.PDMNIFOLHCD(ResUtils.HALJBLCHNNH.Deleting);
		foreach (DMKMMCGGAKC item in CCCLIPJNIPN)
		{
			ResUtils.FGEGOENLNND(item, ResUtils.HALJBLCHNNH.Deleting);
		}
		LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
		foreach (OKEHCODINGJ item2 in LKPKEOCIFAI.OOBIKNFMOIL.GetList())
		{
			ResUtils.CKECBFIMIAE(item2, ResUtils.HALJBLCHNNH.Deleting);
		}
	}

	public override void LPGHBBNLIFA()
	{
		if (IHFGDHGIMHD)
		{
			OLEKLGOMEEK.Enqueue(new MIEDADLBNNJ(this, HOMJKCMHFCE.OEFJKLGKDEC(104320)));
		}
		OLEKLGOMEEK.Enqueue(new GGDLPHDOJLF(this));
		OLEKLGOMEEK.Enqueue(new LHBLEHIJOPA(this));
		OLEKLGOMEEK.Enqueue(new GOCKJEJKIDO(this));
	}

	public List<string> ENAEMEOIBJM()
	{
		List<string> list = HJKEJOAHJMN.AMKCKOJFGLI();
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		string mKPLGHLIBOA = FFHMEDHDOCG.MKPLGHLIBOA;
		List<string> list2 = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(Path.Combine(path, mKPLGHLIBOA, list.get_Item(i)).TrimEnd('/'));
		}
		return list2;
	}

	public List<string> COHLPPEIEBK()
	{
		List<string> list = new List<string>();
		LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
		List<OKEHCODINGJ> list2 = LKPKEOCIFAI.OOBIKNFMOIL.GetList();
		List<string> list3 = new List<string>();
		foreach (OKEHCODINGJ item in list2)
		{
			if (item.PAPJDGEPNMB == 4 || ((item.PAPJDGEPNMB == 3 || item.PAPJDGEPNMB == 2 || item.PAPJDGEPNMB == 1) && !ResUtils.JPDAPBAGOOJ(item)))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(item.OFEDDAGDKCK))
			{
				List<string> list4 = HJKEJOAHJMN.FAKPCBHHFKF(item.OFEDDAGDKCK);
				if (list4 != null)
				{
					list3.AddRange(list4);
				}
			}
			if (!string.IsNullOrEmpty(item.DOBALGKGNCM))
			{
				List<string> list5 = HJKEJOAHJMN.FAKPCBHHFKF(item.DOBALGKGNCM);
				if (list5 != null)
				{
					list3.AddRange(list5);
				}
			}
		}
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		string mKPLGHLIBOA = FFHMEDHDOCG.MKPLGHLIBOA;
		List<string> list6 = new List<string>();
		for (int i = 0; i < list3.Count; i++)
		{
			string[] array = list3.get_Item(i).Split(';');
			if (array.Length >= 2)
			{
				list.Add(array[0]);
				for (int j = 1; j < array.Length; j++)
				{
					string path2 = array[j].Replace("\\", "/");
					list6.Add(Path.Combine(path, mKPLGHLIBOA, path2).TrimEnd('/'));
				}
			}
		}
		return list6;
	}

	private string HCCMOBCGMGA()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public override FHLNDCEFOHF.FGEDBGBBLHL AKAPNCDMPOJ()
	{
		if (HJKEJOAHJMN == null)
		{
			return null;
		}
		List<string> list = IJJDLEJKPBG();
		List<string> collection = ENAEMEOIBJM();
		List<string> collection2 = COHLPPEIEBK();
		List<string> list2 = new List<string>();
		list2.AddRange(collection);
		list2.AddRange(collection2);
		return new FHLNDCEFOHF.FGEDBGBBLHL(list.ToArray(), list2.ToArray());
	}
}
