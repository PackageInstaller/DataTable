using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class MirrorReflectionScript : MonoBehaviour
{
	private MirrorCameraScript m_childScript;

	private void Start()
	{
		m_childScript = gameObject.transform.parent.gameObject.GetComponentInChildren<MirrorCameraScript>();
		if (m_childScript == null)
		{
			Debug.LogError("Child script (MirrorCameraScript) should be in sibling object");
		}
	}

	private void OnWillRenderObject()
	{
		m_childScript.RenderMirror();
	}
}
