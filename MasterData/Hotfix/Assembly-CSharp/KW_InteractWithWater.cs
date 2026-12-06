using UnityEngine;

[ExecuteInEditMode]
public class KW_InteractWithWater : MonoBehaviour
{
	[Range(0.025f, 10f)]
	public float Size = 0.15f;

	private float DCMBMNIIHCG;

	[Range(0.05f, 1f)]
	public float Strength = 1f;

	[Range(-1f, 1f)]
	public float Pressure;

	public Vector3 Offset = Vector3.zero;

	public float initSizeLerpTime;

	private float PCALPBONCLB;

	[HideInInspector]
	private Transform PFCAAOFEGIF;

	private float FCIJIKMMEMH;

	private Vector3 BOGBNBGFOMG;

	private Vector3 JBMLGDMNKAH;

	public Transform GIANBBJADPH
	{
		get
		{
			if (PFCAAOFEGIF == null)
			{
				PFCAAOFEGIF = transform;
			}
			return PFCAAOFEGIF;
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (initSizeLerpTime > 0f)
		{
			PCALPBONCLB += Time.deltaTime;
			float t = PCALPBONCLB / initSizeLerpTime;
			DCMBMNIIHCG = Mathf.Lerp(0f, Size, t);
			if (PCALPBONCLB >= initSizeLerpTime)
			{
				DCMBMNIIHCG = Size;
				initSizeLerpTime = 0f;
				PCALPBONCLB = 0f;
			}
		}
		else
		{
			DCMBMNIIHCG = Size;
		}
	}

	private void OnDisable()
	{
		LGAKJCFHAAN.OCHHGFBEOBB(this);
	}

	private void Awake()
	{
		JBMLGDMNKAH = GIANBBJADPH.position;
	}

	public float FDGLODAAFOA(float HIJFDPKDJJI)
	{
		Vector3 vector = GIANBBJADPH.TransformPoint(Offset);
		float a = Vector3.Distance(vector, JBMLGDMNKAH);
		a = Mathf.Min(a, 1f) * Strength;
		float num = 1f - Mathf.Clamp01(Mathf.Abs(vector.y - HIJFDPKDJJI) / (DCMBMNIIHCG * 0.5f));
		FCIJIKMMEMH = num * DCMBMNIIHCG;
		if (DCMBMNIIHCG > 1f)
		{
			a = Mathf.Lerp(a * 1f, a * 0.25f, DCMBMNIIHCG / 10f);
		}
		a -= Pressure;
		JBMLGDMNKAH = vector;
		return a;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(GIANBBJADPH.TransformPoint(Offset), DCMBMNIIHCG * 0.5f);
	}

	public float BDHEDMFPECF()
	{
		return FCIJIKMMEMH;
	}

	private void OnEnable()
	{
		LGAKJCFHAAN.LHJFDEJLGEG(this);
		JBMLGDMNKAH = GIANBBJADPH.TransformPoint(Offset);
	}
}
