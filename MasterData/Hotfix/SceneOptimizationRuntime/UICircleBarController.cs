using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class UICircleBarController : MonoBehaviour
{
	private static readonly int m_UITexID = Shader.PropertyToID("_UITex");

	private static readonly int m_UIGlobalTexID = Shader.PropertyToID("_UIGlobalTex");

	private static readonly int m_TillingOffsetID = Shader.PropertyToID("_UITex_ST");

	private static readonly int m_UIGlobalTexTillingOffsetID = Shader.PropertyToID("_UIGlobalTex_ST");

	private static readonly int m_StartDistID = Shader.PropertyToID("_StartDist");

	private static readonly int m_EndDistID = Shader.PropertyToID("_EndDist");

	private static readonly int m_StartAngleID = Shader.PropertyToID("_StartAngle");

	private static readonly int m_EndAngleID = Shader.PropertyToID("_EndAngle");

	private static readonly int m_DensityID = Shader.PropertyToID("_Density");

	private static readonly int m_VerticalDensityID = Shader.PropertyToID("_VerticalDensity");

	private static readonly int m_AngleOffsetID = Shader.PropertyToID("_AngleOffset");

	private static readonly int m_ControlLerpID = Shader.PropertyToID("_ControlLerp");

	private static readonly int m_ControlLerpVerticalID = Shader.PropertyToID("_ControlLerpVertical");

	private static readonly int m_ColorIntensityID = Shader.PropertyToID("_ColorIntensity");

	private static readonly int m_LeftOrRightID = Shader.PropertyToID("_LeftOrRight");

	private static readonly int m_BottomOrTopID = Shader.PropertyToID("_BottomOrTop");

	[SerializeField]
	private bool m_BlockControl;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_ControlLerp;

	[SerializeField]
	[Range(1f, 100f)]
	private float m_Density;

	[SerializeField]
	private bool RefreshInInspector;

	[Space(15f)]
	[Header("Texture")]
	[SerializeField]
	private Texture2D m_UITexture;

	[SerializeField]
	private Vector4 m_TillingOffset = new Vector4(1f, 1f, 0f, 0f);

	[Space(15f)]
	[Header("Radius")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_StartDist;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_EndDist = 1f;

	[Space(15f)]
	[Header("Circle")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_StartAngle;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_EndAngle = 1f;

	[Space(15f)]
	[SerializeField]
	[Range(-1f, 1f)]
	private float m_AngleOffset;

	[Space(15f)]
	[Header("Color")]
	[SerializeField]
	[Range(0f, 10f)]
	private float m_ColorIntensity = 1f;

	private SpriteRenderer m_Renderer;

	private Image m_Image;

	private MaterialPropertyBlock m_Block;

	private bool m_IsRect;

	[Space(15f)]
	[Header("Rect")]
	[SerializeField]
	private Texture2D m_UIGlobalTexture;

	[SerializeField]
	private Vector4 m_GlobalTextureTillingOffset = new Vector4(1f, 1f, 0f, 0f);

	[SerializeField]
	[Range(0f, 1f)]
	private float m_ControlLerpVertical;

	[SerializeField]
	[Range(1f, 100f)]
	private int m_DensityVertical;

	[SerializeField]
	private bool m_DisappearFromRight;

	[SerializeField]
	private bool m_DisappearFromTop;

	private bool m_Inited;

	private bool m_Is3D;

	public float ControlLerp
	{
		get
		{
			return m_ControlLerp;
		}
		set
		{
			m_ControlLerp = value;
			SetMaterial();
		}
	}

	public float Density
	{
		get
		{
			return m_Density;
		}
		set
		{
			m_Density = value;
			SetMaterial();
		}
	}

	public Sprite UIGlobalTextture
	{
		set
		{
			m_UIGlobalTexture = value.texture;
			Rect textureRect = value.textureRect;
			Vector2 vector = new Vector2(m_UIGlobalTexture.width, m_UIGlobalTexture.height);
			float x = textureRect.width / vector.x;
			float y = textureRect.height / vector.y;
			float z = textureRect.x / vector.x;
			float w = textureRect.y / vector.y;
			m_GlobalTextureTillingOffset = new Vector4(x, y, z, w);
			SetMaterial();
		}
	}

	public float ControlLerpVertical
	{
		get
		{
			return m_ControlLerpVertical;
		}
		set
		{
			m_ControlLerpVertical = value;
			SetMaterial();
		}
	}

	public int DensityVertical
	{
		get
		{
			return m_DensityVertical;
		}
		set
		{
			m_DensityVertical = value;
			SetMaterial();
		}
	}

	private void Start()
	{
		if (Application.isPlaying)
		{
			m_Inited = false;
			Init();
		}
		else if (RefreshInInspector)
		{
			m_Inited = false;
			Init();
		}
	}

	private void Init()
	{
		if (m_Inited)
		{
			return;
		}
		m_Renderer = GetComponent<SpriteRenderer>();
		if (m_Renderer != null)
		{
			m_Is3D = true;
			m_Block = new MaterialPropertyBlock();
			m_Renderer.GetPropertyBlock(m_Block);
			m_IsRect = m_Renderer.sharedMaterial.IsKeywordEnabled("_IS_RECT");
		}
		else
		{
			m_Is3D = false;
			if (!Application.isPlaying)
			{
				return;
			}
			m_Image = GetComponent<Image>();
			if (m_Image == null)
			{
				Debug.LogError("CircleBar had No SpriteRenderer and No Image !!!");
				return;
			}
			m_Image.material = new Material(m_Image.material);
			m_IsRect = m_Image.material.IsKeywordEnabled("_IS_RECT");
		}
		m_Inited = true;
		SetMaterial();
	}

	public void SetMaterial()
	{
		if (!m_Inited)
		{
			Init();
		}
		if (m_Is3D)
		{
			if (!(m_Renderer == null))
			{
				SetMaterial(m_Block);
				m_Renderer.SetPropertyBlock(m_Block);
			}
		}
		else if (!(m_Image == null))
		{
			SetMaterial(m_Image);
		}
	}

	private void SetMaterial(MaterialPropertyBlock block)
	{
		if (m_UITexture != null)
		{
			block.SetTexture(m_UITexID, m_UITexture);
		}
		block.SetFloat(m_StartDistID, m_StartDist);
		block.SetFloat(m_EndDistID, m_EndDist);
		block.SetFloat(m_StartAngleID, m_StartAngle);
		block.SetFloat(m_EndAngleID, m_EndAngle);
		block.SetFloat(m_DensityID, m_Density);
		block.SetFloat(m_AngleOffsetID, m_AngleOffset);
		if (m_BlockControl)
		{
			block.SetFloat(m_ControlLerpID, 1f - Mathf.Floor(m_ControlLerp * m_Density) / m_Density);
		}
		else
		{
			block.SetFloat(m_ControlLerpID, 1f - m_ControlLerp);
		}
		block.SetFloat(m_ColorIntensityID, m_ColorIntensity);
		block.SetVector(m_TillingOffsetID, m_TillingOffset);
		if (m_IsRect)
		{
			block.SetFloat(m_LeftOrRightID, m_DisappearFromRight ? 1f : 0f);
			block.SetFloat(m_BottomOrTopID, m_DisappearFromTop ? 1f : 0f);
			block.SetFloat(m_VerticalDensityID, m_DensityVertical);
			if (m_UIGlobalTexture != null)
			{
				block.SetTexture(m_UIGlobalTexID, m_UIGlobalTexture);
			}
			block.SetVector(m_UIGlobalTexTillingOffsetID, m_GlobalTextureTillingOffset);
			if (m_BlockControl)
			{
				block.SetFloat(m_ControlLerpID, 1f - Mathf.Floor(m_ControlLerp * m_Density) / m_Density);
				block.SetFloat(m_ControlLerpVerticalID, 1f - Mathf.Floor(m_ControlLerpVertical * (float)m_DensityVertical) / (float)m_DensityVertical);
			}
			else
			{
				block.SetFloat(m_ControlLerpID, 1f - m_ControlLerp);
				block.SetFloat(m_ControlLerpVerticalID, 1f - m_ControlLerpVertical);
			}
		}
	}

	private void SetMaterial(Image image)
	{
		if (m_UITexture != null)
		{
			image.material.SetTexture(m_UITexID, m_UITexture);
		}
		image.material.SetFloat(m_StartDistID, m_StartDist);
		image.material.SetFloat(m_EndDistID, m_EndDist);
		image.material.SetFloat(m_StartAngleID, m_StartAngle);
		image.material.SetFloat(m_EndAngleID, m_EndAngle);
		image.material.SetFloat(m_DensityID, m_Density);
		image.material.SetFloat(m_AngleOffsetID, m_AngleOffset);
		if (m_BlockControl)
		{
			image.material.SetFloat(m_ControlLerpID, 1f - Mathf.Floor(m_ControlLerp * m_Density) / m_Density);
		}
		else
		{
			image.material.SetFloat(m_ControlLerpID, 1f - m_ControlLerp);
		}
		image.material.SetFloat(m_ColorIntensityID, m_ColorIntensity);
		image.material.SetVector(m_TillingOffsetID, m_TillingOffset);
		if (m_IsRect)
		{
			image.material.SetFloat(m_LeftOrRightID, m_DisappearFromRight ? 1f : 0f);
			image.material.SetFloat(m_BottomOrTopID, m_DisappearFromTop ? 1f : 0f);
			image.material.SetFloat(m_VerticalDensityID, m_DensityVertical);
			if (m_UIGlobalTexture != null)
			{
				image.material.SetTexture(m_UIGlobalTexID, m_UIGlobalTexture);
			}
			image.material.SetVector(m_UIGlobalTexTillingOffsetID, m_GlobalTextureTillingOffset);
			if (m_BlockControl)
			{
				image.material.SetFloat(m_ControlLerpID, 1f - Mathf.Floor(m_ControlLerp * m_Density) / m_Density);
				image.material.SetFloat(m_ControlLerpVerticalID, 1f - Mathf.Floor(m_ControlLerpVertical * (float)m_DensityVertical) / (float)m_DensityVertical);
			}
			else
			{
				image.material.SetFloat(m_ControlLerpID, 1f - m_ControlLerp);
				image.material.SetFloat(m_ControlLerpVerticalID, 1f - m_ControlLerpVertical);
			}
		}
	}
}
