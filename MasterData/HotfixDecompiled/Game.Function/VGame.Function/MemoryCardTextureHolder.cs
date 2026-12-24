namespace VGame.Function
{
	[DisallowMultipleComponent]
	public sealed class MemoryCardTextureHolder : MonoBehaviour
	{
		private static readonly List<MemoryCardTextureHolder> s_holders = new List<MemoryCardTextureHolder>();

		private string _fileName;

		public void Hold(string fileName)
		{
			int num = 0;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = obj;
					s_holders.Add(this);
					goto IL_00a7;
				case 2:
					obj2 = obj;
					if (!s_holders.Contains(this))
					{
						obj = obj2;
						num = 5;
						break;
					}
					goto IL_00a7;
				case 3:
					obj2 = _fileName;
					_fileName = fileName;
					if (!string.IsNullOrEmpty(fileName))
					{
						obj = obj2;
						num = 2;
						break;
					}
					goto IL_00a7;
				default:
					num = ((_fileName == fileName) ? 1 : 3);
					break;
				case 1:
					MemoryCardTextureCache.Release((string)(fileName));
					return;
				case 4:
					{
						MemoryCardTextureCache.Release((string)(obj));
						return;
					}
					IL_00a7:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		public static void ReleaseDestroyed()
		{
			int num = 2;
			int num2 = default;
			MemoryCardTextureHolder memoryCardTextureHolder = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					((MemoryCardTextureHolder)(memoryCardTextureHolder)).ReleaseHeld();
					break;
				default:
					num2 = s_holders.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0049;
				case 3:
					if (!string.IsNullOrEmpty(memoryCardTextureHolder._fileName))
					{
						goto IL_0076;
					}
					goto IL_00e6;
				case 6:
					memoryCardTextureHolder = s_holders[num2];
					if ((UnityEngine.Object)(memoryCardTextureHolder) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_00e6;
				case 1:
					num2 -= 1;
					goto IL_0049;
				case 0:
					{
						s_holders.RemoveAt(num2);
						goto IL_0076;
					}
					IL_00e6:
					if ((object)memoryCardTextureHolder != null)
					{
						num = 4;
						continue;
					}
					break;
					IL_0076:
					num = 1;
					continue;
					IL_0049:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		private void ReleaseHeld()
		{
			string fileName = _fileName;
			_fileName = null;
			MemoryCardTextureCache.Release((string)(fileName));
		}

		private void OnDestroy()
		{
			((MemoryCardTextureHolder)(this)).ReleaseHeld();
			s_holders.Remove(this);
		}
	}
}
