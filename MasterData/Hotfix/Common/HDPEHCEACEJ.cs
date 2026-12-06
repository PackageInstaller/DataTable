using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using StringToLambda;

[AKKEFECJKHH]
[DebuggerStepThrough]
[DebuggerDisplay("CurrentPosition = {CurrentPosition}, Source = {Source}")]
public sealed class HDPEHCEACEJ
{
	[CompilerGenerated]
	private string HCKHGAAOBON__BackingField;

	[CompilerGenerated]
	private int POOPPDFIENA__BackingField;

	[CompilerGenerated]
	private int CDGHBHEHFJB__BackingField;

	[CompilerGenerated]
	private char MMECIKCEHDG__BackingField;

	private NMACNIOGHKJ BPCJGFMBELM;

	public string FOGGPDJOKBP
	{
		[CompilerGenerated]
		get
		{
			return HCKHGAAOBON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCKHGAAOBON__BackingField = value;
		}
	}

	public int MICOJKOEJPG
	{
		[CompilerGenerated]
		get
		{
			return POOPPDFIENA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POOPPDFIENA__BackingField = value;
		}
	}

	public int LFBGOBBCKDE
	{
		[CompilerGenerated]
		get
		{
			return CDGHBHEHFJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDGHBHEHFJB__BackingField = value;
		}
	}

	public char FBBOPONOLED
	{
		[CompilerGenerated]
		get
		{
			return MMECIKCEHDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMECIKCEHDG__BackingField = value;
		}
	}

	public NMACNIOGHKJ CFBHDGLIICO => BPCJGFMBELM;

	public static SymbolParseResult LCDPGLOIAGK(string IMJEPJKHLDA)
	{
		HDPEHCEACEJ hDPEHCEACEJ = new HDPEHCEACEJ(IMJEPJKHLDA);
		List<NMACNIOGHKJ> list = new List<NMACNIOGHKJ>();
		NMACNIOGHKJ item;
		do
		{
			item = hDPEHCEACEJ.IBLOJCAEGFG();
			list.Add(item);
		}
		while (item.GPNEDNDNELJ != HJAGEPFGBJC.End);
		return new SymbolParseResult(list);
	}

	public void IKFEKJOELCN(int JFDBEBMJNEE)
	{
		MICOJKOEJPG = JFDBEBMJNEE;
		FBBOPONOLED = ((MICOJKOEJPG < LFBGOBBCKDE) ? FOGGPDJOKBP.get_Chars(MICOJKOEJPG) : '\0');
	}

