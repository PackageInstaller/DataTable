using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.HotUpdate;

internal static class ResourceIntegrityChecker
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMatchesAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken token;

		public PatchFileInfo expected;

		public byte[] buffer;

		public IReadOnlyDictionary<string, PatchFileInfo> builtInFiles;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				token.ThrowIfCancellationRequested();
				string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath(expected.filePath);
				if (File.Exists(persistentDataPath))
				{
					awaiter = MatchesLocalAsync(persistentDataPath, expected, buffer, token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00a1;
				}
				result = builtInFiles.TryGetValue(expected.filePath, out var value) && value.fileSize == expected.fileSize && string.Equals(value.fileMd5, expected.fileMd5, StringComparison.OrdinalIgnoreCase);
				goto end_IL_0007;
				IL_00a1:
				result = awaiter.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMatchesLocalAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken token;

		public string path;

		public PatchFileInfo expected;

		public Action<long, long> onProgress;

		public byte[] buffer;

		private FileStream _003Cstream_003E5__2;

		private MD5 _003Chash_003E5__3;

		private Stopwatch _003Ctimer_003E5__4;

		private long _003ClastProgressTime_003E5__5;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0)
				{
					token.ThrowIfCancellationRequested();
				}
				try
				{
					if (num != 0)
					{
						_003Cstream_003E5__2 = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
					}
					try
					{
						if (num == 0)
						{
							goto IL_005c;
						}
						if (_003Cstream_003E5__2.Length == expected.fileSize)
						{
							_003Chash_003E5__3 = MD5.Create();
							goto IL_005c;
						}
						result = false;
						goto end_IL_002e;
						IL_005c:
						try
						{
							long num2;
							if (num != 0)
							{
								_003Ctimer_003E5__4 = Stopwatch.StartNew();
								num2 = 0L;
								_003ClastProgressTime_003E5__5 = 0L;
								onProgress?.Invoke(0L, _003Cstream_003E5__2.Length);
								goto IL_0183;
							}
							Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0170;
							IL_0183:
							while (true)
							{
								int inputCount;
								if ((inputCount = _003Cstream_003E5__2.Read(buffer, 0, buffer.Length)) > 0)
								{
									token.ThrowIfCancellationRequested();
									_003Chash_003E5__3.TransformBlock(buffer, 0, inputCount, buffer, 0);
									long elapsedMilliseconds = _003Ctimer_003E5__4.ElapsedMilliseconds;
									if (elapsedMilliseconds - _003ClastProgressTime_003E5__5 >= 100)
									{
										onProgress?.Invoke(_003Cstream_003E5__2.Position, _003Cstream_003E5__2.Length);
										_003ClastProgressTime_003E5__5 = elapsedMilliseconds;
									}
									if (elapsedMilliseconds - num2 < 8)
									{
										continue;
									}
									awaiter = UniTask.Yield().GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_0170;
								}
								token.ThrowIfCancellationRequested();
								_003Chash_003E5__3.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
								onProgress?.Invoke(_003Cstream_003E5__2.Length, _003Cstream_003E5__2.Length);
								result = HashMatches(_003Chash_003E5__3.Hash, expected.fileMd5);
								break;
							}
							goto end_IL_005c;
							IL_0170:
							awaiter.GetResult();
							num2 = _003Ctimer_003E5__4.ElapsedMilliseconds;
							goto IL_0183;
							end_IL_005c:;
						}
						finally
						{
							if (num < 0 && _003Chash_003E5__3 != null)
							{
								((IDisposable)_003Chash_003E5__3).Dispose();
							}
						}
						end_IL_002e:;
					}
					finally
					{
						if (num < 0 && _003Cstream_003E5__2 != null)
						{
							((IDisposable)_003Cstream_003E5__2).Dispose();
						}
					}
				}
				catch (FileNotFoundException)
				{
					result = false;
				}
				catch (DirectoryNotFoundException)
				{
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	internal static bool HasLocalResource(PatchFileInfo file, IReadOnlyDictionary<string, PatchFileInfo> builtInFiles)
	{
		if (File.Exists(Singleton<FilePathHelper>.Instance.GetPersistentDataPath(file.filePath)))
		{
			return true;
		}
		return builtInFiles.ContainsKey(file.filePath);
	}

	[AsyncStateMachine(typeof(_003CMatchesAsync_003Ed__1))]
	internal static UniTask<bool> MatchesAsync(PatchFileInfo expected, IReadOnlyDictionary<string, PatchFileInfo> builtInFiles, byte[] buffer, CancellationToken token)
	{
		_003CMatchesAsync_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.expected = expected;
		stateMachine.builtInFiles = builtInFiles;
		stateMachine.buffer = buffer;
		stateMachine.token = token;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMatchesLocalAsync_003Ed__2))]
	internal static UniTask<bool> MatchesLocalAsync(string path, PatchFileInfo expected, byte[] buffer, CancellationToken token, Action<long, long> onProgress = null)
	{
		_003CMatchesLocalAsync_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.path = path;
		stateMachine.expected = expected;
		stateMachine.buffer = buffer;
		stateMachine.token = token;
		stateMachine.onProgress = onProgress;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool HashMatches(byte[] hash, string expected)
	{
		if (hash != null)
		{
			return string.Equals(BitConverter.ToString(hash).Replace("-", string.Empty), expected, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
