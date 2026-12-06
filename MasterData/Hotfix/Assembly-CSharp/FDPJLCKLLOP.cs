using System;
using System.Collections.Generic;
using System.Text;

public class FDPJLCKLLOP
{
	private char[] EJAPKFKLGAL;

	private int JKGKBGCPPDN;

	private int NNCJCHKIPFJ;

	private BFGDHFJBNEA IIHMKDNGOAA;

	private static string ABHEPMHILML(char[] EFBNCCHMFCE, int JKGKBGCPPDN, int HIBJHKBGELE, int[] LLMIPOFIFOC)
	{
		StringBuilder stringBuilder = null;
		int num = HIBJHKBGELE;
		for (int i = HIBJHKBGELE; i < JKGKBGCPPDN; i++)
		{
			switch ((char)(ushort)(EFBNCCHMFCE[i] & 0xFF))
			{
			case '"':
				LLMIPOFIFOC[0] = i + 1;
				if (stringBuilder != null)
				{
					if (i - 1 > num)
					{
						stringBuilder.Append(new string(EFBNCCHMFCE, num, i - 1 - num));
					}
					return stringBuilder.ToString();
				}
				return new string(EFBNCCHMFCE, HIBJHKBGELE, i - HIBJHKBGELE);
			case '\\':
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				if (i > num)
				{
					stringBuilder.Append(new string(EFBNCCHMFCE, num, i - num));
				}
				i++;
				if (i < JKGKBGCPPDN)
				{
					switch ((char)(ushort)(EFBNCCHMFCE[i] & 0xFF))
					{
					case '\\':
						stringBuilder.Append('\\');
						break;
					case '"':
						stringBuilder.Append('"');
						break;
					case '/':
						stringBuilder.Append('/');
						break;
					case 'b':
						stringBuilder.Append('\b');
						break;
					case 'f':
						stringBuilder.Append('\f');
						break;
					case 'n':
						stringBuilder.Append('\n');
						break;
					case 'r':
						stringBuilder.Append('\r');
						break;
					case 't':
						stringBuilder.Append('\t');
						break;
					case 'u':
						throw new Exception("parse string/unicode escape not supported");
					}
					num = i + 1;
					break;
				}
				throw new Exception("parse string/escape error");
			}
		}
		throw new Exception("parse string/illegal end");
	}

	private BFGDHFJBNEA MICNCDIEKDK(char[] EJAPKFKLGAL, int JKGKBGCPPDN, int HIBJHKBGELE, int[] LLMIPOFIFOC)
	{
		for (int i = HIBJHKBGELE; i < JKGKBGCPPDN; i++)
		{
			switch ((char)(ushort)(EJAPKFKLGAL[i] & 0xFF))
			{
			case '-':
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return new BFGDHFJBNEA(EDPCBECLFOM(EJAPKFKLGAL, JKGKBGCPPDN, i, LLMIPOFIFOC));
			case '"':
				return new BFGDHFJBNEA(ABHEPMHILML(EJAPKFKLGAL, JKGKBGCPPDN, i + 1, LLMIPOFIFOC));
			case '[':
				return HCHDBGMGEHC(EJAPKFKLGAL, JKGKBGCPPDN, i + 1, LLMIPOFIFOC);
			case ']':
				LLMIPOFIFOC[0] = i;
				return null;
			case '{':
				return FFOJIONINHI(EJAPKFKLGAL, JKGKBGCPPDN, i + 1, LLMIPOFIFOC);
			case 'n':
				if (i + 3 < JKGKBGCPPDN)
				{
					return null;
				}
				throw new Exception("parse null");
			case 't':
				if (i + 3 < JKGKBGCPPDN)
				{
					return new BFGDHFJBNEA(true);
				}
				throw new Exception("parse true");
			case 'f':
				if (i + 4 < JKGKBGCPPDN)
				{
					return new BFGDHFJBNEA(false);
				}
				throw new Exception("parse false");
			case ',':
				throw new Exception("illegal ',' position");
			case '\n':
				NNCJCHKIPFJ++;
				break;
			}
		}
		return null;
	}

	public static BFGDHFJBNEA LIOAKEPEPNH(string JIGPDLGDGBB)
	{
		return new FDPJLCKLLOP(JIGPDLGDGBB.ToCharArray()).MCJIKJFDIIN();
	}

	private BFGDHFJBNEA FFOJIONINHI(char[] EJAPKFKLGAL, int JKGKBGCPPDN, int HIBJHKBGELE, int[] LLMIPOFIFOC)
	{
		Dictionary<string, BFGDHFJBNEA> dictionary = new Dictionary<string, BFGDHFJBNEA>();
		string key = null;
		int i = HIBJHKBGELE;
		int[] array = new int[1];
		bool flag = false;
		while (i < JKGKBGCPPDN)
		{
			for (; i < JKGKBGCPPDN; i++)
			{
				switch ((char)(ushort)(EJAPKFKLGAL[i] & 0xFF))
				{
				case '"':
					break;
				case '}':
					LLMIPOFIFOC[0] = i + 1;
					return new BFGDHFJBNEA(dictionary);
				case ':':
					throw new Exception("illegal ':' position");
				default:
					continue;
				}
				key = ABHEPMHILML(EJAPKFKLGAL, JKGKBGCPPDN, i + 1, array);
				i = array[0];
				flag = true;
				break;
			}
			if (!flag)
			{
				throw new Exception("key not found");
			}
			flag = false;
			for (; i < JKGKBGCPPDN; i++)
			{
				switch ((char)(ushort)(EJAPKFKLGAL[i] & 0xFF))
				{
				case ':':
					break;
				case '}':
					throw new Exception("illegal '}' position");
				case '\n':
					NNCJCHKIPFJ++;
					continue;
				default:
					continue;
				}
				flag = true;
				i++;
				break;
			}
			if (!flag)
			{
				throw new Exception("':' not found");
			}
			BFGDHFJBNEA value = MICNCDIEKDK(EJAPKFKLGAL, JKGKBGCPPDN, i, array);
			i = array[0];
			dictionary.Add(key, value);
			for (; i < JKGKBGCPPDN; i++)
			{
				switch ((char)(ushort)(EJAPKFKLGAL[i] & 0xFF))
				{
				case '}':
					LLMIPOFIFOC[0] = i + 1;
					return new BFGDHFJBNEA(dictionary);
				case '\n':
					NNCJCHKIPFJ++;
					continue;
				default:
					continue;
				case ',':
					break;
				}
				break;
			}
			i++;
		}
		throw new Exception("illegal end of ParseObject");
	}

