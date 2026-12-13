using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[ExecuteInEditMode]
public class AuraController : MonoBehaviour
{
	public Material sourceMaterial;

	public float auraMargin = 0.75f;

	private Projector projector;

	private float resultRadius;

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawWireSphere(transform.position, resultRadius);
	}

	private void Start()
	{
		projector = GetComponent<Projector>();
		projector.material = new Material(sourceMaterial);
		UpdateMaterialAndProjector();
	}

	private void Update()
	{
		UpdateMaterialAndProjector();
	}

	public void UpdateMaterialAndProjector()
	{
		resultRadius = gameObject.transform.lossyScale.x + auraMargin;
		projector.material.SetVector("_AuraSourcePosition", transform.position);
		projector.material.SetFloat("_MaskDistance", gameObject.transform.lossyScale.x);
		projector.nearClipPlane = 0f - resultRadius;
		projector.farClipPlane = resultRadius;
		projector.orthographicSize = resultRadius;
	}

	public void AssignSourceMaterial()
	{
		projector.material = sourceMaterial;
	}

	public void UpdateAllMaterialInstances()
	{
		AuraController[] array = Object.FindObjectsOfType<AuraController>();
		for (int i = 0; i < array.Length; i++)
		{
			Projector component = array[i].gameObject.GetComponent<Projector>();
			if (component.material.name == sourceMaterial.name)
			{
				component.material = new Material(sourceMaterial);
			}
		}
	}
}
