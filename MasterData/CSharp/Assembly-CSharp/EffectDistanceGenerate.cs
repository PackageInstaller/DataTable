using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
public class EffectDistanceGenerate : SubEffectBase
{
	public GameObject prefab;

	public float prefabLength = 5f;

	private bool trigger;

	private Vector3 lastPos;

	private readonly List<GameObject> gos = new List<GameObject>();

	private const float MaxPrefabLength = 2000f;

	private const float MaxPrefabLengthSqr = 4000000f;

	protected override void OnEnable()
	{
	}

	private void OnDisable()
	{
		Clear();
	}

	protected override void Bind(IModel model)
	{
		Init();
	}

	protected override void UnBind()
	{
		Clear();
	}

	private void Init()
	{
		Clear();
		lastPos = transform.position;
		trigger = true;
		Generate(transform.position, transform.forward);
	}

	private void Clear()
	{
		trigger = false;
		for (int num = gos.Count - 1; num >= 0; num--)
		{
			if ((bool)gos.get_Item(num))
			{
				if (Application.isPlaying)
				{
					Object.Destroy(gos.get_Item(num));
				}
				else
				{
					Object.DestroyImmediate(gos.get_Item(num));
				}
			}
		}
		gos.Clear();
	}

	private void Generate(Vector3 position, Vector3 direction)
	{
		if (!(prefab == null))
		{
			GameObject gameObject = Object.Instantiate(prefab);
			gameObject.transform.position = position;
			gameObject.transform.forward = direction;
			gameObject.SetActive(value: true);
			gos.Add(gameObject);
		}
	}

	private void Update()
	{
		if (!trigger || prefabLength <= 0f)
		{
			return;
		}
		Vector3 position = transform.position;
		Vector3 vector = position - lastPos;
		if (vector.sqrMagnitude >= 4000000f)
		{
			lastPos = position;
			return;
		}
		float num = prefabLength * prefabLength;
		while (vector.sqrMagnitude >= num)
		{
			Vector3 normalized = vector.normalized;
			lastPos += normalized * prefabLength;
			Generate(lastPos, normalized);
			vector = position - lastPos;
		}
	}
}
