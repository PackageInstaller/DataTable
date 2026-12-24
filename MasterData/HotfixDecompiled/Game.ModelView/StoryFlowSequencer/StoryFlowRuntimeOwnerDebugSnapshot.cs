namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRuntimeOwnerDebugSnapshot(string ownerName, string ownerType, UnityEngine.Object ownerObject, int submissionCount)
	{
		public static readonly StoryFlowRuntimeOwnerDebugSnapshot[] EmptyArray = new StoryFlowRuntimeOwnerDebugSnapshot[0];

		public readonly string ownerName = ownerName;

		public readonly string ownerType = ownerType;

		public readonly UnityEngine.Object ownerObject = ownerObject;

		public readonly int submissionCount = submissionCount;

		internal static string GetOwnerName(object owner)
		{
			if (owner != null)
			{
				int num = 2;
				UnityEngine.Object obj = default;
				while (true)
				{
					switch (num)
					{
					default:
						obj = owner as UnityEngine.Object;
						num = ((!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null)) ? 1 : 0);
						break;
					case 0:
						return ((UnityEngine.Object)(obj)).name;
					case 4:
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("<destroyed:"), (string)(owner.GetType().Name), (string)(">"));
					case 1:
						num = ((owner is UnityEngine.Object) ? 4 : 3);
						break;
					case 3:
						return owner.ToString();
					}
				}
			}
			return "<none>";
		}

		internal static string GetOwnerTypeName(object owner)
		{
			if (owner != null)
			{
				return 0 switch
				{
					_ => owner.GetType().Name, 
				};
			}
			return "<none>";
		}
	}
}
