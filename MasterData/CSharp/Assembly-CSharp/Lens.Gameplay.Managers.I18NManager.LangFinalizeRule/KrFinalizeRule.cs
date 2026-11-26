using System.Text.RegularExpressions;
using Lens.Framework.Core;

namespace Lens.Gameplay.Managers.I18NManager.LangFinalizeRule;

public class KrFinalizeRule : Singleton<KrFinalizeRule>, ILangFinalizeRule
{
	private static readonly Regex s_HppRegex = new Regex("(.)\\|hpp\\(([^,]+),\\s*([^)]+)\\)");

	private static readonly Regex s_ShppRegex = new Regex("(.)\\|shpp\\(([^,]+),\\s*([^)]+)\\)");

	private static readonly MatchEvaluator s_HppEvaluator = (Match match) =>
	{
		char lastChar = match.Groups.get_Item(1).Value.get_Chars(0);
		bool flag = HasFinalConsonant(lastChar);
		string value = match.Groups.get_Item(flag ? 2 : 3).Value;
		return lastChar + value;
	};

	private static readonly MatchEvaluator s_ShppEvaluator = (Match match) =>
	{
		char lastChar = match.Groups.get_Item(1).Value.get_Chars(0);
		bool flag = HasSpecialFinalConsonant(lastChar);
		string value = match.Groups.get_Item(flag ? 2 : 3).Value;
		return lastChar + value;
	};

	public bool IsNeedFinalize(string formatted)
	{
		return formatted.IndexOf('|') > 0;
	}

	public string ProcessFinalizeText(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		input = s_HppRegex.Replace(input, s_HppEvaluator);
		input = s_ShppRegex.Replace(input, s_ShppEvaluator);
		return input;
	}

	private static bool HasFinalConsonant(char lastChar)
	{
		int num = lastChar - 44032;
		if ((uint)num >= 11172u)
		{
			return false;
		}
		return num % 28 != 0;
	}

	private static bool HasSpecialFinalConsonant(char lastChar)
	{
		int num = lastChar - 44032;
		if ((uint)num >= 11172u)
		{
			return false;
		}
		int num2 = num % 28;
		if (num2 != 0)
		{
			return num2 != 8;
		}
		return false;
	}
}
