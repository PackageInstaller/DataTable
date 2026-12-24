namespace YIUIFramework
{
	public class YIUIUpdateHelper
	{
		public static void ListenUpdate(GameObject go, Action updateAction)
		{
			if (WrappersManagerImpl.IsPatched(1633))
			{
				WrappersManagerImpl.GetPatch(1633).__Gen_Wrap_12(go, updateAction);
				return;
			}
			YIUIUpdateBehaviour yIUIUpdateBehaviour = go.GetComponent<YIUIUpdateBehaviour>();
			if (!yIUIUpdateBehaviour)
			{
				yIUIUpdateBehaviour = go.AddComponent<YIUIUpdateBehaviour>();
			}
			yIUIUpdateBehaviour.UpdateActionHash.Add(updateAction);
		}

		public static void UnListenUpdate(GameObject go, Action updateAction)
		{
			if (WrappersManagerImpl.IsPatched(1663))
			{
				WrappersManagerImpl.GetPatch(1663).__Gen_Wrap_12(go, updateAction);
				return;
			}
			YIUIUpdateBehaviour yIUIUpdateBehaviour = go.GetComponent<YIUIUpdateBehaviour>();
			if (!yIUIUpdateBehaviour)
			{
				yIUIUpdateBehaviour = go.AddComponent<YIUIUpdateBehaviour>();
			}
			yIUIUpdateBehaviour.UpdateActionHash.Remove(updateAction);
		}
	}
}
