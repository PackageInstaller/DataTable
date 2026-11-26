using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;
using YooAsset;

[ExecuteInEditMode]
public class EffectEmitter : SubEffectBase
{
	public enum ShapeMode
	{
		RectOri,
		Circle,
		Rotate
	}

	public enum EmitterMode
	{
		Shape,
		Time
	}

	public enum MoveDirection
	{
		InOut,
		LeftRight,
		RightLeft
	}

	[Header("Shape")]
	public ShapeMode shapeMode = ShapeMode.Circle;

	[Header("Rect Param")]
	public float length = 2f;

	public float width = 2f;

	[Header("Circle Param")]
	public float radius = 1f;

	public float radiusInner;

	[Range(0f, 360f)]
	public float angle = 60f;

	[Header("Rotate Param")]
	[Range(0f, 360f)]
	public float angleInterval = 60f;

	[Header("Emitter")]
	public bool trigger;

	private EffectControl m_ownerEffectControl;

	private bool m_playArmed;

	public EmitterMode emitterMode;

	public bool loop;

	public float duration = 2f;

	public int maxCount = 1000;

	public List<GameObject> prefabs = new List<GameObject>();

	public MoveDirection moveDirection;

	public float emitTimeInterval = 0.1f;

	public float emitAngleInterval = 10f;

	public AnimationCurve emitTimeIntervalCurveScale = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public bool childDontDestroy;

	[Header("同步实例化")]
	public bool instantiateSync = true;

	[Header("Emitter-Shape")]
	public Vector2 prefabSize = Vector2.one;

	[Range(0f, 1f)]
	public float emitPossibility = 1f;

	[Range(0f, 1f)]
	public float emitPosRandom = 0.1f;

	[Range(0f, 360f)]
	public float emitRotRandom;

	public Vector2 emitScaRandom = Vector2.one;

	public AnimationCurve emitScaCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public Vector2 emitTimeRandom = Vector2.zero;

	[Header("Fit Collision")]
	public LayerMask fitColLayerMask = 4113;

	public Transform fitColRayRoot;

	public float fitColDisUp = 1f;

	public float fitColDisDown = 500f;

	[Space(5f)]
	public bool fitColMoveRot = true;

	public float fitColAngleLimit;

	public bool fitColMovePos = true;

	public float fitColMovePosHeight = 0.1f;

	[Header("Random")]
	public bool autoRandom = true;

	public int randomSeed = 50210;

	private readonly List<InstantiateHandle> m_InstantiateHandlerCache = new List<InstantiateHandle>();

	private readonly List<GameObject> gos = new List<GameObject>();

	private float timer;

	private int count;

	private Vector3 curPos;

	private int curStep;

	private int allWStep = 1;

	private int allHStep = 1;

	private float curAngle;

	private float prefabCellLength = 1f;

	private Vector3 center;

	private Vector3 forward;

	private Vector3 right;

	private Vector3 up;

