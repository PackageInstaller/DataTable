using DG.Tweening;
using UnityEngine;

public class UnitShadowGlitch : HotBehaviour
{
	public GameObject testGo;

	[SerializeField]
	public Material material;

	[SerializeField]
	private float _glitchDuration = 1f;

	public void DoGlitch(GameObject spine, Color color)
	{
		CreateGlitchShadow(spine, color);
	}

	private void CreateGlitchShadow(GameObject spine, Color color)
	{
		if (!(spine == null))
		{
			GameObject copyGo = CreateShadow(spine, color);
			copyGo.transform.parent = spine.transform;
			copyGo.transform.localPosition = new Vector3(0f, 0f, -0.01f);
			copyGo.transform.localRotation = Quaternion.Euler(Vector3.zero);
			copyGo.transform.localScale = Vector3.one;
			DOTween.Sequence().AppendCallback(() =>
			{
				copyGo.GetComponent<Renderer>().material.DOFloat(1f, "_Progress", _glitchDuration * 0.5f).SetLoops(2, LoopType.Yoyo);
				copyGo.transform.DOShakeScale(_glitchDuration * 0.5f, new Vector3(0.1f, 0f, 0f), 20, 0f, fadeOut: false);
			}).AppendInterval(_glitchDuration)
				.AppendCallback(() =>
				{
					Complete(copyGo);
				});
		}
	}

	public GameObject CreateShadow(GameObject spine, Color color)
	{
		MeshFilter component = spine.GetComponent<MeshFilter>();
		MeshRenderer component2 = spine.GetComponent<MeshRenderer>();
		if (component == null || component2 == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("Glitch");
		gameObject.layer = LayerMask.NameToLayer("Effect");
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		Mesh mesh = Object.Instantiate(component.sharedMesh);
		meshFilter.mesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		Material sharedMaterial = component2.sharedMaterial;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		component2.GetPropertyBlock(materialPropertyBlock);
		Material material = Object.Instantiate(this.material);
		material.SetTexture("_MainTex", sharedMaterial.GetTexture("_MainTex"));
		material.SetFloat("_ZTEST", sharedMaterial.GetFloat("_ZTEST"));
		material.SetFloat("_DepthAngle", materialPropertyBlock.GetFloat("_DepthAngle"));
		material.SetColor("_Color", color);
		meshRenderer.material = material;
		return gameObject;
	}

	private void Complete(GameObject go)
	{
		Object.Destroy(go.GetComponent<Renderer>().material);
		Object.Destroy(go);
	}
}
