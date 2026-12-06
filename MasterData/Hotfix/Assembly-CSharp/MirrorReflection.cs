using UnityEngine;

public class MirrorReflection : MonoBehaviour
{
	public MirrorCamera mirrorCamera;

	private void OnWillRenderObject()
	{
		if (Camera.current != mirrorCamera)
		{
			mirrorCamera.RenderMirror();
		}
	}
}
