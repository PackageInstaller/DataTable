namespace VGame.Function
{
	public static class MemoryCardTextureCache
	{
		private sealed class Entry
		{
			public Texture2D Texture;

			public int Refs;
		}

		private static readonly Dictionary<string, Entry> s_entries = new Dictionary<string, Entry>();

		public static Texture2D Acquire(string fileName)
		{
			int num = 1;
			Entry value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!(UnityEngine.Object)(value.Texture) == (UnityEngine.Object)(null)) ? 4 : 2);
					break;
				case 2:
					s_entries.Remove(fileName);
					return null;
				default:
					if (!string.IsNullOrEmpty(fileName))
					{
						num = 0;
						break;
					}
					goto IL_0077;
				case 0:
					if (s_entries.TryGetValue(fileName, out value))
					{
						num = 3;
						break;
					}
					goto IL_0077;
				case 4:
					{
						value.Refs += 1;
						return value.Texture;
					}
					IL_0077:
					return null;
				}
			}
		}

		public static Texture2D Add(string fileName, Texture2D texture)
		{
			int num = 4;
			Texture2D texture2D = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (string.IsNullOrEmpty(fileName))
					{
						goto IL_0042;
					}
					num = 2;
					break;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(texture));
					goto IL_0036;
				default:
					if (!(UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0042;
				case 3:
					if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(texture))
					{
						num = 0;
						break;
					}
					goto IL_0036;
				case 2:
					texture2D = MemoryCardTextureCache.Acquire((string)(fileName));
					num = ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null) ? 3 : 1);
					break;
				case 1:
					{
						s_entries[fileName] = new Entry
						{
							Texture = texture,
							Refs = (1)
						};
						return texture;
					}
					IL_0036:
					return texture2D;
					IL_0042:
					return texture;
				}
			}
		}

		public static void Release(string fileName)
		{
			Entry value = default;
						goto __obf_state_112_default;
			__obf_state_112_default:
				if (!string.IsNullOrEmpty(fileName))
				{
					goto __obf_state_112_2;
				}
				return;
			__obf_state_112_0:
				s_entries.Remove(fileName);
				if ((UnityEngine.Object)(value.Texture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_112_3;
				}
				return;
			__obf_state_112_4:
				if ((value.Refs -= ExprUtility.Xor((-2097817526), (-2097817525))) > 0)
				{
					return;
				}
				goto __obf_state_112_0;
			__obf_state_112_2:
				if (!s_entries.TryGetValue(fileName, out value))
				{
					return;
				}
				goto __obf_state_112_4;
			__obf_state_112_3:
				UnityEngine.Object.Destroy((UnityEngine.Object)(value.Texture));
				return;


		}
	}
}
