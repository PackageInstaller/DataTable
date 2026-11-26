using UnityEngine;

namespace Azur.Gameplay.EditorTool;

[ExecuteInEditMode]
public class WorldItemEditorMono : MonoBehaviour
{
	private GameObject m_DrawGameobject;

	public void SetNeedDraw(GameObject go)
	{
		m_DrawGameobject = go;
	}

	private void OnDrawGizmos()
	{
		if (m_DrawGameobject != null)
		{
			Renderer[] componentsInChildren = m_DrawGameobject.GetComponentsInChildren<Renderer>();
			Bounds bounds = new Bounds(m_DrawGameobject.transform.position, Vector3.zero);
			Renderer[] array = componentsInChildren;
			foreach (Renderer renderer in array)
			{
				bounds.Encapsulate(renderer.bounds);
			}
			Gizmos.DrawWireCube(bounds.center, bounds.size);
		}
	}
}
