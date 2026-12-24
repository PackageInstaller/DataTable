namespace VGame.Model.Network
{
	public readonly struct NetLogContext
	{
		private const string PlainFormat = "[{0}][Network] 协议 {1}({2}) {3}";

		private const string ExtraFormat = "[{0}][Network] 协议 {1}({2}) {3}，{4}";

		private const string FailureFormat = "NetError {0}，RetCode {1}，RetMsg {2}";

		private const string RequestStartStage = "请求开始";

		private const string ReceiveSuccessStage = "接收成功";

		private const string ReceiveEmptyStage = "接收成功，但返回数据为空";

		private const string ReceiveFailedStage = "接收失败";

		private readonly string _module;

		private readonly ZoneClientCmd _cmd;

		private readonly Microsoft.Extensions.Logging.LogLevel _failureLevel;

		private NetLogContext(string module, ZoneClientCmd cmd, Microsoft.Extensions.Logging.LogLevel level)
		{
			_module = module;
			_cmd = cmd;
			_failureLevel = level;
		}

		public static NetLogContext For(string module, ZoneClientCmd cmd)
		{
			return new NetLogContext(module, cmd, (Microsoft.Extensions.Logging.LogLevel)(4));
		}

		public NetLogContext DowngradeToInfo()
		{
			return new NetLogContext(_module, _cmd, (Microsoft.Extensions.Logging.LogLevel)2);
		}

		public NetLogContext DowngradeToWarning()
		{
			return new NetLogContext(_module, _cmd, (Microsoft.Extensions.Logging.LogLevel)3);
		}

		public unsafe void RequestStart()
		{
			((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteInfo((string)("请求开始"), (string)(null));
		}

		public void RequestStart<T1>(string format, T1 arg1)
		{
			WriteInfo("请求开始", format, arg1);
		}

		public void RequestStart<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			WriteInfo("请求开始", format, arg1, arg2);
		}

		public void RequestStart<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			WriteInfo("请求开始", format, arg1, arg2, arg3);
		}

		public void RequestStart<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			WriteInfo("请求开始", format, arg1, arg2, arg3, arg4);
		}

		public void RequestStart<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			WriteInfo("请求开始", format, arg1, arg2, arg3, arg4, arg5);
		}

		public unsafe void RequestStartRaw(string extra)
		{
			((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteInfo((string)("请求开始"), (string)(extra));
		}

		public unsafe void ReceiveSuccess()
		{
			((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteInfo((string)("接收成功"), (string)(null));
		}

		public void ReceiveSuccess<T1>(string format, T1 arg1)
		{
			WriteInfo("接收成功", format, arg1);
		}

		public void ReceiveSuccess<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			WriteInfo("接收成功", format, arg1, arg2);
		}

		public void ReceiveSuccess<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			WriteInfo("接收成功", format, arg1, arg2, arg3);
		}

		public void ReceiveSuccess<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			WriteInfo("接收成功", format, arg1, arg2, arg3, arg4);
		}

		public void ReceiveSuccess<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			WriteInfo("接收成功", format, arg1, arg2, arg3, arg4, arg5);
		}

		public unsafe void ReceiveSuccessRaw(string extra)
		{
			((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteInfo((string)("接收成功"), (string)(extra));
		}

		public unsafe void ReceiveEmpty()
		{
			((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteError((string)("接收成功，但返回数据为空"), (string)(null));
		}

		public void ReceiveEmpty<T1>(string format, T1 arg1)
		{
			WriteError("接收成功，但返回数据为空", format, arg1);
		}

		public void ReceiveEmpty<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			WriteError("接收成功，但返回数据为空", format, arg1, arg2);
		}

		public void ReceiveEmpty<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			WriteError("接收成功，但返回数据为空", format, arg1, arg2, arg3);
		}

		public void ReceiveEmpty<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			WriteError("接收成功，但返回数据为空", format, arg1, arg2, arg3, arg4);
		}

		public void ReceiveEmpty<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			WriteError("接收成功，但返回数据为空", format, arg1, arg2, arg3, arg4, arg5);
		}

		public unsafe void ReceiveEmptyRaw(string extra)
		{
			((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteError((string)("接收成功，但返回数据为空"), (string)(extra));
		}

		public void ReceiveFailed<T>(NetworkResult<T> nr) where T : class, IMsg
		{
			WriteFailure(nr, null);
		}

		public void ReceiveFailed<T, T1>(NetworkResult<T> nr, string format, T1 arg1) where T : class, IMsg
		{
			WriteFailure(nr, format, arg1);
		}

		public void ReceiveFailed<T, T1, T2>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2) where T : class, IMsg
		{
			WriteFailure(nr, format, arg1, arg2);
		}

		public void ReceiveFailed<T, T1, T2, T3>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2, T3 arg3) where T : class, IMsg
		{
			WriteFailure(nr, format, arg1, arg2, arg3);
		}

		public void ReceiveFailed<T, T1, T2, T3, T4>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) where T : class, IMsg
		{
			WriteFailure(nr, format, arg1, arg2, arg3, arg4);
		}

		public void ReceiveFailed<T, T1, T2, T3, T4, T5>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) where T : class, IMsg
		{
			WriteFailure(nr, format, arg1, arg2, arg3, arg4, arg5);
		}

		public void ReceiveFailedRaw<T>(NetworkResult<T> nr, string extra) where T : class, IMsg
		{
			WriteFailure(nr, extra);
		}

		private unsafe void WriteInfo(string stage, string extra)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)(2)))
					{
						return;
					}
					break;
				case 0:
					((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)(2), (string)(stage), (string)(extra));
					return;
				}
				num = 0;
			}
		}

		private unsafe void WriteInfo<T1>(string stage, string format, T1 arg1)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)(2)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)(2), (string)(stage), (string)(ZString.Format(format, arg1)));
			}
		}

		private unsafe void WriteInfo<T1, T2>(string stage, string format, T1 arg1, T2 arg2)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)(2)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)(2), (string)(stage), (string)(ZString.Format(format, arg1, arg2)));
			}
		}

		private unsafe void WriteInfo<T1, T2, T3>(string stage, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)(2)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)(2), (string)(stage), (string)(ZString.Format(format, arg1, arg2, arg3)));
			}
		}

		private unsafe void WriteInfo<T1, T2, T3, T4>(string stage, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)(2)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)(2), (string)(stage), (string)(ZString.Format(format, arg1, arg2, arg3, arg4)));
			}
		}

		private unsafe void WriteInfo<T1, T2, T3, T4, T5>(string stage, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)(2)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)(2), (string)(stage), (string)(ZString.Format(format, arg1, arg2, arg3, arg4, arg5)));
			}
		}

		private unsafe void WriteError(string stage, string extra)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
					{
						return;
					}
					break;
				case 0:
					((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel), (string)(stage), (string)(extra));
					return;
				}
				num = 0;
			}
		}

		private unsafe void WriteError<T1>(string stage, string format, T1 arg1)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel), (string)(stage), (string)(ZString.Format(format, arg1)));
			}
		}

		private unsafe void WriteError<T1, T2>(string stage, string format, T1 arg1, T2 arg2)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel), (string)(stage), (string)(ZString.Format(format, arg1, arg2)));
			}
		}

		private unsafe void WriteError<T1, T2, T3>(string stage, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel), (string)(stage), (string)(ZString.Format(format, arg1, arg2, arg3)));
			}
		}

		private unsafe void WriteError<T1, T2, T3, T4>(string stage, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel), (string)(stage), (string)(ZString.Format(format, arg1, arg2, arg3, arg4)));
			}
		}

		private unsafe void WriteError<T1, T2, T3, T4, T5>(string stage, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel), (string)(stage), (string)(ZString.Format(format, arg1, arg2, arg3, arg4, arg5)));
			}
		}

		private unsafe void WriteFailure<T>(NetworkResult<T> nr, string extra) where T : class, IMsg
		{
			RetInfo retInfo = ((nr.Data is IResp resp) ? ((IResp)(resp)).RetInfo : null);
			int errorCode = nr.ErrorCode;
			int num = ((retInfo != null) ? ((RetInfo)(retInfo)).RetCode : ExprUtility.Multiply((-1691519837), (0)));
			Microsoft.Extensions.Logging.LogLevel logLevel = ((_failureLevel == (Microsoft.Extensions.Logging.LogLevel)(4)) ? NetLogContext.ResolveFailureLevel((errorCode), (num)) : _failureLevel);
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)logLevel)))
			{
				string text = ((retInfo != null) ? ((RetInfo)(retInfo)).RetMsg : null);
				string text2 = ZString.Format((string)("NetError {0}，RetCode {1}，RetMsg {2}"), (errorCode), (num), (string)(string.IsNullOrEmpty(text) ? "无" : text));
				((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Write((Microsoft.Extensions.Logging.LogLevel)((int)logLevel), (string)("接收失败"), (string)(string.IsNullOrEmpty(extra) ? text2 : ZString.Concat((string)(text2), (string)("，"), (string)(extra))));
			}
		}

		private void WriteFailure<T, T1>(NetworkResult<T> nr, string format, T1 arg1) where T : class, IMsg
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				WriteFailure(nr, ZString.Format(format, arg1));
			}
		}

		private void WriteFailure<T, T1, T2>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2) where T : class, IMsg
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				WriteFailure(nr, ZString.Format(format, arg1, arg2));
			}
		}

		private void WriteFailure<T, T1, T2, T3>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2, T3 arg3) where T : class, IMsg
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				WriteFailure(nr, ZString.Format(format, arg1, arg2, arg3));
			}
		}

		private void WriteFailure<T, T1, T2, T3, T4>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) where T : class, IMsg
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				WriteFailure(nr, ZString.Format(format, arg1, arg2, arg3, arg4));
			}
		}

		private void WriteFailure<T, T1, T2, T3, T4, T5>(NetworkResult<T> nr, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) where T : class, IMsg
		{
			if (NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)_failureLevel)))
			{
				WriteFailure(nr, ZString.Format(format, arg1, arg2, arg3, arg4, arg5));
			}
		}

		private unsafe void Write(Microsoft.Extensions.Logging.LogLevel level, string stage, string extra)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (string.IsNullOrEmpty(extra) ? 3 : 0);
					continue;
				case 3:
					((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WritePlain((Microsoft.Extensions.Logging.LogLevel)((int)level), (string)(stage));
					return;
				case 0:
					((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->WriteExtra((Microsoft.Extensions.Logging.LogLevel)((int)level), (string)(stage), (string)(extra));
					return;
				}
				if (!NetLogContext.IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)level)))
				{
					return;
				}
				num = 2;
			}
		}

		private void WritePlain(Microsoft.Extensions.Logging.LogLevel level, string stage)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.LogWarning((string)("[{0}][Network] 协议 {1}({2}) {3}"), (string)(_module), (ZoneClientCmd)((int)_cmd), ((uint)_cmd), (string)(stage));
					return;
				case 0:
					num = ((level == (Microsoft.Extensions.Logging.LogLevel)3) ? 4 : 1);
					break;
				case 3:
					Log.LogInfo((string)("[{0}][Network] 协议 {1}({2}) {3}"), (string)(_module), (ZoneClientCmd)((int)_cmd), ((uint)_cmd), (string)(stage));
					return;
				default:
					num = ((level != (Microsoft.Extensions.Logging.LogLevel)2) ? 0 : 3);
					break;
				case 1:
					Log.LogError((string)("[{0}][Network] 协议 {1}({2}) {3}"), (string)(_module), (ZoneClientCmd)((int)_cmd), ((uint)_cmd), (string)(stage));
					return;
				}
			}
		}

		private void WriteExtra(Microsoft.Extensions.Logging.LogLevel level, string stage, string extra)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((level == (Microsoft.Extensions.Logging.LogLevel)3) ? 1 : 4);
					break;
				default:
					num = ((level != (Microsoft.Extensions.Logging.LogLevel)2) ? 0 : 3);
					break;
				case 3:
					Log.LogInfo((string)("[{0}][Network] 协议 {1}({2}) {3}，{4}"), (string)(_module), (ZoneClientCmd)((int)_cmd), ((uint)_cmd), (string)(stage), (string)(extra));
					return;
				case 1:
					Log.LogWarning((string)("[{0}][Network] 协议 {1}({2}) {3}，{4}"), (string)(_module), (ZoneClientCmd)((int)_cmd), ((uint)_cmd), (string)(stage), (string)(extra));
					return;
				case 4:
					Log.LogError((string)("[{0}][Network] 协议 {1}({2}) {3}，{4}"), (string)(_module), (ZoneClientCmd)((int)_cmd), ((uint)_cmd), (string)(stage), (string)(extra));
					return;
				}
			}
		}

		private static bool IsEnabled(Microsoft.Extensions.Logging.LogLevel level)
		{
			return ((Microsoft.Extensions.Logging.ILogger)(VGame.Framework.LogManager.Logger)).IsEnabled((Microsoft.Extensions.Logging.LogLevel)((int)level));
		}

		private static Microsoft.Extensions.Logging.LogLevel ResolveFailureLevel(int errorCode, int retCode)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return NetLogContext.ResolveClientErrorLevel((errorCode));
				case 0:
					return (Microsoft.Extensions.Logging.LogLevel)(4);
				}
				num = ((errorCode <= 0 || retCode != 0) ? 0 : 2);
			}
		}

		private static Microsoft.Extensions.Logging.LogLevel ResolveClientErrorLevel(int errorCode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((uint)(errorCode - ExprUtility.Add((2018297415), (-2018297411))) <= (uint)(1))
					{
						return (Microsoft.Extensions.Logging.LogLevel)3;
					}
					break;
				case 1:
					return (Microsoft.Extensions.Logging.LogLevel)(4);
				}
				num = 1;
			}
		}
	}
}
