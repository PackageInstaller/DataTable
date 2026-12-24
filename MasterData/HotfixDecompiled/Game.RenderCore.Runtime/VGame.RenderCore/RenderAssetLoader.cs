namespace VGame.RenderCore
{
	public static class RenderAssetLoader
	{
		internal sealed class Entry
		{
			public string Key;

			public string Address;

			public AsyncOperationHandle Handle;

			public UnityEngine.Object Asset;

			public bool IsDone;

			public int RefCount;

			public Action<UnityEngine.Object> Completed;

			public void Finish(UnityEngine.Object asset)
			{
				int num = 0;
				Action<UnityEngine.Object> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
						action(asset);
						return;
					}
					Asset = asset;
					IsDone = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					Action<UnityEngine.Object> completed = Completed;
					Completed = null;
					if (completed == null)
					{
						action = completed;
						num = 2;
					}
					else
					{
						action = completed;
						num = 1;
					}
				}
			}
		}

		private static readonly Dictionary<string, Entry> s_Entries = new Dictionary<string, Entry>(StringComparer.Ordinal);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			s_Entries.Clear();
		}

		public static RenderAssetRequest<Shader> LoadShaderAsync(string address)
		{
			return RenderAssetLoader.LoadAsync<Shader>((string)(address));
		}

		public static RenderAssetRequest<Shader> LoadShader(string address)
		{
			return RenderAssetLoader.Load<Shader>((string)(address));
		}

		public static RenderAssetRequest<T> LoadAsync<T>(string address) where T : UnityEngine.Object
		{
			return new RenderAssetRequest<T>(Acquire<T>(address, (byte)(0) != 0));
		}

		public static RenderAssetRequest<T> Load<T>(string address) where T : UnityEngine.Object
		{
			return new RenderAssetRequest<T>(Acquire<T>(address, (byte)(1) != 0));
		}

		private unsafe static Entry Acquire<T>(string address, bool synchronous) where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(address))
			{
				UnityEngine.Debug.LogError(("[RenderAssetLoader] 地址为空"));
				return null;
			}
			string key = typeof(T).FullName + "|" + address;
			if (s_Entries.TryGetValue(key, out var entry))
			{
				entry.RefCount += 1;
				if (synchronous && !entry.IsDone && ((AsyncOperationHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref entry.Handle)))->IsValid())
				{
					((AsyncOperationHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref entry.Handle)))->WaitForCompletion();
					SettleIfDone(entry, entry.Handle.Convert<T>());
				}
				return entry;
			}
			entry = new Entry
			{
				Key = key,
				Address = address,
				RefCount = (1)
			};
			s_Entries.Add(key, entry);
			AsyncOperationHandle<T> asyncOperationHandle;
			try
			{
				asyncOperationHandle = Addressables.LoadAssetAsync<T>(address);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError(($"[RenderAssetLoader] 加载失败: {address} ({typeof(T).Name})\n{arg}"));
				RenderAssetLoader.Forget((RenderAssetLoader.Entry)(entry));
				((RenderAssetLoader.Entry)(entry)).Finish((UnityEngine.Object)(null));
				return entry;
			}
			entry.Handle = asyncOperationHandle;
			asyncOperationHandle.Completed += (AsyncOperationHandle<T> op) =>
			{
				OnLoaded(entry, op);
			};
			if (synchronous && !asyncOperationHandle.IsDone)
			{
				asyncOperationHandle.WaitForCompletion();
			}
			SettleIfDone(entry, asyncOperationHandle);
			return entry;
		}

		private static void SettleIfDone<T>(Entry entry, AsyncOperationHandle<T> handle) where T : UnityEngine.Object
		{
			if (!entry.IsDone && handle.IsValid() && handle.IsDone)
			{
				OnLoaded(entry, handle);
			}
		}

		private static void OnLoaded<T>(Entry entry, AsyncOperationHandle<T> op) where T : UnityEngine.Object
		{
			if (!entry.IsDone && entry.RefCount > 0)
			{
				if (op.Status != (AsyncOperationStatus)(1) || (UnityEngine.Object)(op.Result) == (UnityEngine.Object)(null))
				{
					UnityEngine.Debug.LogError(($"[RenderAssetLoader] 加载失败: {entry.Address} ({typeof(T).Name}) {op.OperationException}"));
					RenderAssetLoader.Forget((RenderAssetLoader.Entry)(entry));
					((RenderAssetLoader.Entry)(entry)).Finish((UnityEngine.Object)(null));
				}
				else
				{
					((RenderAssetLoader.Entry)(entry)).Finish((UnityEngine.Object)(op.Result));
				}
			}
		}

		private static void Forget(Entry entry)
		{
			Entry value = default;
						goto __obf_state_53_default;
			__obf_state_53_default:
				if (s_Entries.TryGetValue(entry.Key, out value))
				{
					goto __obf_state_53_0;
				}
				return;
			__obf_state_53_2:
				s_Entries.Remove(entry.Key);
				return;
			__obf_state_53_0:
				if (value == entry)
				{
					goto __obf_state_53_2;
				}
				return;


		}

		internal unsafe static void Release(Entry entry)
		{
			if (entry == null)
			{
				return;
			}
						goto __obf_state_54_default;
			__obf_state_54_0:
				Addressables.Release((entry.Handle));
				goto IL_0020;
			__obf_state_54_default:
				if ((entry.RefCount -= 1) <= 0)
				{
					goto __obf_state_54_3;
				}
				return;
			__obf_state_54_3:
				entry.Completed = null;
				RenderAssetLoader.Forget((RenderAssetLoader.Entry)(entry));
				if (((AsyncOperationHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref entry.Handle)))->IsValid())
				{
					goto __obf_state_54_0;
				}
				goto IL_0020;
			__obf_state_54_2:
				{
					entry.Handle = default;
					entry.Asset = null;
					return;
				}
			IL_0020:
				goto __obf_state_54_2;


		}
	}
}
