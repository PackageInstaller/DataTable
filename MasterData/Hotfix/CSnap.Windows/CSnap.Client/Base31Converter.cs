using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace CSnap.Client;

public static class Base31Converter
{
	private const string Charset = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";

	private static readonly int Base = "23456789ABCDEFGHJKMNPQRSTUVWXYZ".Length;

	private static readonly Dictionary<char, int> CharMap = "23456789ABCDEFGHJKMNPQRSTUVWXYZ".Select((char c, int i) => new { c, i }).ToDictionary(x => x.c, x => x.i);

	public static string Encode(BigInteger value, int paddingLength)
	{
		if (value == 0L)
		{
			return new string("23456789ABCDEFGHJKMNPQRSTUVWXYZ".get_Chars(0), paddingLength);
		}
		StringBuilder stringBuilder = new StringBuilder();
		while (value > 0L)
		{
			stringBuilder.Insert(0, "23456789ABCDEFGHJKMNPQRSTUVWXYZ".get_Chars((int)(value % Base)));
			value /= (BigInteger)Base;
		}
		return stringBuilder.ToString().PadLeft(paddingLength, "23456789ABCDEFGHJKMNPQRSTUVWXYZ".get_Chars(0));
	}

	public static BigInteger Decode(string value)
	{
		BigInteger bigInteger = 0;
		string text = value.ToUpperInvariant();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text.get_Chars(i);
			if (!CharMap.ContainsKey(c))
			{
				throw new ArgumentException($"Invalid character in Base31 string: {c}");
			}
			bigInteger = bigInteger * Base + CharMap.get_Item(c);
		}
		return bigInteger;
	}
}
