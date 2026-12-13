using UnityEngine;

public class FsrRenderPreview : MonoBehaviour
{
	[SerializeField]
	public bool m_enableFsr = true;

	[SerializeField]
	public FSRGrade m_fsrGrade;

	[SerializeField]
	public bool m_highRes = true;

	private Camera m_mainCamera;

	private BJCustomRender m_bjCustomRender;
}
