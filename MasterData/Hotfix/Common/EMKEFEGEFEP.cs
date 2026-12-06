using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class EMKEFEGEFEP
{
	public enum DACIEMAHFCE
	{
		LB = 10,
		RB = 11,
		NOT = 20,
		PS = 21,
		NS = 22,
		TAN = 23,
		ATAN = 24,
		MUL = 30,
		DIV = 31,
		MOD = 32,
		ADD = 40,
		SUB = 41,
		LT = 50,
		LE = 51,
		GT = 52,
		GE = 53,
		ET = 60,
		UT = 61,
		AND = 70,
		OR = 71,
		CA = 80,
		END = 255,
		ERR = 256
	}

	public class PPNJPKDPFIH
	{
		[CompilerGenerated]
		private DACIEMAHFCE GGIBMDEDJKI__BackingField;

		[CompilerGenerated]
		private string NEEBBMGPBFL__BackingField;

		public DACIEMAHFCE NLCEOGLCJCH
		{
			[CompilerGenerated]
			get
			{
				return GGIBMDEDJKI__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GGIBMDEDJKI__BackingField = value;
			}
		}

		public string DNKINNAGKKE
		{
			[CompilerGenerated]
			get
			{
				return NEEBBMGPBFL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				NEEBBMGPBFL__BackingField = value;
			}
		}

		public static int HOMHKOBOGIA(DACIEMAHFCE PPAACPAHGHO, DACIEMAHFCE BLGFANLBNJK)
		{
			if (PPAACPAHGHO == BLGFANLBNJK)
			{
				return 0;
			}
			if (PPAACPAHGHO >= DACIEMAHFCE.MUL && PPAACPAHGHO <= DACIEMAHFCE.MOD && BLGFANLBNJK >= DACIEMAHFCE.MUL && BLGFANLBNJK <= DACIEMAHFCE.MOD)
			{
				return 0;
			}
			if (PPAACPAHGHO >= DACIEMAHFCE.ADD && PPAACPAHGHO <= DACIEMAHFCE.SUB && BLGFANLBNJK >= DACIEMAHFCE.ADD && BLGFANLBNJK <= DACIEMAHFCE.SUB)
			{
				return 0;
			}
			if (PPAACPAHGHO >= DACIEMAHFCE.LT && PPAACPAHGHO <= DACIEMAHFCE.GE && BLGFANLBNJK >= DACIEMAHFCE.LT && BLGFANLBNJK <= DACIEMAHFCE.GE)
			{
				return 0;
			}
			if (PPAACPAHGHO >= DACIEMAHFCE.ET && PPAACPAHGHO <= DACIEMAHFCE.UT && BLGFANLBNJK >= DACIEMAHFCE.ET && BLGFANLBNJK <= DACIEMAHFCE.UT)
			{
				return 0;
			}
			if (PPAACPAHGHO >= DACIEMAHFCE.TAN && PPAACPAHGHO <= DACIEMAHFCE.ATAN && BLGFANLBNJK >= DACIEMAHFCE.TAN && BLGFANLBNJK <= DACIEMAHFCE.ATAN)
			{
				return 0;
			}
			if (PPAACPAHGHO < BLGFANLBNJK)
			{
				return 1;
			}
			return -1;
		}

		public static string JCCAKPOLDDB(string BIEHEFLKOIM, string EKMMPLAMKFN, ref int HCIKCPOOPBK)
		{
			switch (BIEHEFLKOIM)
			{
			case "<":
				if (EKMMPLAMKFN.Substring(HCIKCPOOPBK, 2) == "<=")
				{
					HCIKCPOOPBK++;
					return "<=";
				}
				if (EKMMPLAMKFN.Substring(HCIKCPOOPBK, 2) == "<>")
				{
					HCIKCPOOPBK++;
					return "<>";
				}
				return "<";
			case ">":
				if (EKMMPLAMKFN.Substring(HCIKCPOOPBK, 2) == ">=")
				{
					HCIKCPOOPBK++;
					return ">=";
				}
				return ">";
			case "t":
				if (EKMMPLAMKFN.Substring(HCIKCPOOPBK, 3) == "tan")
				{
					HCIKCPOOPBK += 2;
					return "tan";
				}
				return "error";
			case "a":
				if (EKMMPLAMKFN.Substring(HCIKCPOOPBK, 4) == "atan")
				{
					HCIKCPOOPBK += 3;
					return "atan";
				}
				return "error";
			default:
				return BIEHEFLKOIM;
			}
		}

		public PPNJPKDPFIH(DACIEMAHFCE PAPJDGEPNMB, string IMBDBDFDNLH)
		{
			NLCEOGLCJCH = PAPJDGEPNMB;
			DNKINNAGKKE = IMBDBDFDNLH;
		}

		public static DACIEMAHFCE LIPBCPNNDMF(string ELNIHDCOLPJ)
		{
			return ELNIHDCOLPJ switch
			{
				"!" => DACIEMAHFCE.NOT, 
				"+" => DACIEMAHFCE.ADD, 
				"-" => DACIEMAHFCE.SUB, 
				"*" => DACIEMAHFCE.MUL, 
				"/" => DACIEMAHFCE.DIV, 
				"%" => DACIEMAHFCE.MOD, 
				"<" => DACIEMAHFCE.LT, 
				">" => DACIEMAHFCE.GT, 
				"<=" => DACIEMAHFCE.LE, 
				">=" => DACIEMAHFCE.GE, 
				"<>" => DACIEMAHFCE.UT, 
				"=" => DACIEMAHFCE.ET, 
				"&" => DACIEMAHFCE.AND, 
				"|" => DACIEMAHFCE.OR, 
				"," => DACIEMAHFCE.CA, 
				"@" => DACIEMAHFCE.END, 
				"tan" => DACIEMAHFCE.TAN, 
				"atan" => DACIEMAHFCE.ATAN, 
				_ => DACIEMAHFCE.ERR, 
			};
		}

		public static bool APBOLGPGNPH(ref Stack<object> PEAPNNGJCBM, ref Stack<PPNJPKDPFIH> LNCOIHBHCCJ, string HCLIKDMOJEI)
		{
			if (HCLIKDMOJEI != "")
			{
				return true;
			}
			object obj = PEAPNNGJCBM.Peek();
			if (obj is EMKEFEGEFEP)
			{
				if (LNCOIHBHCCJ.Peek().NLCEOGLCJCH != DACIEMAHFCE.LB)
				{
					return true;
				}
				return false;
			}
			if (((PPNJPKDPFIH)obj).NLCEOGLCJCH == DACIEMAHFCE.RB)
			{
				return true;
			}
			return false;
		}

		public static DACIEMAHFCE LIPBCPNNDMF(string ELNIHDCOLPJ, bool BILLFACOINM)
		{
			switch (ELNIHDCOLPJ)
			{
			case "!":
				return DACIEMAHFCE.NOT;
			case "+":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.PS;
				}
				return DACIEMAHFCE.ADD;
			case "-":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.NS;
				}
				return DACIEMAHFCE.SUB;
			case "*":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.MUL;
			case "/":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.DIV;
			case "%":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.MOD;
			case "<":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.LT;
			case ">":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.GT;
			case "<=":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.LE;
			case ">=":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.GE;
			case "<>":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.UT;
			case "=":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.ET;
			case "&":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.AND;
			case "|":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.OR;
			case ",":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.CA;
			case "@":
				if (!BILLFACOINM)
				{
					return DACIEMAHFCE.ERR;
				}
				return DACIEMAHFCE.END;
			default:
				return DACIEMAHFCE.ERR;
			}
		}
	}

	public class CLBLBKGLKNJ
	{
		private Stack<object> LCHJBGMELBC = new Stack<object>();

		private string FBOCNOEJPCK;

		private List<string> JFKECPKOFEK = new List<string>(new string[17]
		{
			"(", "tan", ")", "atan", "!", "*", "/", "%", "+", "-",
			"<", ">", "=", "&", "|", ",", "@"
		});

		public Stack<object> CLJOAHODPHN => LCHJBGMELBC;

		public string FLBCIMJMOBH
		{
			get
			{
				if (FBOCNOEJPCK == null)
				{
					foreach (object item in CLJOAHODPHN)
					{
						if (item is EMKEFEGEFEP)
						{
							FBOCNOEJPCK = string.Concat(FBOCNOEJPCK, ((EMKEFEGEFEP)item).DNKINNAGKKE, ",");
						}
						if (item is PPNJPKDPFIH)
						{
							FBOCNOEJPCK = FBOCNOEJPCK + ((PPNJPKDPFIH)item).DNKINNAGKKE + ",";
						}
					}
				}
				return FBOCNOEJPCK;
			}
		}

		private bool DPAACEIKIAN(string GOLBJICPKEE)
		{
			string text = "";
			for (int i = 0; i < GOLBJICPKEE.Length; i++)
			{
				string text2 = GOLBJICPKEE.Substring(i, 1);
				if ("\"'#".Contains(text2))
				{
					text = ((!text.Contains(text2)) ? (text + text2) : text.Remove(text.IndexOf(text2), 1));
				}
				else
				{
					if (!"()".Contains(text2))
					{
						continue;
					}
					if (text2 == "(")
					{
						text += text2;
					}
					else if (text2 == ")")
					{
						if (!text.Contains("("))
						{
							return false;
						}
						text = text.Remove(text.IndexOf("("), 1);
					}
				}
			}
			return text == "";
		}

		public bool MCJIKJFDIIN(string GOLBJICPKEE)
		{
			LCHJBGMELBC.Clear();
			if (GOLBJICPKEE.Trim() == "")
			{
				return false;
			}
			if (!DPAACEIKIAN(GOLBJICPKEE))
			{
				return false;
			}
			Stack<object> stack = new Stack<object>();
			Stack<PPNJPKDPFIH> stack2 = new Stack<PPNJPKDPFIH>();
			DACIEMAHFCE dACIEMAHFCE = DACIEMAHFCE.ERR;
			string text = "";
			string text2 = "";
			int num = 0;
			num = MCPEBFBINMJ(GOLBJICPKEE, "");
			GOLBJICPKEE += "@";
			while (true)
			{
				num = MCPEBFBINMJ(GOLBJICPKEE, "");
				text = GOLBJICPKEE.Substring(0, num).Trim();
				text2 = GOLBJICPKEE.Substring(num, 1);
				if (text != "")
				{
					stack.Push(new EMKEFEGEFEP(text, text));
				}
				switch (text2)
				{
				case "(":
					stack2.Push(new PPNJPKDPFIH(DACIEMAHFCE.LB, "("));
					GOLBJICPKEE = GOLBJICPKEE.Substring(num + 1).Trim();
					continue;
				case ")":
					while (stack2.Count > 0)
					{
						if (stack2.Peek().NLCEOGLCJCH != DACIEMAHFCE.LB)
						{
							stack.Push(stack2.Pop());
							continue;
						}
						stack2.Pop();
						break;
					}
					GOLBJICPKEE = GOLBJICPKEE.Substring(num + 1).Trim();
					continue;
				default:
					text2 = PPNJPKDPFIH.JCCAKPOLDDB(text2, GOLBJICPKEE, ref num);
					dACIEMAHFCE = PPNJPKDPFIH.LIPBCPNNDMF(text2);
					if (stack2.Count == 0 || stack2.Peek().NLCEOGLCJCH == DACIEMAHFCE.LB)
					{
						stack2.Push(new PPNJPKDPFIH(dACIEMAHFCE, text2));
						GOLBJICPKEE = GOLBJICPKEE.Substring(num + 1).Trim();
						continue;
					}
					if (PPNJPKDPFIH.HOMHKOBOGIA(dACIEMAHFCE, stack2.Peek().NLCEOGLCJCH) > 0)
					{
						stack2.Push(new PPNJPKDPFIH(dACIEMAHFCE, text2));
					}
					else
					{
						while (stack2.Count > 0)
						{
							if (PPNJPKDPFIH.HOMHKOBOGIA(dACIEMAHFCE, stack2.Peek().NLCEOGLCJCH) <= 0 && stack2.Peek().NLCEOGLCJCH != DACIEMAHFCE.LB)
							{
								stack.Push(stack2.Pop());
								if (stack2.Count == 0)
								{
									stack2.Push(new PPNJPKDPFIH(dACIEMAHFCE, text2));
									break;
								}
								continue;
							}
							stack2.Push(new PPNJPKDPFIH(dACIEMAHFCE, text2));
							break;
						}
					}
					GOLBJICPKEE = GOLBJICPKEE.Substring(num + 1).Trim();
					continue;
				case "@":
					break;
				}
				break;
			}
			while (stack2.Count > 0)
			{
				stack.Push(stack2.Pop());
			}
			while (stack.Count > 0)
			{
				LCHJBGMELBC.Push(stack.Pop());
			}
			return true;
		}

		private int MCPEBFBINMJ(string GOLBJICPKEE, string GJPBBIAPAHL)
		{
			string text = "";
			for (int i = 0; i < GOLBJICPKEE.Length; i++)
			{
				char c = GOLBJICPKEE.get_Chars(i);
				if ("\"'#".Contains(c))
				{
					text = ((!text.Contains(c)) ? (text + c) : text.Remove(text.IndexOf(c), 1));
				}
				if (!(text == ""))
				{
					continue;
				}
				if (GJPBBIAPAHL.Length == 1 && GJPBBIAPAHL.get_Chars(0) == c)
				{
					return i;
				}
				for (int j = 0; j < JFKECPKOFEK.Count; j++)
				{
					if (JFKECPKOFEK.get_Item(j).Contains(c))
					{
						return i;
					}
				}
			}
			return -1;
		}

		public object NNANHFAGKBI()
		{
			if (LCHJBGMELBC.Count == 0)
			{
				return null;
			}
			object result = null;
			Stack<EMKEFEGEFEP> stack = new Stack<EMKEFEGEFEP>();
			new Stack<object>();
			foreach (object item in LCHJBGMELBC)
			{
				if (item is EMKEFEGEFEP)
				{
					stack.Push((EMKEFEGEFEP)item);
					continue;
				}
				switch (((PPNJPKDPFIH)item).NLCEOGLCJCH)
				{
				case DACIEMAHFCE.MUL:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					EMKEFEGEFEP eMKEFEGEFEP2 = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE) && FEEHMBCEHGB(eMKEFEGEFEP2.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, double.Parse(eMKEFEGEFEP2.DNKINNAGKKE.ToString()) * double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString())));
						break;
					}
					throw new Exception("乘运算的两个操作数必须均为数字");
				}
				case DACIEMAHFCE.DIV:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					EMKEFEGEFEP eMKEFEGEFEP2 = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE) && FEEHMBCEHGB(eMKEFEGEFEP2.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, double.Parse(eMKEFEGEFEP2.DNKINNAGKKE.ToString()) / double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString())));
						break;
					}
					throw new Exception("除运算的两个操作数必须均为数字");
				}
				case DACIEMAHFCE.MOD:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					EMKEFEGEFEP eMKEFEGEFEP2 = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE) && FEEHMBCEHGB(eMKEFEGEFEP2.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, double.Parse(eMKEFEGEFEP2.DNKINNAGKKE.ToString()) % double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString())));
						break;
					}
					throw new Exception("余运算的两个操作数必须均为数字");
				}
				case DACIEMAHFCE.ADD:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					EMKEFEGEFEP eMKEFEGEFEP2 = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE) && FEEHMBCEHGB(eMKEFEGEFEP2.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, double.Parse(eMKEFEGEFEP2.DNKINNAGKKE.ToString()) + double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString())));
						break;
					}
					throw new Exception("加运算的两个操作数必须均为数字");
				}
				case DACIEMAHFCE.SUB:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					EMKEFEGEFEP eMKEFEGEFEP2 = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE) && FEEHMBCEHGB(eMKEFEGEFEP2.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, double.Parse(eMKEFEGEFEP2.DNKINNAGKKE.ToString()) - double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString())));
						break;
					}
					throw new Exception("减运算的两个操作数必须均为数字");
				}
				case DACIEMAHFCE.TAN:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, Math.Tan(double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString()) * Math.PI / 180.0)));
						break;
					}
					throw new Exception("正切运算的1个操作数必须均为角度数字");
				}
				case DACIEMAHFCE.ATAN:
				{
					EMKEFEGEFEP eMKEFEGEFEP = stack.Pop();
					if (FEEHMBCEHGB(eMKEFEGEFEP.DNKINNAGKKE))
					{
						stack.Push(new EMKEFEGEFEP(DMDPJBAMDKF.NUMBER, Math.Atan(double.Parse(eMKEFEGEFEP.DNKINNAGKKE.ToString()))));
						break;
					}
					throw new Exception("反正切运算的1个操作数必须均为数字");
				}
				}
			}
			if (stack.Count == 1)
			{
				result = stack.Pop().DNKINNAGKKE;
			}
			return result;
		}
	}

	[CompilerGenerated]
	private DMDPJBAMDKF GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private string OKCJANNEIFN__BackingField;

	[CompilerGenerated]
	private object NEEBBMGPBFL__BackingField;

	public DMDPJBAMDKF NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public string OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OKCJANNEIFN__BackingField = value;
		}
	}

	public object DNKINNAGKKE
	{
		[CompilerGenerated]
		get
		{
			return NEEBBMGPBFL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NEEBBMGPBFL__BackingField = value;
		}
	}

	public static bool IIBBBPPJPPL(object IMBDBDFDNLH)
	{
		DateTime result;
		return DateTime.TryParse(IMBDBDFDNLH.ToString(), out result);
	}

	public EMKEFEGEFEP(string PAHFIPHCKLH, object IMBDBDFDNLH)
	{
		NLCEOGLCJCH = DMFOKAKPAIL(PAHFIPHCKLH);
		DNKINNAGKKE = IMBDBDFDNLH;
	}

	public static DMDPJBAMDKF DMFOKAKPAIL(string PAHFIPHCKLH)
	{
		if (PAHFIPHCKLH.IndexOf("(") > -1)
		{
			return DMDPJBAMDKF.FUNC;
		}
		if (FEEHMBCEHGB(PAHFIPHCKLH))
		{
			return DMDPJBAMDKF.NUMBER;
		}
		if (IIBBBPPJPPL(PAHFIPHCKLH))
		{
			return DMDPJBAMDKF.DATE;
		}
		return DMDPJBAMDKF.STRING;
	}

	public static bool FEEHMBCEHGB(object IMBDBDFDNLH)
	{
		double result;
		return double.TryParse(IMBDBDFDNLH.ToString(), out result);
	}

	public EMKEFEGEFEP(DMDPJBAMDKF PAPJDGEPNMB, object IMBDBDFDNLH)
	{
		NLCEOGLCJCH = PAPJDGEPNMB;
		DNKINNAGKKE = IMBDBDFDNLH;
	}
}
