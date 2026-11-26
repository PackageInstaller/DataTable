using Cinemachine;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using UnityEngine.Rendering.Azur;

public class PetHouseFilterController : MonoBehaviour
{
	public DepthOfField depthOfField;

	public BiologyAvatar BiologyData;

	public CinemachineVirtualCamera camera;

	public float endValue = 15f;

	public bool avatarEffectRenderQueueOffset;

	private void Start()
	{
		BiologyData = null;
		Volume[] componentsInChildren = GetComponentsInChildren<Volume>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			foreach (VolumeComponent component in componentsInChildren[i].profile.components)
			{
				if ((bool)(component as DepthOfField))
				{
					depthOfField = component as DepthOfField;
				}
			}
		}
		CinemachineVirtualCamera[] componentsInChildren2 = GetComponentsInChildren<CinemachineVirtualCamera>();
		foreach (CinemachineVirtualCamera cinemachineVirtualCamera in componentsInChildren2)
		{
			camera = cinemachineVirtualCamera;
		}
		SetBiologyData();
		SetEndValue();
	}

	private void OnEnable()
	{
		SetBiologyData();
		SetEndValue();
	}

	public void SetBiologyData()
	{
		BiologyData = GetComponentInChildren<BiologyAvatar>();
		if (!BiologyData || !avatarEffectRenderQueueOffset)
		{
			return;
		}
		Renderer[] componentsInChildren = BiologyData.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] materials = componentsInChildren[i].materials;
			foreach (Material material in materials)
			{
				if (material.renderQueue >= 3000)
				{
					int renderQueue = Mathf.Min(material.renderQueue + 1000, 4999);
					material.renderQueue = renderQueue;
				}
			}
		}
	}

	public void SetEndValue(float configHeight = -1f)
	{
		if (!(camera == null) && !(BiologyData == null) && !(depthOfField == null))
		{
			float num = Vector3.Dot(BiologyData.transform.position - camera.transform.position, camera.transform.forward);
			float num2 = ((configHeight >= 0f) ? configHeight : BiologyData.halfHeight);
			endValue = num + num2;
			depthOfField.gaussianEnd.value = endValue;
		}
	}
}
