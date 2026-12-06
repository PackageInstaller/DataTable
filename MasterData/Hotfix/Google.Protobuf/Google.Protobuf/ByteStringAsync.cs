using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Protobuf;

internal static class ByteStringAsync : Object
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFromStreamAsyncCore_003Ed__0 : ValueType, IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ByteString> _003C_003Et__builder;

		public Stream stream;

		public CancellationToken cancellationToken;

		private MemoryStream _003CmemoryStream_003E5__2;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ByteString result;
			try
			{
				TaskAwaiter val;
				if (num != 0)
				{
					int num2 = (stream.CanSeek ? checked((int)(stream.Length - stream.Position)) : 0);
					_003CmemoryStream_003E5__2 = new MemoryStream(num2);
					val = stream.CopyToAsync((Stream)(object)_003CmemoryStream_003E5__2, 81920, cancellationToken).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<TaskAwaiter, _003CFromStreamAsyncCore_003Ed__0>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				result = ByteString.AttachBytes((((Stream)_003CmemoryStream_003E5__2).Length == _003CmemoryStream_003E5__2.Capacity) ? _003CmemoryStream_003E5__2.GetBuffer() : _003CmemoryStream_003E5__2.ToArray());
			}
			catch (Exception ex)
			{
				Exception exception = ex;
				_003C_003E1__state = -2;
				_003CmemoryStream_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmemoryStream_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}
	}

	[AsyncStateMachine(/*Could not decode attribute arguments.*/)]
	internal static Task<ByteString> FromStreamAsyncCore(Stream stream, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		_003CFromStreamAsyncCore_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncTaskMethodBuilder<ByteString>.Create();
		obj.stream = stream;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFromStreamAsyncCore_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
