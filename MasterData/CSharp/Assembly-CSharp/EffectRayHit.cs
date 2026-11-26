using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
public class EffectRayHit : SubEffectBase
{
	public enum RayDirection
	{
		X,
		XMinus,
		Y,
		YMinus,
		Z,
		ZMinus
	}

	public bool playOnGenerate;

	public GameObject rayHitPrefab;

	public List<GameObject> rayNodes = new List<GameObject>();

	[Header("Fit Collision")]
	public LayerMask fitColLayerMask = 4113;

	public float fitColDisRay = 10f;

	public RayDirection rayDirection = RayDirection.Z;

	public float speed = -1f;

	[Space(5f)]
	public bool fitColMoveRot = true;

	public float fitColAngleLimit = 180f;

	public bool fitColMovePos = true;

	public float fitColMovePosHeight = 0.1f;

	[Header("Update")]
	public bool update;

	[Header("Debug")]
	public bool debugDraw;

	private readonly List<GameObject> rayHitGenerates = new List<GameObject>();

	private float curFitColDisRay;

	private bool triggerSingleNode;

	private readonly List<bool> triggers = new List<bool>();

	private bool hasInit;

	protected override void OnEnable()
	{
	}

	private void OnDisable()
	{
		DestroyGenerates();
		if (rayHitGenerates != null)
		{
			rayHitGenerates.Clear();
		}
		curFitColDisRay = 0f;
		hasInit = false;
	}

	private void DestroyGenerates()
	{
		for (int num = rayHitGenerates.Count - 1; num >= 0; num--)
		{
			if (rayHitGenerates.get_Item(num) != null)
			{
				if (!EffectFitUtility.IsGamePlaying())
				{
					Object.DestroyImmediate(rayHitGenerates.get_Item(num));
				}
				else
				{
					Object.Destroy(rayHitGenerates.get_Item(num));
				}
			}
		}
	}

	private void Init()
	{
		curFitColDisRay = ((speed <= 0f) ? fitColDisRay : 0f);
		triggerSingleNode = speed > 0f;
		triggers.Clear();
		DestroyGenerates();
		rayHitGenerates.Clear();
		for (int i = 0; i < rayNodes.Count; i++)
		{
			triggers.Add(item: true);
			rayHitGenerates.Add(null);
		}
		hasInit = true;
	}

	protected override void Bind(IModel model)
	{
		Init();
		DoRayHitGenerate();
	}

	private void Update()
	{
		if (Application.isPlaying && !hasInit)
		{
			Init();
		}
		if (triggerSingleNode)
		{
			curFitColDisRay += Time.deltaTime * speed;
			curFitColDisRay = Mathf.Clamp(curFitColDisRay, 0f, fitColDisRay);
			if (curFitColDisRay < fitColDisRay)
			{
				DoRayHitGenerate();
			}
		}
		if (!update)
		{
			return;
		}
		for (int i = 0; i < rayNodes.Count; i++)
		{
			GameObject gameObject = rayNodes.get_Item(i);
			if (!gameObject || triggers.get_Item(i))
			{
				continue;
			}
			Transform transform = gameObject.transform;
			if (Physics.Raycast(new Ray(transform.position, GetDirection(transform)), out var hitInfo, curFitColDisRay, fitColLayerMask))
			{
				if (rayHitGenerates.get_Item(i) != null)
				{
					SetEmitterState(rayHitGenerates.get_Item(i), enabled: true);
					EffectFitUtility.DoFitCollisionMove(rayHitGenerates.get_Item(i), hitInfo, fitColMoveRot, fitColAngleLimit, fitColMovePos, fitColMovePosHeight);
				}
			}
			else if (rayHitGenerates.get_Item(i) != null)
			{
				SetEmitterState(rayHitGenerates.get_Item(i), enabled: false);
			}
		}
	}

	private void DoRayHitGenerate()
	{
		if (!rayHitPrefab || rayNodes.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < rayNodes.Count; i++)
		{
			GameObject gameObject = rayNodes.get_Item(i);
			if (!gameObject)
			{
				continue;
			}
			Transform transform = gameObject.transform;
			if (!triggers.get_Item(i) || !Physics.Raycast(new Ray(transform.position, GetDirection(transform)), out var hitInfo, curFitColDisRay, fitColLayerMask))
			{
				continue;
			}
			GameObject result = AzurAssets.Instantiate(rayHitPrefab, isAsync: false, transform).Result;
			if (!result)
			{
				continue;
			}
			result.SetActive(value: true);
			EffectFitUtility.DoFitCollisionMove(result, hitInfo, fitColMoveRot, fitColAngleLimit, fitColMovePos, fitColMovePosHeight);
			rayHitGenerates.set_Item(i, result);
			if (playOnGenerate)
			{
				List<ParticleSystem> list = CollectionPool<List<ParticleSystem>, ParticleSystem>.Get();
				result.GetComponentsInChildren(includeInactive: false, list);
				foreach (ParticleSystem item in list)
				{
					item.Play();
				}
				CollectionPool<List<ParticleSystem>, ParticleSystem>.Release(list);
			}
			triggers.set_Item(i, false);
		}
	}

	private void SetEmitterState(GameObject go, bool enabled)
	{
		EffectControl componentInChildren = go.GetComponentInChildren<EffectControl>();
		if (componentInChildren == null)
		{
			return;
		}
		foreach (ParticleSystem item in componentInChildren.particleSystemArr)
		{
			if (!(item == null))
			{
				ParticleSystem.EmissionModule emission = item.emission;
				emission.enabled = enabled;
			}
		}
	}

	private Vector3 GetDirection(Transform trans)
	{
		return rayDirection switch
		{
			RayDirection.X => trans.right, 
			RayDirection.XMinus => -trans.right, 
			RayDirection.Y => trans.up, 
			RayDirection.YMinus => -trans.up, 
			RayDirection.Z => trans.forward, 
			RayDirection.ZMinus => -trans.forward, 
			_ => trans.forward, 
		};
	}
}
