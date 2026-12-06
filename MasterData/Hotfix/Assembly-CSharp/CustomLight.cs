using UnityEngine;

[ExecuteInEditMode]
public class CustomLight : MonoBehaviour
{
	private static class OGKHHPBJMND
	{
		internal static readonly int MJOIBHFABOA = Shader.PropertyToID("_CustomLightDir");

		internal static readonly int BMMOFJIGBDM = Shader.PropertyToID("_GlobalCharColor");

		internal static readonly int NLLNABDOPHD = Shader.PropertyToID("_PlanarShadowColor");

		internal static readonly int PODBJMGHBLG = Shader.PropertyToID("_PlanarShadowHeight");

		internal static readonly int JMGFJBJMODK = Shader.PropertyToID("_PlanarShadowFalloff");

		internal static readonly int OLNLONGMFKL = Shader.PropertyToID("_PlanarShadowFalloffRange");

		internal static readonly int OMNKNKNEEOF = Shader.PropertyToID("_CustomPointLightShadowPos");

		internal static readonly int DLLBDHNJDIH = Shader.PropertyToID("_GlobalOutlineWidth");

		internal static readonly int DBDBKCONPIO = Shader.PropertyToID("_GlobalOutlineScale");

		internal static readonly int MCAACPFGGLP = Shader.PropertyToID("_GlobalOutlineColor");
	}

	private Camera IGDNDKGPKKB;

	public bool OpenCustomLight = true;

	public float LightChangSpeed = 0.5f;

	private Vector3 BHLAKCDPDNC;

	[ColorUsage(true, true)]
	[Tooltip("角色主颜色")]
	public Color CharacterGlobalColor = new Color(0.6470588f, 2f / 3f, 0.6980392f, 1f);

	[Tooltip("角色阴影颜色")]
	public Color PlanarShadowColor = new Color(0.1886792f, 0.1886792f, 0.1886792f, 1f);

	[Tooltip("角色阴影高度")]
	public float PlanarShadowHeight = 0.01f;

	[Tooltip("角色阴影衰减")]
	public float PlanarShadowFalloff;

	[Tooltip("角色阴影衰减范围")]
	[Range(0f, 10f)]
	public float PlanarShadowFalloffRange = 3.5f;

	[Tooltip("角色自定义点光源阴影")]
	public bool OpenCustomPointLightShadow;

	[Tooltip("角色自定义点光源Transform")]
	public Transform CustomPointLight;

	private Vector3 JHBJNKNHAJM;

	public bool CustomGlobalOutline;

	[Tooltip("角色描边宽度")]
	public float CharacterOutlineWidth = 1f;

	[Tooltip("角色描边缩放")]
	public float CharacterOutlineScale = 1f;

	[Tooltip("角色描边颜色")]
	public Color CharacterOutlineColor = Color.black;

	private void OnEnable()
	{
		BHLAKCDPDNC = transform.rotation * Vector3.forward;
		Shader.SetGlobalVector(OGKHHPBJMND.MJOIBHFABOA, new Vector4(0f - BHLAKCDPDNC.x, 0f - BHLAKCDPDNC.y, 0f - BHLAKCDPDNC.z, OpenCustomLight ? 1 : 0));
		Shader.SetGlobalColor(OGKHHPBJMND.BMMOFJIGBDM, CharacterGlobalColor);
		if (OpenCustomPointLightShadow && CustomPointLight != null)
		{
			Shader.EnableKeyword("_CUSTOM_POINT_LIGHT_SHADOW");
			Shader.SetGlobalVector(OGKHHPBJMND.OMNKNKNEEOF, CustomPointLight.position);
			JHBJNKNHAJM = CustomPointLight.position;
		}
		else
		{
			Shader.DisableKeyword("_CUSTOM_POINT_LIGHT_SHADOW");
		}
		if (CustomGlobalOutline)
		{
			Shader.EnableKeyword("_CUSTOM_GLOBAL_OUTLINE");
			KFLMLJMMIFO();
		}
		else
		{
			Shader.DisableKeyword("_CUSTOM_GLOBAL_OUTLINE");
		}
		NMDBJBJEFIK();
	}

	protected void Awake()
	{
		IGDNDKGPKKB = GetComponent<Camera>();
	}

	public void KFLMLJMMIFO()
	{
		if (CustomGlobalOutline)
		{
			Shader.SetGlobalFloat(OGKHHPBJMND.DLLBDHNJDIH, CharacterOutlineWidth);
			Shader.SetGlobalFloat(OGKHHPBJMND.DBDBKCONPIO, CharacterOutlineScale);
			Shader.SetGlobalColor(OGKHHPBJMND.MCAACPFGGLP, CharacterOutlineColor);
		}
	}

	protected void Update()
	{
		Vector3 vector = transform.rotation * Vector3.forward;
		if (BHLAKCDPDNC != vector)
		{
			BHLAKCDPDNC = Vector3.MoveTowards(BHLAKCDPDNC, vector, LightChangSpeed * Time.unscaledDeltaTime);
			Shader.SetGlobalVector(OGKHHPBJMND.MJOIBHFABOA, new Vector4(0f - BHLAKCDPDNC.x, 0f - BHLAKCDPDNC.y, 0f - BHLAKCDPDNC.z, OpenCustomLight ? 1 : 0));
		}
		if (OpenCustomPointLightShadow && CustomPointLight != null)
		{
			Vector3 position = CustomPointLight.position;
			if (position != JHBJNKNHAJM)
			{
				Shader.SetGlobalVector(OGKHHPBJMND.OMNKNKNEEOF, position);
				JHBJNKNHAJM = position;
			}
		}
	}

	private void OnDisable()
	{
		BHLAKCDPDNC = transform.rotation * Vector3.forward;
		Shader.SetGlobalVector(OGKHHPBJMND.MJOIBHFABOA, new Vector4(0f - BHLAKCDPDNC.x, 0f - BHLAKCDPDNC.y, 0f - BHLAKCDPDNC.z, 0f));
		Shader.DisableKeyword("_CUSTOM_POINT_LIGHT_SHADOW");
		Shader.DisableKeyword("_CUSTOM_GLOBAL_OUTLINE");
	}

	public void NMDBJBJEFIK()
	{
		Shader.SetGlobalColor(OGKHHPBJMND.NLLNABDOPHD, PlanarShadowColor);
		Shader.SetGlobalFloat(OGKHHPBJMND.PODBJMGHBLG, PlanarShadowHeight);
		Shader.SetGlobalFloat(OGKHHPBJMND.JMGFJBJMODK, PlanarShadowFalloff);
		Shader.SetGlobalFloat(OGKHHPBJMND.OLNLONGMFKL, PlanarShadowFalloffRange);
	}
}
