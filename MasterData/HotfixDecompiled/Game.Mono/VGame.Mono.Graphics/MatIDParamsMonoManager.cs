namespace VGame.Mono.Graphics
{
	public class MatIDParamsMonoManager : SingletonMono<MatIDParamsMonoManager>
	{
		public Dictionary<int, CharMatIDParamsMono> monoDict = new Dictionary<int, CharMatIDParamsMono>();

		public static HashSet<int> matFlagHashSet = new HashSet<int>();

		public static bool isForceActive;

		public static bool isActive
		{
			get
			{
				_ = isForceActive;
				return (byte)(1) != 0;
			}
		}

		public void AddMono(CharMatIDParamsMono mono)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (monoDict.ContainsKey(((UnityEngine.Object)(mono)).GetInstanceID()))
					{
						return;
					}
					break;
				case 1:
					monoDict.Add(((UnityEngine.Object)(mono)).GetInstanceID(), mono);
					return;
				}
				num = 1;
			}
		}

		public void RemoveMono(CharMatIDParamsMono mono)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (monoDict.ContainsKey(((UnityEngine.Object)(mono)).GetInstanceID()))
					{
						break;
					}
					return;
				case 0:
					monoDict.Remove(((UnityEngine.Object)(mono)).GetInstanceID());
					return;
				}
				num = 0;
			}
		}

		public bool CheckHasAnyMono()
		{
			return monoDict.Count > 0;
		}

		private new void OnDestroy()
		{
			int num = 0;
			Dictionary<int, CharMatIDParamsMono> dictionary2 = default;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 3:
					dictionary2.Clear();
					goto case 2;
				case 5:
				{
					HashSet<int> hashSet2 = matFlagHashSet;
					if (hashSet2 == null)
					{
						hashSet = hashSet2;
						num = 1;
					}
					else
					{
						hashSet = hashSet2;
						num = 4;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				default:
				{
					Dictionary<int, CharMatIDParamsMono> dictionary = monoDict;
					if (dictionary == null)
					{
						dictionary2 = dictionary;
						num = 2;
					}
					else
					{
						dictionary2 = dictionary;
						num = 3;
					}
					break;
				}
				case 4:
					((HashSet<int>)(hashSet)).Clear();
					return;
				}
			}
		}
	}
}
