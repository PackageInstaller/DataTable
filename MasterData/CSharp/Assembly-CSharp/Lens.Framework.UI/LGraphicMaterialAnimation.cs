using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Graphic))]
public class LGraphicMaterialAnimation : MonoBehaviour
{
	[Serializable]
	public class PropertyData
	{
		public string name;

		public string type;

		public bool enabled;

		private int m_Id;

		public int Id
		{
			get
			{
				if (m_Id == 0)
				{
					m_Id = Shader.PropertyToID(name);
				}
				return m_Id;
			}
		}
	}

	public string mainColorPropertyName = "_MainColor";

	public List<PropertyData> Properties = new List<PropertyData>();

	public Material originMat;

	private Material m_AnimMat;

	private Graphic m_Graphic;

	private MeshRenderer m_ProxyRenderer;

	private MaterialPropertyBlock m_MaterialPropertyBlock;

	public Material AnimMat
	{
		get
		{
			if (m_AnimMat == null)
			{
				if (originMat == null)
				{
					return null;
				}
				m_AnimMat = AssetManager.Instance.Instantiate("LGraphicMaterialAnimation", originMat);
			}
			return m_AnimMat;
		}
	}

	public Graphic Graphic
	{
		get
		{
			if (!m_Graphic)
			{
				m_Graphic = GetComponent<Graphic>();
			}
			return m_Graphic;
		}
	}

	internal MeshRenderer ProxyRenderer
	{
		get
		{
			if (!m_ProxyRenderer)
			{
				m_ProxyRenderer = GetComponent<MeshRenderer>();
			}
			return m_ProxyRenderer;
		}
	}

	private MaterialPropertyBlock PropertyBlock => m_MaterialPropertyBlock ?? (m_MaterialPropertyBlock = new MaterialPropertyBlock());

	private void Awake()
	{
		m_ProxyRenderer = GetComponent<MeshRenderer>();
		m_MaterialPropertyBlock = new MaterialPropertyBlock();
		m_Graphic = GetComponent<Graphic>();
		InitMaterial();
	}

	public void InitMaterial()
	{
		if (m_Graphic.material != AnimMat)
		{
			m_Graphic.material = AnimMat;
		}
		if (m_ProxyRenderer.sharedMaterial != AnimMat)
		{
			m_ProxyRenderer.material = AnimMat;
		}
	}

	private void OnEnable()
	{
		ApplyProperties();
	}

	private void OnDestroy()
	{
		if ((bool)m_AnimMat)
		{
			AssetManager.Instance.DestroyNewAsset(m_AnimMat);
			m_AnimMat = null;
		}
	}

	private void LateUpdate()
	{
		ApplyProperties();
	}

	private void ApplyProperties()
	{
		if (m_AnimMat == null || !ProxyRenderer.HasPropertyBlock())
		{
			return;
		}
		ProxyRenderer.AZGetPropertyBlock("LGraphicMaterialAnimation", PropertyBlock);
		foreach (PropertyData property in Properties)
		{
			if (property.enabled)
			{
				SetValue(property);
			}
		}
	}

	private void SetValue(PropertyData propData)
	{
		switch (propData.type)
		{
		case "Color":
			if (PropertyBlock.HasColor(propData.Id))
			{
				if (propData.name == mainColorPropertyName)
				{
					Graphic.color = PropertyBlock.GetColor(propData.Id);
				}
				else
				{
					Graphic.material.SetColor(propData.Id, PropertyBlock.GetColor(propData.Id));
				}
			}
			break;
		case "Float":
		case "Range":
			if (PropertyBlock.HasFloat(propData.Id))
			{
				Graphic.material.SetFloat(propData.Id, PropertyBlock.GetFloat(propData.Id));
			}
			break;
		case "Vector":
			if (PropertyBlock.HasVector(propData.Id))
			{
				Graphic.material.SetVector(propData.Id, PropertyBlock.GetVector(propData.Id));
			}
			break;
		}
	}
}
