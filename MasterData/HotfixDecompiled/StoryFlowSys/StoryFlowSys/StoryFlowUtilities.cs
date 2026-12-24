namespace StoryFlowSys
{
	public static class StoryFlowUtilities
	{
		public static void CommonDestroy(UnityEngine.Object go, bool destroyImmediately = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(go));
					return;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(go));
					return;
				}
				if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = (destroyImmediately ? 2 : 1);
			}
		}
	}
}
