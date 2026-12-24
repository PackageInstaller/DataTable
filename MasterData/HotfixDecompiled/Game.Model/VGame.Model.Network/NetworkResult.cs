namespace VGame.Model.Network
{
	public readonly struct NetworkResult<T> where T : class, IMsg
	{
		public bool IsSuccess
		{
			get
			{
				if (ErrorCode == 0)
				{
					return Data != null;
				}
				return (byte)(0) != 0;
			}
		}

		public bool IsCompleteSuccess
		{
			get
			{
				if (IsSuccess)
				{
					if (Data is IResp resp)
					{
						if (((IResp)(resp)).RetInfo != null)
						{
							return ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode == 0;
						}
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
		}

		public T Data { get; }

		public int ErrorCode { get; }

		public NetworkResult(T data, int error)
		{
			Data = data;
			ErrorCode = error;
		}

		public static NetworkResult<T> Success(T data)
		{
			return new NetworkResult<T>(data, 0);
		}

		public static NetworkResult<T> Failure(int error)
		{
			return new NetworkResult<T>(null, error);
		}
	}
}