	public HDPEHCEACEJ(string IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null)
		{
			throw new ArgumentNullException("source");
		}
		FOGGPDJOKBP = IMJEPJKHLDA;
		LFBGOBBCKDE = IMJEPJKHLDA.Length;
		IKFEKJOELCN(0);
	}

	private Exception KDGMKNJIIBN(int HIBJHKBGELE, string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		return new BBIIODLPNGN(string.Format(CultureInfo.CurrentCulture, BBKGLKJHKAJ, FJOHFBDLKDH), HIBJHKBGELE);
	}

	private void AOCINHFCMPA()
	{
		if (!char.IsDigit(FBBOPONOLED))
		{
			throw KDGMKNJIIBN(MICOJKOEJPG, "Digit expected");
		}
	}

	private Exception KDGMKNJIIBN(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		return KDGMKNJIIBN(BPCJGFMBELM.JGHOMMNALCB, BBKGLKJHKAJ, FJOHFBDLKDH);
	}

	public NMACNIOGHKJ IBLOJCAEGFG()
	{
		while (char.IsWhiteSpace(FBBOPONOLED))
		{
			LBJNNELOJIJ();
		}
		int num = MICOJKOEJPG;
		HJAGEPFGBJC iMBDBDFDNLH;
		switch (FBBOPONOLED)
		{
		case '!':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '=')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.ExclamationEqual;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.Exclamation;
			}
			break;
		case '%':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Percent;
			break;
		case '&':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '&')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.DoubleAmphersand;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.Amphersand;
			}
			break;
		case '(':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.OpenParen;
			break;
		case ')':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.CloseParen;
			break;
		case '*':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Asterisk;
			break;
		case '+':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Plus;
			break;
		case ',':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Comma;
			break;
		case '-':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Minus;
			break;
		case '.':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Dot;
			break;
		case '/':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Slash;
			break;
		case ':':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.Colon;
			break;
		case '<':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '=')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.LessThanEqual;
			}
			else if (FBBOPONOLED == '>')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.LessGreater;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.LessThan;
			}
			break;
		case '=':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '=')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.DoubleEqual;
			}
			else if (FBBOPONOLED == '>')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.LambdaPrefix;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.Equal;
			}
			break;
		case '>':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '=')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.GreaterThanEqual;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.GreaterThan;
			}
			break;
		case '?':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '?')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.DoubleQuestion;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.Question;
			}
			break;
		case '[':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.OpenBracket;
			break;
		case ']':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.CloseBracket;
			break;
		case '{':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.OpenBrace;
			break;
		case '}':
			LBJNNELOJIJ();
			iMBDBDFDNLH = HJAGEPFGBJC.CloseBrace;
			break;
		case '|':
			LBJNNELOJIJ();
			if (FBBOPONOLED == '|')
			{
				LBJNNELOJIJ();
				iMBDBDFDNLH = HJAGEPFGBJC.DoubleBar;
			}
			else
			{
				iMBDBDFDNLH = HJAGEPFGBJC.Bar;
			}
			break;
		case '"':
		case '\'':
		{
			char c = FBBOPONOLED;
			do
			{
				LBJNNELOJIJ();
				while (MICOJKOEJPG < LFBGOBBCKDE && FBBOPONOLED != c)
				{
					LBJNNELOJIJ();
				}
				if (MICOJKOEJPG == LFBGOBBCKDE)
				{
					throw KDGMKNJIIBN(MICOJKOEJPG, "Unterminated string literal");
				}
				LBJNNELOJIJ();
			}
			while (FBBOPONOLED == c);
			iMBDBDFDNLH = HJAGEPFGBJC.StringLiteral;
			break;
		}
		default:
			if (char.IsLetter(FBBOPONOLED) || FBBOPONOLED == '@' || FBBOPONOLED == '_')
			{
				do
				{
					LBJNNELOJIJ();
				}
				while (char.IsLetterOrDigit(FBBOPONOLED) || FBBOPONOLED == '_' || FBBOPONOLED == '?');
				iMBDBDFDNLH = HJAGEPFGBJC.Identifier;
			}
			else if (char.IsDigit(FBBOPONOLED))
			{
				iMBDBDFDNLH = HJAGEPFGBJC.IntegerLiteral;
				do
				{
					LBJNNELOJIJ();
				}
				while (char.IsDigit(FBBOPONOLED));
				if (FBBOPONOLED == 'l' || FBBOPONOLED == 'L')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.LongIntegerLiteral;
					LBJNNELOJIJ();
					break;
				}
				if (FBBOPONOLED == 'f' || FBBOPONOLED == 'F')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.SingleRealLiteral;
					LBJNNELOJIJ();
					break;
				}
				if (FBBOPONOLED == 'm' || FBBOPONOLED == 'M')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.DecimalRealLiteral;
					LBJNNELOJIJ();
					break;
				}
				if (FBBOPONOLED == 'd' || FBBOPONOLED == 'D')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.RealLiteral;
					LBJNNELOJIJ();
					break;
				}
				if (FBBOPONOLED == '.')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.RealLiteral;
					LBJNNELOJIJ();
					AOCINHFCMPA();
					do
					{
						LBJNNELOJIJ();
					}
					while (char.IsDigit(FBBOPONOLED));
				}
				if (FBBOPONOLED == 'E' || FBBOPONOLED == 'e')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.RealLiteral;
					LBJNNELOJIJ();
					if (FBBOPONOLED == '+' || FBBOPONOLED == '-')
					{
						LBJNNELOJIJ();
					}
					AOCINHFCMPA();
					do
					{
						LBJNNELOJIJ();
					}
					while (char.IsDigit(FBBOPONOLED));
				}
				if (FBBOPONOLED == 'F' || FBBOPONOLED == 'f')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.SingleRealLiteral;
					LBJNNELOJIJ();
				}
				else if (FBBOPONOLED == 'm' || FBBOPONOLED == 'M')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.DecimalRealLiteral;
					LBJNNELOJIJ();
				}
				else if (FBBOPONOLED == 'd' || FBBOPONOLED == 'D')
				{
					iMBDBDFDNLH = HJAGEPFGBJC.RealLiteral;
					LBJNNELOJIJ();
				}
			}
			else
			{
				if (MICOJKOEJPG != LFBGOBBCKDE)
				{
					throw KDGMKNJIIBN(MICOJKOEJPG, "Syntax error '{0}'", FBBOPONOLED);
				}
				iMBDBDFDNLH = HJAGEPFGBJC.End;
			}
			break;
		}
		BPCJGFMBELM.GPNEDNDNELJ = iMBDBDFDNLH;
		BPCJGFMBELM.ODABMLGKIBL = FOGGPDJOKBP.Substring(num, MICOJKOEJPG - num);
		BPCJGFMBELM.JGHOMMNALCB = num;
		return new NMACNIOGHKJ
		{
			GPNEDNDNELJ = iMBDBDFDNLH,
			ODABMLGKIBL = BPCJGFMBELM.ODABMLGKIBL,
			JGHOMMNALCB = num
		};
	}

	public void LBJNNELOJIJ()
	{
		if (MICOJKOEJPG < LFBGOBBCKDE)
		{
			MICOJKOEJPG++;
		}
		FBBOPONOLED = ((MICOJKOEJPG < LFBGOBBCKDE) ? FOGGPDJOKBP.get_Chars(MICOJKOEJPG) : '\0');
	}
}
