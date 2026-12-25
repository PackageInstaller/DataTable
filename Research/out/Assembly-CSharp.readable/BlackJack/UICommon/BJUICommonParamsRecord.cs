using UnityEngine;

namespace BlackJack.UICommon;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class BJUICommonParamsRecord : MonoBehaviour
{
	public string propertyName = "";

	[SerializeField]
	public Material m_keyMaterials;

	[SerializeField]
	private float m_ui_float_1 = 1f;

	[SerializeField]
	private float m_ui_float_2 = 1f;

	[SerializeField]
	private float m_ui_float_3 = 1f;

	[SerializeField]
	private float m_ui_float_4 = 1f;

	[SerializeField]
	private float m_ui_float_5 = 1f;

	[SerializeField]
	private float m_ui_float_6 = 1f;

	[SerializeField]
	public string m_ui_float_Tex_1;

	[SerializeField]
	public string m_ui_float_Tex_2;

	[SerializeField]
	public string m_ui_float_Tex_3;

	[SerializeField]
	public string m_ui_float_Tex_4;

	[SerializeField]
	public string m_ui_float_Tex_5;

	[SerializeField]
	public string m_ui_float_Tex_6;

	[SerializeField]
	private Vector4 m_ui_Tiling_1 = new Vector4(1f, 1f, 0f, 0f);

	[SerializeField]
	private Vector4 m_ui_Tiling_2 = new Vector4(1f, 1f, 0f, 0f);

	[SerializeField]
	private Vector4 m_ui_Tiling_3 = new Vector4(1f, 1f, 0f, 0f);

	[SerializeField]
	private Vector4 m_ui_Tiling_4 = new Vector4(1f, 1f, 0f, 0f);

	[SerializeField]
	public string m_ui_Tiling_Tex_1;

	[SerializeField]
	public string m_ui_Tiling_Tex_2;

	[SerializeField]
	public string m_ui_Tiling_Tex_3;

	[SerializeField]
	public string m_ui_Tiling_Tex_4;

	[SerializeField]
	private Color m_Color_1 = Color.white;

	[SerializeField]
	private Color m_Color_2 = Color.white;

	[SerializeField]
	private Color m_Color_3 = Color.white;

	[SerializeField]
	private Color m_Color_4 = Color.white;

	[SerializeField]
	public string m_Color_tex_1;

	[SerializeField]
	public string m_Color_tex_2;

	[SerializeField]
	public string m_Color_tex_3;

	[SerializeField]
	public string m_Color_tex_4;

	private bool m_bEnable;

	private void Start()
	{
	}

	private void Update()
	{
		UpdateAllParams();
	}

	private void OnEnable()
	{
		m_bEnable = true;
	}

	private void OnDisable()
	{
		m_bEnable = false;
	}

	public void UpdateAllParams()
	{
		if (!(m_keyMaterials != null) || !m_bEnable)
		{
			return;
		}
		Material keyMaterials = m_keyMaterials;
		if (keyMaterials != null)
		{
			if (m_ui_float_Tex_1 != "")
			{
				keyMaterials.SetFloat(m_ui_float_Tex_1, m_ui_float_1);
			}
			if (m_ui_float_Tex_2 != "")
			{
				keyMaterials.SetFloat(m_ui_float_Tex_2, m_ui_float_2);
			}
			if (m_ui_float_Tex_3 != "")
			{
				keyMaterials.SetFloat(m_ui_float_Tex_3, m_ui_float_3);
			}
			if (m_ui_float_Tex_4 != "")
			{
				keyMaterials.SetFloat(m_ui_float_Tex_4, m_ui_float_4);
			}
			if (m_ui_float_Tex_5 != "")
			{
				keyMaterials.SetFloat(m_ui_float_Tex_5, m_ui_float_5);
			}
			if (m_ui_float_Tex_6 != "")
			{
				keyMaterials.SetFloat(m_ui_float_Tex_6, m_ui_float_6);
			}
			if (m_Color_tex_1 != "")
			{
				keyMaterials.SetColor(m_Color_tex_1, m_Color_1);
			}
			if (m_Color_tex_2 != "")
			{
				keyMaterials.SetColor(m_Color_tex_2, m_Color_2);
			}
			if (m_Color_tex_3 != "")
			{
				keyMaterials.SetColor(m_Color_tex_3, m_Color_3);
			}
			if (m_Color_tex_4 != "")
			{
				keyMaterials.SetColor(m_Color_tex_4, m_Color_4);
			}
			if (m_ui_Tiling_Tex_1 != "")
			{
				keyMaterials.SetVector(m_ui_Tiling_Tex_1, m_ui_Tiling_1);
			}
			if (m_ui_Tiling_Tex_2 != "")
			{
				keyMaterials.SetVector(m_ui_Tiling_Tex_2, m_ui_Tiling_2);
			}
			if (m_ui_Tiling_Tex_3 != "")
			{
				keyMaterials.SetVector(m_ui_Tiling_Tex_3, m_ui_Tiling_3);
			}
			if (m_ui_Tiling_Tex_4 != "")
			{
				keyMaterials.SetVector(m_ui_Tiling_Tex_4, m_ui_Tiling_4);
			}
		}
	}
}
