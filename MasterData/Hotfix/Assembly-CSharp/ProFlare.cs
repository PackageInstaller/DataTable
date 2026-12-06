using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ProFlare : MonoBehaviour
{
	public ProFlareAtlas _Atlas;

	public ProFlareBatch[] FlareBatches = new ProFlareBatch[0];

	public bool EditingAtlas;

	public bool isVisible = true;

	public List<ProFlareElement> Elements = new List<ProFlareElement>();

	public Transform thisTransform;

	public Vector3 LensPosition;

	public float Scale = 100f;

	public float Brightness = 1f;

	public Color TintColor = Color.white;

	public bool MultiplyScaleByTransformScale;

	public bool useMaxDistance = true;

	public bool useDistanceScale = true;

	public bool useDistanceFade = true;

	public float GlobalMaxDistance = 150f;

	public bool UseAngleLimit;

	public float maxAngle = 90f;

	public bool UseAngleScale;

	public bool UseAngleBrightness = true;

	public bool UseAngleCurve;

	public AnimationCurve AngleCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	public LayerMask mask = 1;

	public bool RaycastPhysics;

	public bool Occluded;

	public float OccludeScale = 1f;

	public float OffScreenFadeDist = 0.2f;

	public bool useDynamicEdgeBoost;

	public float DynamicEdgeBoost = 1f;

	public float DynamicEdgeBrightness = 0.1f;

	public float DynamicEdgeRange = 0.3f;

	public float DynamicEdgeBias = -0.1f;

	public AnimationCurve DynamicEdgeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	public bool useDynamicCenterBoost;

	public float DynamicCenterBoost = 1f;

	public float DynamicCenterBrightness = 0.2f;

	public float DynamicCenterRange = 0.3f;

	public float DynamicCenterBias;

	public bool neverCull;

	private bool FNJNOCKFEGE;

	public bool DisabledPlayMode;

	private void AMHIMAPIEJK()
	{
		ProFlareBatch[] array = Object.FindObjectsOfType(typeof(ProFlareBatch)) as ProFlareBatch[];
		int num = 0;
		ProFlareBatch[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i]._atlas == _Atlas)
			{
				num++;
			}
		}
		FlareBatches = new ProFlareBatch[num];
		int num2 = 0;
		array2 = array;
		foreach (ProFlareBatch proFlareBatch in array2)
		{
			if (proFlareBatch._atlas == _Atlas)
			{
				FlareBatches[num2] = proFlareBatch;
				num2++;
			}
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = TintColor;
		Gizmos.DrawSphere(transform.position, 0.1f);
	}

	private void Update()
	{
		if (!FNJNOCKFEGE)
		{
			LPGHBBNLIFA();
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying && DisabledPlayMode)
		{
			DisabledPlayMode = false;
			return;
		}
		if ((bool)_Atlas)
		{
			for (int i = 0; i < FlareBatches.Length; i++)
			{
				if (FlareBatches[i] != null)
				{
					FlareBatches[i].dirty = true;
				}
				else
				{
					FNJNOCKFEGE = false;
				}
			}
		}
		LPGHBBNLIFA();
	}

	private void Start()
	{
		thisTransform = transform;
		if (_Atlas != null && FlareBatches.Length == 0)
		{
			AMHIMAPIEJK();
		}
		if (!FNJNOCKFEGE)
		{
			LPGHBBNLIFA();
		}
		for (int i = 0; i < Elements.Count; i++)
		{
			Elements.get_Item(i).flareAtlas = _Atlas;
			Elements.get_Item(i).flare = this;
		}
	}

	private void Awake()
	{
		DisabledPlayMode = false;
		FNJNOCKFEGE = false;
		thisTransform = transform;
	}

	public void GGCLNDLAOAF()
	{
		FNJNOCKFEGE = false;
		LPGHBBNLIFA();
	}

	private void LPGHBBNLIFA()
	{
		if (thisTransform == null)
		{
			thisTransform = transform;
		}
		if (_Atlas == null)
		{
			return;
		}
		AMHIMAPIEJK();
		for (int i = 0; i < Elements.Count; i++)
		{
			Elements.get_Item(i).flareAtlas = _Atlas;
		}
		for (int j = 0; j < FlareBatches.Length; j++)
		{
			if (FlareBatches[j] != null && FlareBatches[j]._atlas == _Atlas)
			{
				FlareBatches[j].HBJMLONBHLM(this);
			}
		}
		FNJNOCKFEGE = true;
	}

	private void OnDestroy()
	{
		for (int i = 0; i < FlareBatches.Length; i++)
		{
			if (FlareBatches[i] != null)
			{
				FlareBatches[i].GOJNNIOAFAK(this);
				FlareBatches[i].dirty = true;
			}
			else
			{
				FNJNOCKFEGE = false;
			}
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			DisabledPlayMode = true;
			return;
		}
		for (int i = 0; i < FlareBatches.Length; i++)
		{
			if (FlareBatches[i] != null)
			{
				FlareBatches[i].GOJNNIOAFAK(this);
				FlareBatches[i].dirty = true;
			}
			else
			{
				FNJNOCKFEGE = false;
			}
		}
	}
}
