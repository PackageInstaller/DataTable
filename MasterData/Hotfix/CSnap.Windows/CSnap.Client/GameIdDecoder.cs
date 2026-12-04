using System;
using System.Numerics;

namespace CSnap.Client;

public static class GameIdDecoder
{
	private const int UserIdBits = 34;

	private const int BattleIdBits = 27;

	private const int DsVersionBits = 27;

	private const int ResVersionBits = 24;

	public static DecodedInfo Decode(string idString)
	{
		if (string.IsNullOrWhiteSpace(idString))
		{
			return new DecodedInfo
			{
				IsSuccess = false
			};
		}
		try
		{
			if (idString.Contains("."))
			{
				return DecodeFeedbackId(idString);
			}
			return DecodeBattleId(idString);
		}
		catch (Exception)
		{
			return new DecodedInfo
			{
				IsSuccess = false
			};
		}
	}

	private static DecodedInfo DecodeBattleId(string battleIdString)
	{
		BigInteger bigInteger = XorObfuscator.Deobfuscate(Base31Converter.Decode(battleIdString.Replace("-", "")), ObfuscationSecrets.SecretKey);
		DecodedInfo decodedInfo = new DecodedInfo
		{
			Type = DecodedInfo.IdType.Battle
		};
		BigInteger bigInteger2 = (BigInteger.One << 24) - 1;
		BigInteger bigInteger3 = (BigInteger.One << 27) - 1;
		BigInteger bigInteger4 = (BigInteger.One << 27) - 1;
		int num = (int)(bigInteger & bigInteger2);
		bigInteger >>= 24;
		long num2 = (long)(bigInteger & bigInteger3);
		bigInteger >>= 27;
		decodedInfo.BattleId = (long)(bigInteger & bigInteger4);
		bigInteger >>= 27;
		decodedInfo.UserId = (long)bigInteger;
		decodedInfo.ResVersionStr = $"{(num >> 16) & 0xFF}.{(num >> 8) & 0xFF}.{num & 0xFF}";
		decodedInfo.DsVersionStr = num2.ToString();
		decodedInfo.IsSuccess = true;
		return decodedInfo;
	}

	private static DecodedInfo DecodeFeedbackId(string feedbackIdString)
	{
		int num = feedbackIdString.LastIndexOf('-');
		if (num == -1)
		{
			throw new FormatException("Feedback ID missing separator.");
		}
		string value = feedbackIdString.Substring(0, num);
		string resVersionStr = feedbackIdString.Substring(num + 1);
		BigInteger bigInteger = XorObfuscator.Deobfuscate(Base31Converter.Decode(value), ObfuscationSecrets.SecretKey);
		DecodedInfo decodedInfo = new DecodedInfo
		{
			Type = DecodedInfo.IdType.Feedback
		};
		BigInteger bigInteger2 = (BigInteger.One << 27) - 1;
		long num2 = (long)(bigInteger & bigInteger2);
		bigInteger >>= 27;
		decodedInfo.UserId = (long)bigInteger;
		decodedInfo.ResVersionStr = resVersionStr;
		decodedInfo.DsVersionStr = num2.ToString();
		decodedInfo.BattleId = null;
		decodedInfo.IsSuccess = true;
		return decodedInfo;
	}
}
