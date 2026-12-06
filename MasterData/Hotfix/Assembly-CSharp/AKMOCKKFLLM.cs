using System.Collections.Generic;
using System.Text.RegularExpressions;
using GF2.Data;

public static class AKMOCKKFLLM
{
	private static bool EGLFDADLBBL(char EPCMFJADIGC)
	{
		if (EPCMFJADIGC != '+' && EPCMFJADIGC != '-' && EPCMFJADIGC != '*')
		{
			return EPCMFJADIGC == '/';
		}
		return true;
	}

	private static string KCBBEAKNPGC(string AJKMGHMPGPO)
	{
		Stack<char> stack = new Stack<char>();
		ELIHHGPPLDO eLIHHGPPLDO = ELIHHGPPLDO.KCACOICILOO;
		ELIHHGPPLDO eLIHHGPPLDO2 = ELIHHGPPLDO.KCACOICILOO;
		for (int i = 0; i < AJKMGHMPGPO.Length; i++)
		{
			char c = AJKMGHMPGPO.get_Chars(i);
			if (char.IsDigit(c) || c == '.')
			{
				eLIHHGPPLDO2 = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO2, c);
				continue;
			}
			if (eLIHHGPPLDO2.LFBGOBBCKDE > 0)
			{
				eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO2, ' '));
				eLIHHGPPLDO2 = ELIHHGPPLDO.KCACOICILOO;
			}
			switch (c)
			{
			case '(':
				stack.Push(c);
				continue;
			case ')':
				while (stack.Peek() != '(')
				{
					eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, stack.Pop() + " ");
				}
				stack.Pop();
				continue;
			}
			if (EGLFDADLBBL(c))
			{
				while (stack.Count > 0 && CNLBKGBILBK(stack.Peek()) >= CNLBKGBILBK(c))
				{
					eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, stack.Pop() + " ");
				}
				stack.Push(c);
			}
		}
		if (eLIHHGPPLDO2.LFBGOBBCKDE > 0)
		{
			eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO2, ' '));
		}
		while (stack.Count > 0)
		{
			eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, stack.Pop() + " ");
		}
		return eLIHHGPPLDO.ToString().Trim();
	}

	private static int CNLBKGBILBK(char EPCMFJADIGC)
	{
		switch (EPCMFJADIGC)
		{
		case '+':
		case '-':
			return 1;
		case '*':
		case '/':
			return 2;
		default:
			return 0;
		}
	}

	private static string ACODBLFJFBK(string AJKMGHMPGPO, BDMBBEEBBJP IMJEPJKHLDA, BDMBBEEBBJP NDAJIJLLPDN, BDMBBEEBBJP IEELGIJIDAL, float ICFNDMKPDND, float[] BLBAOLKJKLI)
	{
		string[] array = Regex.Split(AJKMGHMPGPO, "([*\\/\\+\\-\\(\\)])");
		ELIHHGPPLDO eLIHHGPPLDO = ELIHHGPPLDO.KCACOICILOO;
		string[] array2 = array;
		foreach (string text in array2)
		{
			BDMBBEEBBJP bDMBBEEBBJP = IEELGIJIDAL;
			switch (text)
			{
			case "damage":
				eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, ICFNDMKPDND);
				continue;
			case "A":
				if (BLBAOLKJKLI.Length >= 1)
				{
					eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, BLBAOLKJKLI[0]);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("公式传参错误 没有A");
				}
				continue;
			case "B":
				if (BLBAOLKJKLI.Length >= 2)
				{
					eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, BLBAOLKJKLI[1]);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("公式传参错误 没有B");
				}
				continue;
			}
			if (text.Contains("."))
			{
				string[] array3 = text.Split('.');
				if (array3.Length == 2)
				{
					switch (array3[0])
					{
					case "target":
						bDMBBEEBBJP = IEELGIJIDAL;
						break;
					case "source":
						bDMBBEEBBJP = IMJEPJKHLDA;
						break;
					case "attacker":
						bDMBBEEBBJP = NDAJIJLLPDN;
						break;
					}
				}
				string text2 = array3[1];
				if (text2 == "hp")
				{
					eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, bDMBBEEBBJP.JMJGDAGECHD(DevelopProperty.Hp));
				}
				else
				{
					eLIHHGPPLDO = ((!(text2 == "maxhp")) ? ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, 0) : ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, bDMBBEEBBJP.JMJGDAGECHD(DevelopProperty.MaxHp)));
				}
			}
			else
			{
				eLIHHGPPLDO = ELIHHGPPLDO.PFGINIDOEPH(eLIHHGPPLDO, text);
			}
		}
		return eLIHHGPPLDO.ToString();
	}

	private static float JGGNILHFDEB(string CMJFNFFDBIH)
	{
		Stack<float> stack = new Stack<float>();
		string[] array = CMJFNFFDBIH.Split(' ');
		foreach (string text in array)
		{
			if (float.TryParse(text, out var result))
			{
				stack.Push(result);
				continue;
			}
			float num = stack.Pop();
			float num2 = stack.Pop();
			switch (text)
			{
			case "+":
				stack.Push(num2 + num);
				break;
			case "-":
				stack.Push(num2 - num);
				break;
			case "*":
				stack.Push(num2 * num);
				break;
			case "/":
				stack.Push(num2 / num);
				break;
			}
		}
		return stack.Pop();
	}

	public static float MCIDPLMKEHI(string AJKMGHMPGPO, BDMBBEEBBJP IMJEPJKHLDA, BDMBBEEBBJP NDAJIJLLPDN, BDMBBEEBBJP IEELGIJIDAL, float ICFNDMKPDND, float[] BLBAOLKJKLI)
	{
		return JGGNILHFDEB(KCBBEAKNPGC(ACODBLFJFBK(AJKMGHMPGPO, IMJEPJKHLDA, NDAJIJLLPDN, IEELGIJIDAL, ICFNDMKPDND, BLBAOLKJKLI)));
	}
}
