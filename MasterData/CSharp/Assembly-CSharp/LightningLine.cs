using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using UnityEngine;

[ExecuteInEditMode]
public class LightningLine : MonoBehaviour
{
	[Header("Trigger")]
	public bool trigger = true;

	public float duration = 5f;

	[Header("Controller")]
	public Transform startPoint;

	public Transform endPoint;

	public Transform endPointSphereCtrl;

	[Header("Generate")]
	public Vector2 step = new Vector2(3f, 6f);

	public Vector2 chaosFactor = new Vector2(0.18f, 0.25f);

	public Vector2 singleDuration = new Vector2(0.05f, 0.08f);

	public Vector2 interval = new Vector2(0.01f, 0.03f);

	public Vector2 number = new Vector2(2f, 3f);

	public float maxCount = 20f;

	public GameObject collideGo;

	public float collideGoDuration = 1f;

	[Header("LineRenderer")]
	public Material material;

	public Vector2 width = new Vector2(0.01f, 0.02f);

	[GradientUsage(true)]
	public Gradient color = new Gradient();

	[Header("Fade")]
	public float fadeAlpha = 1f;

	private float timer;

	private float durationTimer;

	private float curInterval = 1f;

	private float curNumber = 1f;

	private List<LightningLineData> datas = new List<LightningLineData>();

	private MaterialPropertyBlock props;

	private GameObject child;

	private void OnEnable()
	{
		ClearChild();
		datas.Clear();
		trigger = true;
		timer = 0f;
		durationTimer = 0f;
		curInterval = UnityEngine.Random.Range(interval.x, interval.y);
		curNumber = UnityEngine.Random.Range(number.x, number.y);
		props = new MaterialPropertyBlock();
		child = new GameObject("child");
		child.layer = GetParentLayer();
		child.transform.SetParent(transform);
	}

	private void OnDisable()
	{
		datas.Clear();
		ClearChild();
	}

	private void ClearChild()
	{
		if ((bool)child && Application.isPlaying)
		{
			UnityEngine.Object.Destroy(child.gameObject);
		}
		child = null;
	}

	private void Update()
	{
		for (int num = datas.Count - 1; num >= 0; num--)
		{
			datas.get_Item(num).timer += Time.deltaTime;
			if ((bool)datas.get_Item(num).go && datas.get_Item(num).timer > datas.get_Item(num).duration && Application.isPlaying)
			{
				UnityEngine.Object.Destroy(datas.get_Item(num).go);
			}
			if ((bool)datas.get_Item(num).collideGo && datas.get_Item(num).timer > collideGoDuration && Application.isPlaying)
			{
				UnityEngine.Object.Destroy(datas.get_Item(num).collideGo);
			}
			if (datas.get_Item(num).timer > datas.get_Item(num).duration && datas.get_Item(num).timer > collideGoDuration)
			{
				datas.RemoveAt(num);
			}
		}
		if (startPoint == null || endPoint == null || material == null)
		{
			return;
		}
		if (trigger)
		{
			timer += Time.deltaTime;
			durationTimer += Time.deltaTime;
			if (duration > 0f && durationTimer > duration)
			{
				timer = 0f;
				durationTimer = 0f;
				trigger = false;
			}
		}
		if (trigger && timer > curInterval)
		{
			curNumber = ((curNumber > maxCount - (float)datas.Count) ? (maxCount - (float)datas.Count) : curNumber);
			for (int i = 0; (float)i < curNumber; i++)
			{
				DoGenerateSingle();
			}
			timer = 0f;
			curInterval = UnityEngine.Random.Range(interval.x, interval.y);
			curNumber = UnityEngine.Random.Range(number.x, number.y);
		}
		SetLayerRecursively(child, child.layer);
	}

	private Vector3 SphereRandom(Vector3 scale)
	{
		Vector3 result = UnityEngine.Random.insideUnitSphere * 0.5f;
		result.x *= scale.x;
		result.y *= scale.y;
		result.z *= scale.z;
		return result;
	}

