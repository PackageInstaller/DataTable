using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class CharacterShadowMark : MonoBehaviour
{
	public Vector3 centerOffset = new Vector3(0f, 1f, 0f);

	public float halfLength = 1.5f;

	public bool autoUpdateBounds = true;

	[SerializeField]
	[Range(0f, 100f)]
	private int m_priority;

	private CharacterShadowFeature.ShadowParam m_param;

	private bool isDirty;

	public int priority
	{
		get
		{
			return m_priority;
		}
		set
		{
			if (m_priority != value)
			{
				m_priority = value;
				m_param.priority = value;
				RenderDataHub.Instance.CharacterShadowData.SortByPriority();
			}
		}
	}

	public bool enableShowMask
	{
		set
		{
			if (m_param != null)
			{
				m_param.enableShow = value;
			}
		}
	}

	private void OnEnable()
	{
		isDirty = false;
		UpdateParam(null);
	}

	private void OnDisable()
	{
		if (m_param != null)
		{
			RenderDataHub.Instance.CharacterShadowData.UnregisterCharacter(m_param);
			foreach (CharacterShadowFeature.RenderUnit renderUnit in m_param.renderUnits)
			{
				renderUnit.renderer.shadowCastingMode = ShadowCastingMode.On;
			}
			m_param = null;
		}
		isDirty = false;
	}

	private void UpdateParam(AvatarData data)
	{
		if (m_param == null)
		{
			m_param = new CharacterShadowFeature.ShadowParam();
			m_param.renderUnits = new List<CharacterShadowFeature.RenderUnit>();
		}
		else
		{
			RenderDataHub.Instance.CharacterShadowData.UnregisterCharacter(m_param);
		}
		Transform transform = base.transform.Find("Global/Hips");
		bool flag = false;
		m_param.offset = centerOffset;
		m_param.halfLength = halfLength;
		m_param.transform = ((transform != null) ? transform : base.transform);
		m_param.priority = priority;
		m_param.lodLevel = 2;
		m_param.renderUnits.Clear();
		Bounds bounds = default;
		if (TryGetComponent<ModelControl>(out var component))
		{
			int num = 0;
			foreach (Component component2 in component.components)
			{
				Renderer renderer = component2 as Renderer;
				if (renderer == null)
				{
					continue;
				}
				if (autoUpdateBounds)
				{
					if (num == 0)
					{
						bounds = renderer.bounds;
					}
					else
					{
						bounds.Encapsulate(renderer.bounds);
					}
				}
				if (flag)
				{
					renderer.shadowCastingMode = ShadowCastingMode.On;
				}
				else
				{
					renderer.shadowCastingMode = ShadowCastingMode.On;
					ProcessRenderer(renderer);
				}
				num++;
			}
		}
		else
		{
			int num2 = 0;
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer2 in componentsInChildren)
			{
				if (flag)
				{
					renderer2.shadowCastingMode = ShadowCastingMode.On;
					ProcessRenderer(renderer2);
				}
				else
				{
					renderer2.shadowCastingMode = ShadowCastingMode.On;
				}
				if (autoUpdateBounds)
				{
					if (num2 == 0)
					{
						bounds = renderer2.bounds;
					}
					else
					{
						bounds.Encapsulate(renderer2.bounds);
					}
					num2++;
				}
			}
		}
		if (autoUpdateBounds)
		{
			m_param.offset = (centerOffset = Vector3.up * bounds.size.y * 0.5f);
			m_param.halfLength = (halfLength = bounds.size.magnitude * 0.625f);
		}
		RenderDataHub.Instance.CharacterShadowData.RegisterCharacter(m_param);
	}

	private void ProcessRenderer(Renderer r)
	{
		for (int i = 0; i < r.sharedMaterials.Length; i++)
		{
			Material material = r.sharedMaterials[i];
			if (!(material == null))
			{
				int num = material.FindPass("ShadowCaster");
				if (num >= 0)
				{
					m_param.renderUnits.Add(new CharacterShadowFeature.RenderUnit
					{
						renderer = r,
						material = material,
						subMesh = i,
						passIdx = num
					});
				}
			}
		}
	}
}