	protected override void OnEnable()
	{
		gos.Clear();
		if (m_ownerEffectControl == null)
		{
			m_ownerEffectControl = GetComponentInParent<EffectControl>();
		}
		if (autoRandom)
		{
			UnityEngine.Random.InitState(UnityEngine.Random.Range(0, int.MaxValue));
		}
		else
		{
			UnityEngine.Random.InitState(randomSeed);
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			foreach (InstantiateHandle item in m_InstantiateHandlerCache)
			{
				item.Release();
			}
			m_InstantiateHandlerCache.Clear();
		}
		trigger = false;
		m_playArmed = false;
		StopAllCoroutines();
		if (gos != null)
		{
			for (int num = gos.Count - 1; num >= 0; num--)
			{
				if ((bool)gos.get_Item(num))
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(gos.get_Item(num));
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(gos.get_Item(num));
					}
				}
			}
			gos.Clear();
		}
		timer = 0f;
		count = 0;
	}

	protected override void Bind(IModel model)
	{
		trigger = true;
	}

	public override void Play()
	{
		base.Play();
		if (!m_playArmed && count <= 0 && (gos == null || gos.Count <= 0))
		{
			m_playArmed = true;
			trigger = true;
		}
	}

	public override void ChangePlaySpeed(float speed)
	{
		base.ChangePlaySpeed(speed);
		if (gos == null)
		{
			return;
		}
		foreach (GameObject go in gos)
		{
			if ((bool)go)
			{
				go.GetComponent<IEffect>()?.Agent.SetSpeed(speed, EffectConst.Sign.EffectEmitter);
			}
		}
	}

	private void InitEmit()
	{
		center = transform.position;
		forward = transform.forward;
		right = transform.right;
		up = transform.up;
		timer = 0f;
		count = 0;
	}

	private void InitEmitShape()
	{
		switch (shapeMode)
		{
		case ShapeMode.RectOri:
			allWStep = Mathf.FloorToInt(width / prefabSize.x);
			allHStep = Mathf.FloorToInt(length / prefabSize.y);
			curStep = 0;
			curPos = center - right * ((float)(allWStep - 1) / 2f) * prefabSize.x + forward * 0.5f * prefabSize.y;
			prefabCellLength = prefabSize.magnitude * 0.5f;
			break;
		case ShapeMode.Circle:
		{
			allHStep = Mathf.Max(0, Mathf.FloorToInt((radius - prefabSize.x) / (2f * prefabSize.x)) + 1);
			curStep = Mathf.Max(0, Mathf.FloorToInt((radiusInner - prefabSize.x) / (2f * prefabSize.x)) + 1);
			float num = angle * 0.5f % 360f * (MathF.PI / 180f);
			curAngle = ((moveDirection == MoveDirection.LeftRight) ? (0f - num) : num);
			prefabCellLength = prefabSize.x;
			break;
		}
		case ShapeMode.Rotate:
			allHStep = Mathf.CeilToInt(360f / angleInterval);
			curStep = 0;
			break;
		}
	}

	private void Update()
	{
		if (prefabs == null || prefabs.Count < 1)
		{
			return;
		}
		if (trigger)
		{
			InitEmit();
			StopAllCoroutines();
			if (emitterMode == EmitterMode.Shape)
			{
				InitEmitShape();
				StartCoroutine(DoEmitShape());
			}
			else if (emitterMode == EmitterMode.Time)
			{
				StartCoroutine(DoEmitTime());
			}
			trigger = false;
		}
		timer += Time.deltaTime;
	}

	private IEnumerator DoEmitShape()
	{
		while (timer < duration)
		{
			if (moveDirection == MoveDirection.InOut)
			{
				if (curStep >= allHStep)
				{
					break;
				}
				switch (shapeMode)
				{
				case ShapeMode.RectOri:
				{
					for (int j = 0; j < allWStep; j++)
					{
						StartCoroutine(GenerateSingle(curPos, emitPossibility, UnityEngine.Random.Range(emitTimeRandom.x, emitTimeRandom.y)));
						curPos += transform.right * prefabSize.x;
					}
					curPos += forward * prefabSize.y - right * prefabSize.x * allWStep;
					break;
				}
				case ShapeMode.Circle:
				{
					if (curStep == 0)
					{
						StartCoroutine(GenerateSingle(center, emitPossibility, UnityEngine.Random.Range(emitTimeRandom.x, emitTimeRandom.y)));
						break;
					}
					float num = angle * 0.5f % 360f * (MathF.PI / 180f);
					float num2 = prefabSize.x * 2f * (float)curStep;
					int num3 = Mathf.FloorToInt(MathF.PI * 2f * num2 / (2f * prefabSize.x));
					Quaternion quaternion = Quaternion.LookRotation(forward, up);
					for (int i = 0; i < num3; i++)
					{
						float num4 = MathF.PI * 2f * (float)i / (float)num3;
						if (num2 >= radiusInner && angle > 0f && (num4 <= num || (double)num4 >= (double)(MathF.PI * 2f - num) - 0.001))
						{
							Vector3 pos = center + quaternion * new Vector3(num2 * Mathf.Sin(num4), 0f, num2 * Mathf.Cos(num4));
							StartCoroutine(GenerateSingle(pos, emitPossibility, UnityEngine.Random.Range(emitTimeRandom.x, emitTimeRandom.y)));
						}
					}
					break;
				}
				case ShapeMode.Rotate:
					StartCoroutine(GenerateSingle(center, emitPossibility, UnityEngine.Random.Range(emitTimeRandom.x, emitTimeRandom.y), useDirection: true, (float)curStep * angleInterval));
					break;
				}
				curStep++;
			}
			else
			{
				float num5 = angle * 0.5f % 360f * (MathF.PI / 180f);
				Quaternion quaternion2 = Quaternion.LookRotation(forward, up);
				if ((moveDirection != MoveDirection.LeftRight || !(curAngle <= num5)) && (moveDirection != MoveDirection.RightLeft || !(curAngle >= 0f - num5)))
				{
					break;
				}
				for (int k = 0; k < allHStep; k++)
				{
					float num6 = prefabSize.x * 2f * (float)k;
					int num7 = Mathf.FloorToInt(MathF.PI * 2f * num6 / (2f * prefabSize.x));
					for (int l = 0; l < num7; l++)
					{
						float num8 = MathF.PI * 2f * (float)l / (float)num7;
						num8 = ((num8 >= 0f && num8 < MathF.PI) ? (0f - num8) : (MathF.PI * 2f - num8));
						if (num6 >= radiusInner && angle > 0f && num8 <= num5 && num8 >= 0f - num5 && num8 > curAngle && num8 < curAngle + emitAngleInterval * (MathF.PI / 180f))
						{
							Vector3 pos2 = center + quaternion2 * new Vector3(num6 * Mathf.Sin(num8), 0f, num6 * Mathf.Cos(num8));
							StartCoroutine(GenerateSingle(pos2, emitPossibility, UnityEngine.Random.Range(emitTimeRandom.x, emitTimeRandom.y)));
						}
					}
				}
				if ((radiusInner == 0f && moveDirection == MoveDirection.LeftRight && curAngle == 0f - num5) || (moveDirection == MoveDirection.RightLeft && curAngle == num5))
				{
					StartCoroutine(GenerateSingle(center, emitPossibility, UnityEngine.Random.Range(emitTimeRandom.x, emitTimeRandom.y)));
				}
				curAngle += emitAngleInterval * (MathF.PI / 180f) * (float)((moveDirection == MoveDirection.LeftRight) ? 1 : (-1));
			}
			if (emitTimeInterval > 0f)
			{
				yield return new UnityEngine.WaitForSeconds(CalculateInterval());
			}
		}
		if (loop && timer < duration)
		{
			InitEmitShape();
			yield return StartCoroutine(DoEmitShape());
		}
	}

	private IEnumerator DoEmitTime()
	{
		while (timer < duration)
		{
			switch (shapeMode)
			{
			case ShapeMode.RectOri:
			{
				Vector3 pos2 = center + right * UnityEngine.Random.Range((0f - width) / 2f, width / 2f) + forward * UnityEngine.Random.Range(0f, length);
				StartCoroutine(GenerateSingle(pos2));
				break;
			}
			case ShapeMode.Circle:
			{
				Vector3 pos = center + radius * UnityEngine.Random.insideUnitSphere;
				pos.y = center.y;
				StartCoroutine(GenerateSingle(pos));
				break;
			}
			}
			if (emitTimeInterval > 0f)
			{
				yield return new UnityEngine.WaitForSeconds(CalculateInterval());
			}
		}
		if (loop && timer < duration)
		{
			yield return StartCoroutine(DoEmitTime());
		}
	}

	private IEnumerator GenerateSingle(Vector3 pos, float possibility = 1f, float delay = 0f, bool useDirection = false, float directionAngle = 0f)
	{
		if (delay > 0f)
		{
			yield return new UnityEngine.WaitForSeconds(delay);
		}
		if (!(UnityEngine.Random.value <= possibility) || count >= maxCount)
		{
			yield break;
		}
		GameObject gameObject = prefabs.get_Item(UnityEngine.Random.Range(0, prefabs.Count));
		if (!gameObject)
		{
			yield break;
		}
		GameObject gameObject2;
		if (Application.isPlaying)
		{
			InstantiateHandle handle = AzurAssets.Instantiate(gameObject, !instantiateSync, transform);
			m_InstantiateHandlerCache.Add(handle);
			while (!handle.IsDone)
			{
				yield return null;
			}
			m_InstantiateHandlerCache.Remove(handle);
			gameObject2 = handle.Result;
		}
		else
		{
			gameObject2 = UnityEngine.Object.Instantiate(gameObject, transform);
		}
		gameObject2.SetActive(value: true);
		if (useDirection)
		{
			Vector3 eulerAngles = gameObject2.transform.eulerAngles;
			eulerAngles.y = directionAngle;
			gameObject2.transform.eulerAngles = eulerAngles;
		}
		pos = DoPosRandom(pos);
		DoRotRandom(gameObject2);
		DoFitCollision(gameObject2, pos);
		DoScaRadom(gameObject2);
		gos.Add(gameObject2);
		count++;
		List<ParticleSystem> list = CollectionPool<List<ParticleSystem>, ParticleSystem>.Get();
		gameObject2.GetComponentsInChildren(includeInactive: false, list);
		foreach (ParticleSystem item in list)
		{
			item.Play();
		}
		CollectionPool<List<ParticleSystem>, ParticleSystem>.Release(list);
		gameObject2.GetComponentInChildren<SubEffectBase>()?.SetModel(null);
		if (m_ownerEffectControl == null)
		{
			m_ownerEffectControl = GetComponentInParent<EffectControl>();
		}
		m_ownerEffectControl?.NotifyRendererSetChanged();
	}

	private Vector3 DoPosRandom(Vector3 pos)
	{
		Vector2 vector = UnityEngine.Random.insideUnitCircle * prefabCellLength * emitPosRandom;
		pos += forward * vector.x + right * vector.y;
		return pos;
	}

	private void DoRotRandom(GameObject go)
	{
		if (emitRotRandom > 0f)
		{
			go.transform.RotateAround(go.transform.position, go.transform.up, UnityEngine.Random.Range(0f - emitRotRandom, emitRotRandom));
		}
	}

	private void DoScaRadom(GameObject go)
	{
		if (emitScaRandom != Vector2.one)
		{
			go.transform.localScale *= UnityEngine.Random.Range(emitScaRandom.x, emitScaRandom.y);
		}
		if (shapeMode == ShapeMode.Circle && !IsDefaultScaleCurve(emitScaCurve))
		{
			float time = Mathf.Clamp01(Vector3.Distance(go.transform.position, transform.position) / radius);
			go.transform.localScale *= emitScaCurve.Evaluate(time);
		}
	}

	private static bool IsDefaultScaleCurve(AnimationCurve curve)
	{
		if (curve == null || curve.length != 2)
		{
			return false;
		}
		Keyframe keyframe = curve.get_Item(0);
		Keyframe keyframe2 = curve.get_Item(1);
		if (Mathf.Abs(keyframe.time) <= 0.0001f && Mathf.Abs(keyframe.value - 1f) <= 0.0001f && Mathf.Abs(keyframe.outTangent) <= 0.0001f && Mathf.Abs(keyframe2.time - 1f) <= 0.0001f && Mathf.Abs(keyframe2.value - 1f) <= 0.0001f)
		{
			return Mathf.Abs(keyframe2.inTangent) <= 0.0001f;
		}
		return false;
	}

	private void DoFitCollision(GameObject go, Vector3 pos)
	{
		Vector3 direction = (fitColRayRoot ? (pos - fitColRayRoot.position) : Vector3.zero);
		if ((!fitColRayRoot || !Physics.Raycast(new Ray(fitColRayRoot.position, direction), out var hitInfo, direction.magnitude, fitColLayerMask)) && !Physics.Raycast(new Ray(pos + Vector3.up * fitColDisUp, Vector3.down), out hitInfo, fitColDisUp, fitColLayerMask) && !Physics.Raycast(new Ray(pos + Vector3.up * 0.01f, Vector3.down), out hitInfo, fitColDisDown, fitColLayerMask))
		{
			go.transform.position = pos;
		}
		if (hitInfo.collider != null)
		{
			EffectFitUtility.DoFitCollisionMove(go, hitInfo, fitColMoveRot, fitColAngleLimit, fitColMovePos, fitColMovePosHeight);
		}
	}

	private float CalculateInterval()
	{
		return emitTimeIntervalCurveScale.Evaluate(timer / duration) * emitTimeInterval;
	}
}
