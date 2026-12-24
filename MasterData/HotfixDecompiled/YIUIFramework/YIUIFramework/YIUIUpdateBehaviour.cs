namespace YIUIFramework
{
	public class YIUIUpdateBehaviour : MonoBehaviour
	{
		public HashSet<Action> UpdateActionHash = new HashSet<Action>();

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1664))
			{
				WrappersManagerImpl.GetPatch(1664).__Gen_Wrap_11(this);
				return;
			}
			foreach (Action item in UpdateActionHash)
			{
				item?.Invoke();
			}
		}
	}
}
