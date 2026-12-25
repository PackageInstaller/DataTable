using System.Collections.Generic;
using UnityEngine;

public class NewCharacterPreview : MonoBehaviour
{
	[SerializeField]
	public bool m_enableCharacterOutline = true;

	[SerializeField]
	public bool m_enablePostOutline = true;

	[SerializeField]
	public NewCharacterPass m_newCharacterPass;

	[SerializeField]
	public Camera m_mainCamera;

	[SerializeField]
	public List<Renderer> m_characterRenderers;

	private BJCustomRender m_bjCustomRender;
}
