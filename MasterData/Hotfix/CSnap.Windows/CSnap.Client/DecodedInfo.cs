using System.Text;

namespace CSnap.Client;

public class DecodedInfo
{
	public enum IdType
	{
		Battle,
		Feedback,
		Unknown
	}

	public IdType Type { get; set; } = IdType.Unknown;

	public bool IsSuccess { get; set; }

	public long UserId { get; set; }

	public string DsVersionStr { get; set; }

	public string ResVersionStr { get; set; }

	public long? BattleId { get; set; }

	public override string ToString()
	{
		if (!IsSuccess)
		{
			return "Decoding Failed: Invalid ID format or key.";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"ID Type: {Type}");
		stringBuilder.AppendLine($"User ID: {UserId}");
		stringBuilder.AppendLine("DS Version: " + DsVersionStr);
		stringBuilder.AppendLine("Resource Version: " + ResVersionStr);
		if (BattleId.HasValue)
		{
			stringBuilder.AppendLine($"Battle ID: {BattleId.Value}");
		}
		return stringBuilder.ToString();
	}
}
