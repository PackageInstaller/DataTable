using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class LightningHelper : MonoBehaviour
{
	public class lightningParam
	{
		public LineRendererHelper lightning;

		public Renderer renderer;

		public float timer;

		public float timerUnhook;

		public float timerDuration;
	}

	public float rateOverTime;

	public float rateOverDistance;

	public Vector2 countRandom = Vector2.one;

	[Space(10f)]
	public LineRendererHelper prefab;

	public Vector2 prefabUnhook = Vector2.one;

	public Vector2 prefabDuration = Vector2.one;

	[Space(10f)]
	public LayerMask fitColLayerMask = 4113;

	public float fitColDisRadius;

	[Space(10f)]
	public Vector2 segmentRandom = Vector2.one * 10f;

	public Vector2 widthMultiRandom = Vector2.one;

	[GradientUsage(true)]
	public Gradient mainColorRandom = new Gradient();

	public Vector2 vertexOffsetTexOffset = Vector2.zero;

	public AnimationCurve dissolutionCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	private float sumTime;

	private Vector3 lastPosition;

	private float sumDistance;

	private List<lightningParam> lightnings = new List<lightningParam>();

	private MaterialPropertyBlock props;

	private void OnEnable()
	{
		sumTime = 0f;
		lastPosition = transform.position;
		sumDistance = 0f;
		props = new MaterialPropertyBlock();
	}

	private void OnDisable()
	{
		for (int num = lightnings.Count - 1; num >= 0; num--)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(lightnings.get_Item(num).lightning.gameObject);
			}
			else
			{
				Object.DestroyImmediate(lightnings.get_Item(num).lightning.gameObject);
			}
		}
		lightnings.Clear();
	}

	private void Update()
	{
		sumTime += Time.deltaTime;
		if (rateOverTime > 0f && sumTime >= 1f / rateOverTime)
		{
			GenerateSingle();
			sumTime = 0f;
		}
		sumDistance += Vector3.Distance(lastPosition, transform.position);
		lastPosition = transform.position;
		if (rateOverDistance > 0f && sumDistance >= rateOverDistance)
		{
			GenerateSingle();
			sumDistance = 0f;
		}
		for (int num = lightnings.Count - 1; num >= 0; num--)
		{
			lightningParam lightningParam2 = lightnings.get_Item(num);
			lightningParam2.timer += Time.deltaTime;
			if ((bool)lightningParam2.renderer)
			{
				lightningParam2.renderer.AZGetPropertyBlock("LightningHelper", props);
				props.SetFloat("_Dissolution", dissolutionCurve.Evaluate(lightningParam2.timer / lightningParam2.timerDuration));
				lightningParam2.renderer.AZSetPropertyBlock("LightningHelper", props);
			}
			if (lightningParam2.timer <= lightningParam2.timerUnhook && lightningParam2.lightning.ctrlPoints.Count > 0)
			{
				lightningParam2.lightning.ctrlPoints.get_Item(0).position = transform.position;
			}
			if (lightningParam2.timer > lightningParam2.timerDuration)
			{
				if (Application.isPlaying)
				{
					Object.Destroy(lightningParam2.lightning.gameObject);
				}
				else
				{
					Object.DestroyImmediate(lightningParam2.lightning.gameObject);
				}
				lightnings.RemoveAt(num);
			}
		}
	}

	private void GenerateSingle()
	{
		if (prefab == null || !enabled || gameObject.layer.Equals(LayerMask.NameToLayer("Hidden")))
		{
			return;
		}
		int num = Mathf.RoundToInt(Random.Range(countRandom.x, countRandom.y));
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = FindHitPointDown();
			if (!(Vector3.Distance(vector, transform.position) < 0.01f))
			{
				LineRendererHelper lineRendererHelper = Object.Instantiate(prefab);
				lineRendererHelper.gameObject.SetActive(value: true);
				Renderer component = lineRendererHelper.GetComponent<Renderer>();
				if ((bool)component)
				{
					component.AZGetPropertyBlock("LightningHelper", props);
					float num2 = Random.Range(vertexOffsetTexOffset.x, vertexOffsetTexOffset.y);
					props.SetVector("_VertexOffsetTex_ST", new Vector4(1f, 1f, num2, 0f - num2));
					props.SetColor("_MainColor", mainColorRandom.Evaluate(Random.value));
					component.AZSetPropertyBlock("LightningHelper", props);
				}
				LineRendererHelper component2 = lineRendererHelper.GetComponent<LineRendererHelper>();
				if ((bool)component2)
				{
					component2.segment = Mathf.Max(1f, Random.Range(segmentRandom.x, segmentRandom.y));
					component2.widthMulti = Random.Range(widthMultiRandom.x, widthMultiRandom.y);
				}
				lightningParam lightningParam2 = new lightningParam();
				lightningParam2.lightning = lineRendererHelper;
				lightningParam2.renderer = component;
				lightningParam2.timer = 0f;
				lightningParam2.timerUnhook = Random.Range(prefabUnhook.x, prefabUnhook.y);
				lightningParam2.timerDuration = Random.Range(prefabDuration.x, prefabDuration.y);
				if (lightningParam2.lightning.ctrlPoints.Count > 1)
				{
					lightningParam2.lightning.ctrlPoints.get_Item(0).position = transform.position;
					lightningParam2.lightning.ctrlPoints.get_Item(1).position = vector;
				}
				lightnings.Add(lightningParam2);
			}
		}
	}

	private Vector3 FindHitPointDown()
	{
		if (Physics.SphereCast(new Ray(transform.position, Random.onUnitSphere), 0.1f, out var hitInfo, fitColDisRadius, fitColLayerMask))
		{
			Debug.Log(name + " hit shpere:" + hitInfo.collider.gameObject.name + hitInfo.normal.ToString());
		}
		if (hitInfo.collider != null)
		{
			return hitInfo.point;
		}
		return transform.position;
	}
}
