namespace Game.Base.UniScript.CanvasCore.Design
{
	public static class UndoUtility
	{
		private static bool needUndo;

		public static string lastOperationName
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					default:
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							num = 0;
							break;
						}
						goto IL_0057;
					case 0:
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Add((1590025231), (-1167986563))));
						goto IL_0057;
					case 2:
						{
							field = (string)obj;
							return;
						}
						IL_0057:
						obj = obj2;
						num = 2;
						break;
					}
				}
			}
		}

		[Conditional("UNITY_EDITOR")]
		private static void NewUndoRecord(object target, string name)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void RecordObject(object target, string name)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void RecordObjectComplete(object target, string name)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void SetDirty(object target)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void RecordObject(object target, string name, Action operation)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void RecordObjectComplete(object target, string name, Action operation)
		{
		}

		public static string GetLastOperationNameOr(string operation)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(UndoUtility.lastOperationName))
					{
						break;
					}
					return operation;
				case 1:
					return UndoUtility.lastOperationName;
				}
				num = 1;
			}
		}

		public static void CheckUndo(object target, string name)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((0x440EFA71 ^ 1226018191));
			}
		}

		public static void CheckDirty(object target)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((315548286));
			}
		}
	}
}
