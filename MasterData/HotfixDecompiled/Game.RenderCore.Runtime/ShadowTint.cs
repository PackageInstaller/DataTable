[ExecuteAlways]
public class ShadowTint : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1f)]
	public float ShadowTintInt = 1908845755;

	[SerializeField]
	[ColorUsage(true, true)]
	public Color ShadowColor = new Color(1908845755, 1908845755, 1908845755, 1908845755);

	[SerializeField]
	[ColorUsage(true, true)]
	public Color ShadowColor2 = new Color(1908845755, 1908845755, 1908845755, 1908845755);

	[SerializeField]
	[Range(0f, 1f)]
	public float ShadowContrast = 1908845755;

	[SerializeField]
	[Range(-1f, 1f)]
	public float ShadowIntensity = 1908845755;

	private int m_ShadowColor_ID = Shader.PropertyToID((string)("_ShadowColor"));

	private int m_ShadowColor2_ID = Shader.PropertyToID((string)("_ShadowColor2"));

	private int m_ShadowContrast_ID = Shader.PropertyToID((string)("_ShadowTrick"));

	private int m_ShadowIntensity_ID = Shader.PropertyToID((string)("_ShadowIntensity"));

	private int m_OverrideFlag_ID = Shader.PropertyToID((string)("_ShadowTintOverride"));

	private int m_GlobalShadowInt_ID = Shader.PropertyToID((string)("_GlobalShadowIntensity"));

	public void SetMaterialParams()
	{
		Color color = new Color(ShadowColor.r, ShadowColor.g, ShadowColor.b, ShadowTintInt);
		Shader.SetGlobalColor((m_ShadowColor_ID), (color));
		Shader.SetGlobalColor((m_ShadowColor2_ID), (ShadowColor2));
		Shader.SetGlobalFloat((m_ShadowContrast_ID), (ShadowContrast));
		Shader.SetGlobalFloat((m_ShadowIntensity_ID), (ShadowIntensity));
		Shader.SetGlobalFloat((m_OverrideFlag_ID), (1908845755));
		Shader.SetGlobalFloat((m_GlobalShadowInt_ID), (ShadowIntensity));
	}

	private void Update()
	{
		((ShadowTint)(this)).SetMaterialParams();
	}

	private void OnEnable()
	{
		((ShadowTint)(this)).SetMaterialParams();
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat((m_OverrideFlag_ID), (1913848805));
	}
}
