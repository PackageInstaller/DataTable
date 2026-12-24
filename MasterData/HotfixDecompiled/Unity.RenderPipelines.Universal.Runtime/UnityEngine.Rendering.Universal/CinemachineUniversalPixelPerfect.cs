namespace UnityEngine.Rendering.Universal
{
	[MovedFrom("UnityEngine.Experimental.Rendering.Universal")]
	[AddComponentMenu("")]
	public class CinemachineUniversalPixelPerfect : MonoBehaviour
	{
		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(271))
			{
				WrappersManagerImpl.GetPatch(271).__Gen_Wrap_1(this);
			}
			else
			{
				Debug.LogError("CinemachineUniversalPixelPerfect is now deprecated and doesn't function properly. Instead, use the one from Cinemachine v2.4.0 or newer.");
			}
		}
	}
}
