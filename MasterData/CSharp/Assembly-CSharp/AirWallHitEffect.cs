using UnityEngine;

public class AirWallHitEffect : MonoBehaviour
{
	[Header("Physic")]
	[SerializeField]
	private Renderer render;

	[SerializeField]
	private Collider collider;

	[SerializeField]
	private LayerMask layer;

	[SerializeField]
	private int matIndex;

	[SerializeField]
	private bool useMouseDebug;

	[Space(16f)]
	[Range(0.01f, 4f)]
	public float lifeTime = 1f;

	[Header("Color")]
	[SerializeField]
	private AirWallParams color;

	[Header("Refraction")]
	[SerializeField]
	private AirWallParams refraction;

	private float distance = 10000f;

	private int lastHitIndex;

	private Vector4 hitPos;

	private RaycastHit[] hits = new RaycastHit[3];

	private Vector4[] points = new Vector4[3];

	private MaterialPropertyBlock props;

	private int[] HitPosIDs { get; } = new int[3]
	{
		Shader.PropertyToID("_HitPos_0"),
		Shader.PropertyToID("_HitPos_1"),
		Shader.PropertyToID("_HitPos_2")
	};

	private int[] ColorParamIDs { get; } = new int[3]
	{
		Shader.PropertyToID("_ColorParams_0"),
		Shader.PropertyToID("_ColorParams_1"),
		Shader.PropertyToID("_ColorParams_2")
	};

	private int[] RefractionParamIDs { get; } = new int[3]
	{
		Shader.PropertyToID("_RefractionParams_0"),
		Shader.PropertyToID("_RefractionParams_1"),
		Shader.PropertyToID("_RefractionParams_2")
	};

	private void Update()
	{
		if (!(render == null) && !(render.sharedMaterial == null))
		{
			Material mat = render.sharedMaterials[matIndex];
			if (props == null)
			{
				props = new MaterialPropertyBlock();
			}
			for (int i = 0; i < points.Length; i++)
			{
				ref Vector4 reference = ref points[i];
				reference.w = Mathf.Clamp01(reference.w - Time.deltaTime / lifeTime);
				float t = 1f - reference.w;
				color.UpdateParams(mat, t, points, ColorParamIDs[i]);
				refraction.UpdateParams(mat, t, points, RefractionParamIDs[i]);
				props.SetVector(HitPosIDs[i], reference);
			}
			render.AZSetPropertyBlock("AirWallHitEffect", props, matIndex);
		}
	}

	public void UpdateEffect(Vector3 wPos)
	{
		Vector4 vector = new Vector4(wPos.x, wPos.y, wPos.z, 1f);
		points[lastHitIndex] = vector;
		lastHitIndex = (lastHitIndex + 1) % points.Length;
	}

	private bool GetMouseHit(Ray ray)
	{
		int num = Physics.RaycastNonAlloc(ray.origin, ray.direction, hits, distance, layer.value);
		for (int i = 0; i < num; i++)
		{
			if (hits[i].collider == collider)
			{
				hitPos = hits[i].point;
				return true;
			}
		}
		return false;
	}
}
