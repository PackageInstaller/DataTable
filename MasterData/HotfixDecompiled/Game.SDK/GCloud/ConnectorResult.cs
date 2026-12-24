namespace GCloud
{
	public class ConnectorResult : ApolloBufferBase
	{
		public ConnectorErrorCode ErrorCode;

		public string Reason;

		public int Extend;

		public int Extend2;

		public long Extend3;

		public ConnectorResult()
		{
			ErrorCode = ConnectorErrorCode.Success;
		}

		public ConnectorResult(ConnectorErrorCode errorCode)
		{
			ErrorCode = errorCode;
		}

		public ConnectorResult(ConnectorErrorCode errorCode, string reason)
		{
			ErrorCode = errorCode;
			Reason = reason;
		}

		public ConnectorResult(ConnectorErrorCode errorCode, int ext, string reason)
		{
			ErrorCode = errorCode;
			Reason = reason;
		}

		public ConnectorResult(ConnectorErrorCode errorCode, int ext, int ext2, string reason)
		{
			ErrorCode = errorCode;
			Extend = ext;
			Extend2 = ext2;
		}

		public void Reset(ConnectorErrorCode error, string reason = "")
		{
			ErrorCode = error;
			Reason = reason;
			Extend = 0;
			Extend2 = 0;
			Extend3 = 0L;
		}

		public void Success()
		{
			ErrorCode = ConnectorErrorCode.Success;
			Reason = "";
			Extend = 0;
			Extend2 = 0;
			Extend3 = 0L;
		}

		public bool IsSuccess()
		{
			return ErrorCode == ConnectorErrorCode.Success;
		}

		public static bool operator ==(ConnectorResult result, ConnectorErrorCode errorCode)
		{
			return result.ErrorCode == errorCode;
		}

		public static bool operator !=(ConnectorResult result, ConnectorErrorCode errorCode)
		{
			return result.ErrorCode != errorCode;
		}

		public static bool operator ==(ConnectorResult r1, ConnectorResult r2)
		{
			return r1.ErrorCode == r2.ErrorCode;
		}

		public static bool operator !=(ConnectorResult r1, ConnectorResult r2)
		{
			return r1.ErrorCode != r2.ErrorCode;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (!(obj is ConnectorResult connectorResult))
			{
				return false;
			}
			if (ErrorCode == connectorResult.ErrorCode && Extend == connectorResult.Extend && Extend2 == connectorResult.Extend2)
			{
				return Extend3 == connectorResult.Extend3;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)ErrorCode ^ Extend;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ErrorCode);
			stringBuilder.Append(", ");
			stringBuilder.Append(Extend);
			stringBuilder.Append(", ");
			stringBuilder.Append(Extend2);
			stringBuilder.Append(", ");
			stringBuilder.Append(Extend3);
			if (!string.IsNullOrEmpty(Reason))
			{
				stringBuilder.Append(Reason);
			}
			return stringBuilder.ToString();
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(ErrorCode);
			writer.Write(Reason);
			writer.Write(Extend);
			writer.Write(Extend2);
			writer.Write(Extend2);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref ErrorCode);
			reader.Read(ref Reason);
			reader.Read(ref Extend);
			reader.Read(ref Extend2);
			reader.Read(ref Extend3);
		}
	}
}
