using DG.Tweening;
using UnityEngine;

public class UnitShadowEffect : HotBehaviour
{
	public GameObject testGo;

	[SerializeField]
	private float _shakeDuration = 1f;

	[SerializeField]
	private float _shakeIntensity = 0.12f;

	[SerializeField]
	private Color[] _ourShakeColors;

	[SerializeField]
	private Color[] _enemyShakeColors;

	[SerializeField]
	private float _scaleDuration = 1f;

	[SerializeField]
	private float _scaleIntensity = 1.2f;

	[SerializeField]
	private Color _ourScaleColor = Color.cyan;

	[SerializeField]
	private Color _enemyScaleColor = Color.red;

	public static UnitShadowEffect Create(Transform ts)
	{
		return LogicUtils.AddChild<UnitShadowEffect>(ts, "Battle/BattlePrefabs/UnitShadowEffect.prefab", -1, string.Empty);
	}

	public void DoShake(GameObject spine, bool isEnemy)
	{
		Color[] array = ((!isEnemy) ? _ourShakeColors : _enemyShakeColors);
		for (int i = 0; i < array.Length; i++)
		{
			CreateShakeShadow(spine, array[i]);
		}
	}

	public void DoScale(GameObject spine, bool isEnemy)
	{
		Color color = _ourScaleColor;
		if (isEnemy)
		{
			color = _enemyScaleColor;
		}
		CreateScaleShadow(spine, color);
	}

	private void CreateShakeShadow(GameObject spine, Color color)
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
				copyGo.GetComponent<Renderer>().material.DOFade(0f, _shakeDuration);
				copyGo.transform.DOShakePosition(_shakeDuration, _shakeIntensity, 50);
			}).AppendInterval(_shakeDuration)
				.AppendCallback(() =>
				{
					Complete(copyGo);
				});
		}
	}

	private void CreateScaleShadow(GameObject spine, Color color)
	{
		if (!(spine == null))
		{
			GameObject copyGo = CreateShadow(spine, color);
			copyGo.transform.parent = spine.transform;
			copyGo.transform.localPosition = new Vector3(0f, 0f, 0.01f);
			copyGo.transform.localRotation = Quaternion.Euler(Vector3.zero);
			copyGo.transform.localScale = Vector3.one;
			DOTween.Sequence().AppendCallback(() =>
			{
				copyGo.GetComponent<Renderer>().material.DOFade(0f, _scaleDuration);
				copyGo.transform.DOScale(new Vector3(_scaleIntensity, _scaleIntensity, 1f), _scaleDuration);
			}).AppendInterval(_scaleDuration)
				.AppendCallback(() =>
				{
					Complete(copyGo);
				});
		}
	}

	private GameObject CreateShadow(GameObject spine, Color color)
	{
		MeshFilter component = spine.GetComponent<MeshFilter>();
		MeshRenderer component2 = spine.GetComponent<MeshRenderer>();
		if (component == null || component2 == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("Shadow");
		gameObject.layer = LayerMask.NameToLayer("Effect");
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		Mesh mesh = Object.Instantiate(component.sharedMesh);
		meshFilter.mesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		Material material = component2.material;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		component2.GetPropertyBlock(materialPropertyBlock);
		Material material2 = new Material(WMResources.Load<Shader>("Shaders/P05/UnitShadowEffect.shader"));
		material2.SetTexture("_MainTex", material.GetTexture("_MainTex"));
		material2.SetFloat("_ZTEST", material.GetFloat("_ZTEST"));
		material2.SetFloat("_DepthAngle", materialPropertyBlock.GetFloat("_DepthAngle"));
		material2.SetColor("_Color", color);
		meshRenderer.material = material2;
		return gameObject;
	}

	private void Complete(GameObject go)
	{
		Object.Destroy(go.GetComponent<Renderer>().material);
		Object.Destroy(go);
	}

	public void TestDoShake(bool isEnemy)
	{
		DoShake(testGo, isEnemy);
	}

	public void TestDoScale(bool isEnemy)
	{
		DoScale(testGo, isEnemy);
	}
}
