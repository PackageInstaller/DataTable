namespace VGame.YIUI.RubbingAssist
{
	public static class RubbingAssistRedPointHelper
	{
		public const int SkillRedPointId = 35;

		private static RedPointComponent Comp => ((Entity)(YIUIComponent.ClientScene)).RedPointComp();

		public static bool IsCardNew(int cardId)
		{
			int num = 1;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((RedPointComponent)(redPointComponent)).HasSys((35), (cardId));
				case 0:
					return (byte)(0) != 0;
				case 2:
					redPointComponent = RubbingAssistRedPointHelper.Comp;
					num = ((redPointComponent != null) ? 3 : 4);
					break;
				default:
					num = ((cardId > 0) ? 2 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		public static HashSet<int> SnapshotNewCardIds()
		{
			int num = 2;
			HashSet<int> hashSet = default;
			object obj2 = default;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					if (((HashSet<int>)(hashSet)).Count == 0)
					{
						goto IL_0064;
					}
					num = 1;
					continue;
				case 3:
					hashSet = (HashSet<int>)obj2;
					if (hashSet != null)
					{
						num = 5;
						continue;
					}
					goto IL_0064;
				case 0:
					obj = ((RedPointComponent)(redPointComponent)).GetSysList((35));
					goto IL_009a;
				case 4:
					obj = null;
					goto IL_009a;
				case 1:
					{
						return new HashSet<int>(hashSet);
					}
					IL_0064:
					return null;
					IL_009a:
					obj2 = obj;
					num = 3;
					continue;
				}
				RedPointComponent redPointComponent2 = RubbingAssistRedPointHelper.Comp;
				if (redPointComponent2 == null)
				{
					redPointComponent = redPointComponent2;
					num = 4;
				}
				else
				{
					redPointComponent = redPointComponent2;
					num = 0;
				}
			}
		}

		public static void ClearCardNewLocal(int cardId)
		{
			int num = 0;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 3:
				{
					RedPointComponent redPointComponent2 = RubbingAssistRedPointHelper.Comp;
					if (redPointComponent2 == null)
					{
						redPointComponent = redPointComponent2;
						num = 2;
					}
					else
					{
						redPointComponent = redPointComponent2;
						num = 1;
					}
					break;
				}
				default:
					if (cardId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((RedPointComponent)(redPointComponent)).RemoveSysList((35), (IList<int>)(new List<int> { cardId }));
					return;
				}
			}
		}

		public static void ClearAllNewLocal()
		{
			int num = 1;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((RedPointComponent)(redPointComponent)).RemoveSysList((35), (IList<int>)(null));
					return;
				}
				RedPointComponent redPointComponent2 = RubbingAssistRedPointHelper.Comp;
				if (redPointComponent2 == null)
				{
					redPointComponent = redPointComponent2;
					num = 2;
				}
				else
				{
					redPointComponent = redPointComponent2;
					num = 0;
				}
			}
		}
	}
}
