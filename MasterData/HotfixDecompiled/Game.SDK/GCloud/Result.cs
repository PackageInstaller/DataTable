namespace GCloud
{
	public class Result : ApolloBufferBase
	{
		public static Result Success = new Result(ErrorCode.Success);

		public static Result InnerError = new Result(ErrorCode.InnerError);

		public static Result NetworkException = new Result(ErrorCode.NetworkException);

		public static Result Timeout = new Result(ErrorCode.Timeout);

		public static Result InvalidArgument = new Result(ErrorCode.InvalidArgument);

		public static Result LengthError = new Result(ErrorCode.LengthError);

		public static Result Unknown = new Result(ErrorCode.Unknown);

		public static Result Empty = new Result(ErrorCode.Empty);

		public static Result NotInitialized = new Result(ErrorCode.NotInitialized);

		public static Result NotSupported = new Result(ErrorCode.NotSupported);

		public static Result SystemError = new Result(ErrorCode.SystemError);

		public static Result NoPermission = new Result(ErrorCode.NoPermission);

		public static Result InvalidGameId = new Result(ErrorCode.InvalidGameId);

		public static Result InvalidToken = new Result(ErrorCode.InvalidToken);

		public static Result AccessTokenExpired = new Result(ErrorCode.AccessTokenExpired);

		public static Result RefreshTokenExpired = new Result(ErrorCode.RefreshTokenExpired);

		public static Result LoginFailed = new Result(ErrorCode.LoginFailed);

		public static Result NoConnection = new Result(ErrorCode.NoConnection);

		public static Result ConnectFailed = new Result(ErrorCode.ConnectFailed);

		public static Result IsConnecting = new Result(ErrorCode.IsConnecting);

		public static Result GcpError = new Result(ErrorCode.GcpError);

		public static Result PeerCloseConnection = new Result(ErrorCode.PeerCloseConnection);

		public static Result PeerStopSession = new Result(ErrorCode.PeerStopSession);

		public static Result PkgNotCompleted = new Result(ErrorCode.PkgNotCompleted);

		public static Result SendError = new Result(ErrorCode.SendError);

		public static Result RecvError = new Result(ErrorCode.RecvError);

		public static Result StayInQueue = new Result(ErrorCode.StayInQueue);

		public static Result SvrIsFull = new Result(ErrorCode.SvrIsFull);

		public static Result TokenSvrError = new Result(ErrorCode.TokenSvrError);

		public static Result AuthFailed = new Result(ErrorCode.AuthFailed);

		public static Result WebviewClosed = new Result(ErrorCode.WebviewClosed);

		public static Result WebviewPageEvent = new Result(ErrorCode.WebviewPageEvent);

		public static Result LeafNotFound = new Result(ErrorCode.LeafNotFound);

		public static Result Others = new Result(ErrorCode.Others);

		public ErrorCode ErrorCode;

		public string Reason;

		public int Extend;

		public int Extend2;

		public Result()
		{
			ErrorCode = ErrorCode.Success;
		}

		public Result(ErrorCode errorCode)
		{
			ErrorCode = errorCode;
		}

		public Result(ErrorCode errorCode, string reason)
		{
			ErrorCode = errorCode;
			Reason = reason;
		}

		public Result(ErrorCode errorCode, int ext, string reason)
		{
			ErrorCode = errorCode;
			Reason = reason;
			Extend = ext;
		}

		public Result(ErrorCode errorCode, int ext, int ext2, string reason)
		{
			ErrorCode = errorCode;
			Reason = reason;
			Extend = ext;
			Extend2 = ext2;
		}

		public bool IsSuccess()
		{
			return ErrorCode == ErrorCode.Success;
		}

		public static bool operator ==(Result result, ErrorCode errorCode)
		{
			return result.ErrorCode == errorCode;
		}

		public static bool operator !=(Result result, ErrorCode errorCode)
		{
			return result.ErrorCode != errorCode;
		}

		public static bool operator ==(Result r1, Result r2)
		{
			return r1.ErrorCode == r2.ErrorCode;
		}

		public static bool operator !=(Result r1, Result r2)
		{
			return r1.ErrorCode != r2.ErrorCode;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ErrorCode);
			stringBuilder.Append(", ");
			stringBuilder.Append(Extend);
			stringBuilder.Append(", ");
			stringBuilder.Append(Extend2);
			if (!string.IsNullOrEmpty(Reason))
			{
				stringBuilder.Append(Reason);
			}
			return stringBuilder.ToString();
		}

		public override int GetHashCode()
		{
			return (int)ErrorCode;
		}

		public override bool Equals(object obj)
		{
			Result result = obj as Result;
			if (result == null)
			{
				return false;
			}
			return result.ErrorCode == ErrorCode;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(ErrorCode);
			writer.Write(Reason);
			writer.Write(Extend);
			writer.Write(Extend2);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref ErrorCode);
			reader.Read(ref Reason);
			reader.Read(ref Extend);
			reader.Read(ref Extend2);
		}
	}
}
