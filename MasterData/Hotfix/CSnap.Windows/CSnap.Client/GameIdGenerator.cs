using System.Numerics;

namespace CSnap.Client;

public static class GameIdGenerator
{
	private const int UserIdBits = 34;

	private const int BattleIdBits = 27;

	private const int DsVersionBits = 27;

	private const int ResVersionBits = 24;

	private const int BattleIdEncodedLength = 23;

	private const int FeedbackIdEncodedLength = 13;

	public static string GenerateBattleId(long userId, long battleId, string dsVersionStr, string resVersionStr)
	{
		long num = (long.TryParse(dsVersionStr, out var result) ? result : 0);
		int num2 = VersionHelper.ToInteger(resVersionStr);
		string text = Base31Converter.Encode(XorObfuscator.Obfuscate(((((((BigInteger)userId << 27) | battleId) << 27) | num) << 24) | num2, ObfuscationSecrets.SecretKey), 23);
		return text.Substring(0, 8) + "-" + text.Substring(8, 8) + "-" + text.Substring(16);
	}

	public static string GenerateFeedbackId(long userId, string dsVersionStr, string resVersionStr)
	{
		long num = (long.TryParse(dsVersionStr, out var result) ? result : 0);
		return Base31Converter.Encode(XorObfuscator.Obfuscate(((BigInteger)userId << 27) | num, ObfuscationSecrets.SecretKey), 13) + "-" + resVersionStr;
	}
}
