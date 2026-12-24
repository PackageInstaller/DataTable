namespace YIUIFramework
{
	public class DontDestroyOnLoadSelf : MonoBehaviour
	{
		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2671))
			{
				WrappersManagerImpl.GetPatch(2671).__Gen_Wrap_11(this);
			}
			else
			{
				UnityEngine.Object.DontDestroyOnLoad(this);
			}
		}
	}
}
