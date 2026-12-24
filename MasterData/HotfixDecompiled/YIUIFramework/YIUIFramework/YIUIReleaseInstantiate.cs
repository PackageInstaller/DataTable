namespace YIUIFramework
{
	public class YIUIReleaseInstantiate : MonoBehaviour
	{
		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1643))
			{
				WrappersManagerImpl.GetPatch(1643).__Gen_Wrap_11(this);
			}
			else
			{
				YIUIFactory.Destroy(gameObject);
			}
		}
	}
}
