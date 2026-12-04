using IQIGame.Rendering;
using UnityEngine;

[ExecuteAlways]
public class CameraLookAtHelper : MonoBehaviour
{
	private void LateUpdate()
	{
		GameRender.Instance.SetWorldPlayerCenter(transform.position);
	}
}
