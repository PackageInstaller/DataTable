using UnityEngine;

namespace IQIGame.Rendering;

public class GlobalRTRegister : MonoBehaviour
{
	public GameRenderPostProcess.GlobalTextureType texType;

	private void OnEnable()
	{
		GameRenderPostProcess.Instance.RequireGlobalTexture(texType, this);
	}

	private void OnDisable()
	{
		GameRenderPostProcess.Instance.ReleaseGlobalTexture(texType, this);
	}

	private void OnDestroy()
	{
		GameRenderPostProcess.Instance.ReleaseGlobalTexture(texType, this);
	}
}
