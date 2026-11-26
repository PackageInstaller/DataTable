using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(BoxCollider))]
public class SceneQuickCulling : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private BoxCollider _collider;

	[HideInInspector]
	public bool culled;

	[SerializeField]
	private int showCount;

	public bool gizmosRenderCube = true;

	public bool hideGrass;

	public bool hidePlants;

	private BoxCollider collider
	{
		get
		{
			if (!_collider)
			{
				_collider = GetComponent<BoxCollider>();
				_collider.isTrigger = true;
			}
			return _collider;
		}
	}

	private void OnValueChanged_HideGrass()
	{
	}

	private void OnValueChanged_HidePlants()
	{
	}

	private void Awake()
	{
		if (_collider != null)
		{
			_collider.isTrigger = true;
		}
	}

	private void OnDestroy()
	{
	}

	private void OnDrawGizmosSelected()
	{
		if (gizmosRenderCube)
		{
			Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
			Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
			Gizmos.DrawCube(collider.center, collider.size);
		}
	}

	public void DoCull()
	{
		if (culled)
		{
			Restore();
		}
		LODGroup[] array = Object.FindObjectsOfType<LODGroup>(includeInactive: false);
		foreach (LODGroup lODGroup in array)
		{
			LOD[] lODs = lODGroup.GetLODs();
			LOD? lOD = ((lODs != null) ? new LOD?(lODs[0]) : ((LOD?)null));
			if (lOD.HasValue && lOD.Value.renderers.Length != 0 && !(lOD.Value.renderers[0] == null) && !collider.bounds.Intersects(lOD.Value.renderers[0].bounds))
			{
				lODGroup.gameObject.SetActive(value: false);
				showCount++;
			}
		}
		TerrainCollider[] array2 = Object.FindObjectsOfType<TerrainCollider>(includeInactive: false);
		foreach (TerrainCollider terrainCollider in array2)
		{
			if (!collider.bounds.Intersects(terrainCollider.bounds))
			{
				terrainCollider.gameObject.GetComponent<Terrain>().gameObject.SetActive(value: false);
				showCount++;
			}
		}
		MeshRenderer[] array3 = Object.FindObjectsOfType<MeshRenderer>(includeInactive: false);
		foreach (MeshRenderer meshRenderer in array3)
		{
			if (!collider.bounds.Intersects(meshRenderer.bounds))
			{
				meshRenderer.gameObject.SetActive(value: false);
				showCount++;
			}
		}
		culled = true;
	}

	public void Restore()
	{
		LODGroup[] array = Object.FindObjectsOfType<LODGroup>(includeInactive: true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: true);
		}
		Terrain[] array2 = Object.FindObjectsOfType<Terrain>(includeInactive: true);
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].gameObject.SetActive(value: true);
		}
		MeshRenderer[] array3 = Object.FindObjectsOfType<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in array3)
		{
			if (!meshRenderer.gameObject.activeSelf)
			{
				meshRenderer.gameObject.SetActive(value: true);
			}
		}
		showCount = 0;
		culled = false;
	}
}
