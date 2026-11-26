namespace UnityEngine.Rendering.Azur;

public class ThunderItem : MonoBehaviour
{
	[Header("Reference")]
	public Renderer cloudRender;

	public MeshFilter cloudFilter;

	[SerializeField]
	public Renderer boltRender;

	public MeshFilter boltFilter;

	[SerializeField]
	public Light spotLight;

	public Transform camTrans;

	[Header("Anim")]
	public bool useLight;

	public AnimationCurve animCurve;

	public AnimationCurve powerCurve;

	public AnimationCurve lightCurve;

	public float lightIntensity;

	public float lightRange;

	[ColorUsage(false, true)]
	public Color coreColor;

	[ColorUsage(false, true)]
	public Color glowColor;

	public float duration;

	private float lifeTime;

	private MaterialPropertyBlock propBlock_Cloud;

	private MaterialPropertyBlock propBlock_Bolt;

	private int EvolutionID = Shader.PropertyToID("_Evolution");

	private int ColorCoreID = Shader.PropertyToID("_ColorCore");

	private int ColorGlowID = Shader.PropertyToID("_ColorGlow");

	private int MultiID = Shader.PropertyToID("_Multi");

	private void OnEnable()
	{
		lifeTime = 0f;
		spotLight.transform.localScale = new Vector3(1f, 0f, 1f);
		spotLight.gameObject.SetActive(useLight);
		if (camTrans == null)
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			UpdateTrans();
		}
	}

	private void Update()
	{
		if (camTrans == null)
		{
			return;
		}
		if (lifeTime >= duration)
		{
			gameObject.SetActive(value: false);
			return;
		}
		using (new WeatherProfilerScope("Weather - Thunder Item"))
		{
			UpdateProperty();
		}
	}

	private void UpdateProperty()
	{
		lifeTime += TimeDefine.DeltaTime;
		float time = lifeTime / duration;
		float value = animCurve.Evaluate(time);
		float value2 = powerCurve.Evaluate(time);
		if (propBlock_Cloud == null)
		{
			propBlock_Cloud = new MaterialPropertyBlock();
			cloudRender.AZGetPropertyBlock("ThunderItem", propBlock_Cloud);
		}
		if (propBlock_Bolt == null)
		{
			propBlock_Bolt = new MaterialPropertyBlock();
			boltRender.AZGetPropertyBlock("ThunderItem", propBlock_Bolt);
		}
		propBlock_Cloud.SetFloat(EvolutionID, value);
		propBlock_Cloud.SetFloat(MultiID, value2);
		propBlock_Cloud.SetColor(ColorCoreID, coreColor);
		propBlock_Cloud.SetColor(ColorGlowID, glowColor);
		propBlock_Bolt.SetFloat(EvolutionID, value);
		propBlock_Bolt.SetFloat(MultiID, value2);
		propBlock_Bolt.SetColor(ColorCoreID, coreColor);
		propBlock_Bolt.SetColor(ColorGlowID, glowColor);
		boltRender.AZSetPropertyBlock("ThunderItem", propBlock_Bolt);
		cloudRender.AZSetPropertyBlock("ThunderItem", propBlock_Cloud);
		float num = Vector3.Distance(transform.position, camTrans.position);
		spotLight.intensity = lightCurve.Evaluate(time) * lightIntensity * num * num;
	}

	private void UpdateTrans()
	{
		if (!(camTrans == null))
		{
			_ = cloudRender.transform;
			Transform transform = boltRender.transform;
			Vector3 vector = camTrans.position - base.transform.position;
			Vector3 vector2 = new Vector3(vector.x, 0f, vector.z);
			float magnitude = vector.magnitude;
			_ = vector2.magnitude;
			_ = -camTrans.right;
			cloudRender.transform.forward = -vector2;
			boltRender.transform.forward = -((vector + vector2) * 0.5f);
			spotLight.transform.forward = vector;
			if (magnitude > base.transform.localPosition.y)
			{
				transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, Random.Range(-60, 60));
			}
			if (Random.Range(0f, 1f) > 0.5f)
			{
				transform.localScale = new Vector3(0f - transform.localScale.x, transform.localScale.y, transform.localScale.z);
			}
			spotLight.range = lightRange;
		}
	}
}
