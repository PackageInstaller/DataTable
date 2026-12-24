namespace Slate.ActionClips
{
	[Serializable]
	public class CAnimEmoTransClipParams
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorSentiment, ValueDropdownItem> <>9__1_0;

			internal ValueDropdownItem <EmoConfig>b__1_0(CEditorSentiment x)
			{
				return new ValueDropdownItem($"{((CEditorSentiment)(x)).ID}-{((CEditorSentiment)(x)).Sentiment} [{((CEditorSentiment)(x)).Detail}]", ((CEditorSentiment)(x)).ID);
			}
		}

		[SerializeField]
		[Tooltip("情绪")]
		public int emo;

		private IEnumerable EmoConfig()
		{
			int num = 1;
			Func<CEditorSentiment, ValueDropdownItem> func = default;
			List<CEditorSentiment> list = default;
			while (true)
			{
				List<CEditorSentiment> list2;
				Func<CEditorSentiment, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = ((TbCEditorSentiment)(((Tables)(CfgManager.tables)).TbCEditorSentiment)).DataList;
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_006f;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__1_0 = (CEditorSentiment x) => new ValueDropdownItem($"{((CEditorSentiment)(x)).ID}-{((CEditorSentiment)(x)).Sentiment} [{((CEditorSentiment)(x)).Detail}]", ((CEditorSentiment)(x)).ID));
					goto IL_006f;
				case 0:
					{
						return ((IEnumerable<CEditorSentiment>)(list)).Select((Func<CEditorSentiment, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}
	}
}
