using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class NodeTextCommandParse
{
	public enum Token
	{
		None,
		Number,
		Add,
		Sub,
		Mul,
		Div,
		LParen,
		RParen
	}

	private static readonly List<char> _numberSymbol = new List<char> { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

	private static readonly Dictionary<char, Token> _calcSymbol = new Dictionary<char, Token>
	{
		{
			'+',
			Token.Add
		},
		{
			'-',
			Token.Sub
		},
		{
			'*',
			Token.Mul
		},
		{
			'/',
			Token.Div
		},
		{
			'(',
			Token.LParen
		},
		{
			')',
			Token.RParen
		}
	};

	private static Queue<TokenData> _dataQueue = new Queue<TokenData>();

	private static Queue<TokenData> _tokenDataPool = new Queue<TokenData>();

	private static bool _resultWrong = false;

	public static void ParseText(string text)
	{
		if (text.StartsWith("#"))
		{
		}
	}

	public static int ExcuteFormula(string formula)
	{
		List<TokenData> list = ParseToken(formula);
		if (list.Count > 0)
		{
			return GetResult(list);
		}
		Debug.LogError("没有公式信息，直接返回1");
		return 1;
	}

	private static TokenData GetTokenDataFromPool()
	{
		if (_tokenDataPool.Count > 0)
		{
			return _tokenDataPool.Dequeue();
		}
		return new TokenData();
	}

	private static void ClearTokenData(TokenData data)
	{
		data.Clear();
		_tokenDataPool.Enqueue(data);
	}

	private static List<TokenData> ParseToken(string txt)
	{
		List<TokenData> list = new List<TokenData>();
		Token token = Token.None;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < txt.Length; i++)
		{
			char c = txt.get_Chars(i);
			if (c == ' ')
			{
				continue;
			}
			Token tokenType = GetTokenType(c);
			if (token == tokenType)
			{
				stringBuilder.Append(c);
				continue;
			}
			if (token != Token.None)
			{
				TokenData tokenDataFromPool = GetTokenDataFromPool();
				tokenDataFromPool.Init(token, stringBuilder.ToString());
				list.Add(tokenDataFromPool);
			}
			token = tokenType;
			stringBuilder.Clear();
			stringBuilder.Append(c);
		}
		if (stringBuilder.Length > 0)
		{
			TokenData tokenDataFromPool2 = GetTokenDataFromPool();
			tokenDataFromPool2.Init(token, stringBuilder.ToString());
			list.Add(tokenDataFromPool2);
		}
		return list;
	}

	private static Token GetTokenType(char txt)
	{
		if (_numberSymbol.Contains(txt))
		{
			return Token.Number;
		}
		if (_calcSymbol.ContainsKey(txt))
		{
			return _calcSymbol.get_Item(txt);
		}
		return Token.None;
	}

	private static int GetResult(List<TokenData> data)
	{
		_resultWrong = false;
		_dataQueue.Clear();
		TokenData tokenData = data.get_Item(0);
		if (tokenData.TokenType != Token.Number && tokenData.TokenType != Token.LParen)
		{
			Debug.LogError("公式配置错误");
			return 1;
		}
		for (int i = 0; i < data.Count; i++)
		{
			_dataQueue.Enqueue(data.get_Item(i));
		}
		int result = Calculate();
		_resultWrong = false;
		_dataQueue.Clear();
		return result;
	}

	private static int Calculate()
	{
		int num = 0;
		int num2 = 0;
		while (_dataQueue.Count > 0)
		{
			num += CalculateLevel();
			if (_resultWrong)
			{
				break;
			}
			num2++;
			if (num2 == 100)
			{
				Debug.LogError("循环了100次");
				_resultWrong = true;
				break;
			}
		}
		if (_resultWrong)
		{
			Debug.LogError("计算过程出错,结果强制设为1");
			num = 1;
		}
		return num;
	}

	private static int CalculateLevel()
	{
		int num = CalculateLeve2();
		while (_dataQueue.Count != 0)
		{
			TokenData tokenData = _dataQueue.Peek();
			if (tokenData.TokenType != Token.Add && tokenData.TokenType != Token.Sub)
			{
				break;
			}
			Token tokenType = tokenData.TokenType;
			ClearTokenData(_dataQueue.Dequeue());
			int num2 = CalculateLeve2();
			num = ((tokenType != Token.Add) ? (num - num2) : (num + num2));
		}
		return num;
	}

	private static int CalculateLeve2()
	{
		int num = GetNumber();
		while (_dataQueue.Count != 0)
		{
			TokenData tokenData = _dataQueue.Peek();
			if (tokenData.TokenType != Token.Mul && tokenData.TokenType != Token.Div)
			{
				break;
			}
			Token tokenType = tokenData.TokenType;
			ClearTokenData(_dataQueue.Dequeue());
			int num2 = GetNumber();
			if (tokenType == Token.Mul)
			{
				num *= num2;
				continue;
			}
			if (num2 == 0)
			{
				Debug.LogError("配置错误,除数不能为0");
				num2 = 1;
				_resultWrong = true;
			}
			num /= num2;
		}
		return num;
	}

	private static int GetNumber()
	{
		int num = 1;
		TokenData tokenData = _dataQueue.Peek();
		if (tokenData.TokenType == Token.Sub)
		{
			ClearTokenData(_dataQueue.Dequeue());
			num = -1;
		}
		tokenData = _dataQueue.Peek();
		if (tokenData.TokenType == Token.Number)
		{
			TokenData tokenData2 = _dataQueue.Dequeue();
			int num2 = int.Parse(tokenData2.Token);
			ClearTokenData(tokenData2);
			return num2 * num;
		}
		if (tokenData.TokenType == Token.LParen)
		{
			ClearTokenData(_dataQueue.Dequeue());
			int num3 = CalculateLevel();
			tokenData = _dataQueue.Peek();
			if (tokenData.TokenType == Token.RParen)
			{
				ClearTokenData(_dataQueue.Dequeue());
				return num3 * num;
			}
			Debug.LogError("没有右括号：" + tokenData.TokenType);
			_resultWrong = true;
		}
		else
		{
			Debug.LogError(string.Concat(new object[4] { "没有获取到数值：", tokenData.TokenType, ",", tokenData.Token }));
			_resultWrong = true;
		}
		return 1;
	}
}
