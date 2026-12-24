namespace VGame.YIUI
{
	[CreateAssetMenu(fileName = "VGameRedDotStyleConfig", menuName = "YIUI/红点样式配置")]
	public class VGameRedDotStyleConfig : ScriptableObject
	{
		[Serializable]
		public class StyleEntry
		{
			public ERedDotStyle Style;

			public GameObject Prefab;
		}

		public List<StyleEntry> Styles = new List<StyleEntry>();

		public bool TryGetPrefab(ERedDotStyle style, out GameObject prefab)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_00de;
				case 3:
					num = ((num2 < Styles.Count) ? 1 : 4);
					break;
				case 6:
					prefab = Styles[num2].Prefab;
					return (UnityEngine.Object)(prefab) != (UnityEngine.Object)(null);
				case 1:
					if (Styles[num2] != null)
					{
						num = 5;
						break;
					}
					goto IL_009c;
				case 5:
					if (Styles[num2].Style == style)
					{
						num = 6;
						break;
					}
					goto IL_009c;
				default:
					num2 = 0;
					goto IL_00de;
				case 4:
					{
						prefab = null;
						return (byte)(0) != 0;
					}
					IL_00de:
					num = 3;
					break;
					IL_009c:
					num = 2;
					break;
				}
			}
		}
	}
}