	public static double EDPCBECLFOM(char[] EFBNCCHMFCE, int JKGKBGCPPDN, int HIBJHKBGELE, int[] LLMIPOFIFOC)
	{
		int i = HIBJHKBGELE;
		bool flag = false;
		bool flag2 = false;
		double num = 0.0;
		char c = (char)(EFBNCCHMFCE[i] & 0xFF);
		if (c == '-')
		{
			flag = true;
			i++;
		}
		for (; i < JKGKBGCPPDN; i++)
		{
			switch ((char)(ushort)(EFBNCCHMFCE[i] & 0xFF))
			{
			case '0':
				num *= 10.0;
				continue;
			case '1':
				num = num * 10.0 + 1.0;
				continue;
			case '2':
				num = num * 10.0 + 2.0;
				continue;
			case '3':
				num = num * 10.0 + 3.0;
				continue;
			case '4':
				num = num * 10.0 + 4.0;
				continue;
			case '5':
				num = num * 10.0 + 5.0;
				continue;
			case '6':
				num = num * 10.0 + 6.0;
				continue;
			case '7':
				num = num * 10.0 + 7.0;
				continue;
			case '8':
				num = num * 10.0 + 8.0;
				continue;
			case '9':
				num = num * 10.0 + 9.0;
				continue;
			case '.':
				flag2 = true;
				i++;
				break;
			}
			break;
		}
		if (flag2)
		{
			for (double num2 = 0.1; i < JKGKBGCPPDN; num2 *= 0.1, i++)
			{
				switch ((char)(ushort)(EFBNCCHMFCE[i] & 0xFF))
				{
				case '1':
					num += num2 * 1.0;
					continue;
				case '2':
					num += num2 * 2.0;
					continue;
				case '3':
					num += num2 * 3.0;
					continue;
				case '4':
					num += num2 * 4.0;
					continue;
				case '5':
					num += num2 * 5.0;
					continue;
				case '6':
					num += num2 * 6.0;
					continue;
				case '7':
					num += num2 * 7.0;
					continue;
				case '8':
					num += num2 * 8.0;
					continue;
				case '9':
					num += num2 * 9.0;
					continue;
				case '0':
					continue;
				}
				break;
			}
		}
		if (flag)
		{
			num = 0.0 - num;
		}
		LLMIPOFIFOC[0] = i;
		return num;
	}

	public BFGDHFJBNEA MCJIKJFDIIN()
	{
		try
		{
			int[] lLMIPOFIFOC = new int[1];
			IIHMKDNGOAA = MICNCDIEKDK(EJAPKFKLGAL, JKGKBGCPPDN, 0, lLMIPOFIFOC);
			return IIHMKDNGOAA;
		}
		catch (Exception ex)
		{
			throw new Exception("json error @line:" + NNCJCHKIPFJ + " / " + ex.Message, ex);
		}
	}

	public FDPJLCKLLOP(char[] JGNMGCDABIN)
	{
		EJAPKFKLGAL = JGNMGCDABIN;
		JKGKBGCPPDN = JGNMGCDABIN.Length;
	}

	public static BFGDHFJBNEA ILCPDBJNHCL(char[] JGNMGCDABIN)
	{
		return new FDPJLCKLLOP(JGNMGCDABIN).MCJIKJFDIIN();
	}

	private BFGDHFJBNEA HCHDBGMGEHC(char[] EJAPKFKLGAL, int JKGKBGCPPDN, int HIBJHKBGELE, int[] LLMIPOFIFOC)
	{
		List<BFGDHFJBNEA> list = new List<BFGDHFJBNEA>();
		int num = HIBJHKBGELE;
		int[] array = new int[1];
		while (num < JKGKBGCPPDN)
		{
			BFGDHFJBNEA bFGDHFJBNEA = MICNCDIEKDK(EJAPKFKLGAL, JKGKBGCPPDN, num, array);
			num = array[0];
			if (bFGDHFJBNEA != null)
			{
				list.Add(bFGDHFJBNEA);
			}
			for (; num < JKGKBGCPPDN; num++)
			{
				switch ((char)(ushort)(EJAPKFKLGAL[num] & 0xFF))
				{
				case ']':
					LLMIPOFIFOC[0] = num + 1;
					return new BFGDHFJBNEA(list);
				case '\n':
					NNCJCHKIPFJ++;
					continue;
				default:
					continue;
				case ',':
					break;
				}
				break;
			}
			num++;
		}
		throw new Exception("illegal end of ParseObject");
	}
}