	private void DoGenerateSingle()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.SetParent(child.transform);
		gameObject.name = "singleLightning";
		LightningLineData lightningLineData = new LightningLineData();
		lightningLineData.go = gameObject;
		lightningLineData.timer = 0f;
		lightningLineData.duration = UnityEngine.Random.Range(singleDuration.x, singleDuration.y);
		LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
		Vector3 vector = (startPoint ? startPoint.position : transform.position);
		Vector3 vector2;
		if ((bool)endPoint)
		{
			vector2 = (endPointSphereCtrl ? (endPoint.position + SphereRandom(endPointSphereCtrl.localScale)) : endPoint.position);
		}
		else
		{
			vector2 = transform.position;
		}
		List<Vector3> list = new List<Vector3>();
		list.Add(vector);
		list.Add(vector2);
		int num = (int)UnityEngine.Random.Range(step.x, step.y);
		float num2 = (vector2 - vector).magnitude * UnityEngine.Random.Range(chaosFactor.x, chaosFactor.y);
		System.Random random = new System.Random();
		while (num-- > 0)
		{
			for (int num3 = list.Count - 2; num3 >= 0; num3--)
			{
				vector = list.get_Item(num3);
				vector2 = list.get_Item(num3 + 1);
				Vector3 item = (vector + vector2) * 0.5f;
				RandomVector(ref vector, ref vector2, num2, random, out var result);
				item += result;
				list.Insert(num3 + 1, item);
			}
			num2 *= 0.5f;
		}
		lineRenderer.positionCount = list.Count;
		bool flag = false;
		for (int i = 0; i < lineRenderer.positionCount; i++)
		{
			lineRenderer.SetPosition(i, list.get_Item(i));
			if (!flag && (bool)collideGo && i < lineRenderer.positionCount - 1)
			{
				Vector3 direction = list.get_Item(i + 1) - list.get_Item(i);
				if (Physics.Raycast(new Ray(list.get_Item(i), direction), out var hitInfo, direction.magnitude))
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(collideGo);
					gameObject2.name = "collideParticle";
					gameObject2.transform.position = hitInfo.point;
					gameObject2.transform.SetParent(child.transform);
					gameObject2.layer = GetParentLayer();
					lightningLineData.collideGo = gameObject2;
					flag = true;
				}
			}
		}
		lineRenderer.useWorldSpace = true;
		lineRenderer.sharedMaterial = material;
		lineRenderer.widthMultiplier = UnityEngine.Random.Range(width.x, width.y) * transform.lossyScale.x;
		lineRenderer.AZGetPropertyBlock("LightningLine", props);
		props.SetColor("_Color", color.Evaluate(UnityEngine.Random.value));
		lineRenderer.AZSetPropertyBlock("LightningLine", props);
		if (!Mathf.Approximately(fadeAlpha, 1f))
		{
			lineRenderer.AZSetFade(fadeAlpha, ERenderLayer.EffectControl);
		}
		datas.Add(lightningLineData);
	}

	private int GetParentLayer()
	{
		if (transform.parent != null)
		{
			return transform.parent.gameObject.layer;
		}
		return -1;
	}

	private void SetLayerRecursively(GameObject obj, int newLayer)
	{
		obj.layer = newLayer;
		foreach (Transform item in obj.transform)
		{
			SetLayerRecursively(item.gameObject, newLayer);
		}
	}

	private void RandomVector(ref Vector3 start, ref Vector3 end, float offsetAmount, System.Random random, out Vector3 result)
	{
		Vector3 directionNormalized = (end - start).normalized;
		Vector3 side = Vector3.Cross(start, end);
		if (side == Vector3.zero)
		{
			GetPerpendicularVector(ref directionNormalized, out side);
		}
		else
		{
			side.Normalize();
		}
		float num = ((float)random.NextDouble() + 0.1f) * offsetAmount;
		float num2 = (float)random.NextDouble() * MathF.PI;
		directionNormalized *= (float)Math.Sin(num2);
		Quaternion quaternion = default;
		quaternion.x = directionNormalized.x;
		quaternion.y = directionNormalized.y;
		quaternion.z = directionNormalized.z;
		quaternion.w = (float)Math.Cos(num2);
		result = quaternion * side * num;
	}

	private void GetPerpendicularVector(ref Vector3 directionNormalized, out Vector3 side)
	{
		if (directionNormalized == Vector3.zero)
		{
			side = Vector3.right;
			return;
		}
		float x = directionNormalized.x;
		float y = directionNormalized.y;
		float z = directionNormalized.z;
		float num = Mathf.Abs(x);
		float num2 = Mathf.Abs(y);
		float num3 = Mathf.Abs(z);
		float num4;
		float num5;
		float num6;
		if (num >= num2 && num2 >= num3)
		{
			num4 = 1f;
			num5 = 1f;
			num6 = (0f - (y * num4 + z * num5)) / x;
		}
		else if (num2 >= num3)
		{
			num6 = 1f;
			num5 = 1f;
			num4 = (0f - (x * num6 + z * num5)) / y;
		}
		else
		{
			num6 = 1f;
			num4 = 1f;
			num5 = (0f - (x * num6 + y * num4)) / z;
		}
		side = new Vector3(num6, num4, num5).normalized;
	}
}
