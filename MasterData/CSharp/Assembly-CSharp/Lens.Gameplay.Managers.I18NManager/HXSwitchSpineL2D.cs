using Lens.Framework.UI;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using UnityEngine;

namespace Lens.Gameplay.Managers.I18NManager;

[DisallowMultipleComponent]
[DefaultExecutionOrder(10000)]
[AddComponentMenu("LUI/HXSwitchSpineL2D", 30)]
public class HXSwitchSpineL2D : MonoBehaviour
{
	private enum ResourceType
	{
		None,
		Spine,
		Live2D
	}

	private const string HxNodePath = "BgBox/Position/hx";

	private const string HxNodePathFallback = "BgBox/hx";

	private const string SpineRootPath = "BgBox/Position/SpineRoot";

	private const string SpineRootPathFallback = "BgBox/SpineRoot";

	private const string L2DRootPath = "BgBox/Position/L2DRoot";

	private const string Live2DObjectPath = "BgBox/Position/L2DRoot/Live2DObject";

	private const string HxParameterName = "hx";

	private const int ReinforceFrames = 8;

	private ResourceType m_resourceType;

	private GameObject m_hxNode;

	private Transform m_live2DObject;

	private CubismParametersInspector m_parametersInspector;

	private CubismParameter m_hxParameter;

	private CubismParameterStore m_parameterStore;

	private float m_targetHxValue;

	private int m_reinforceFrames;

	private void OnEnable()
	{
		if (!(GetComponentInParent<LPaintingScaler>() != null))
		{
			Refresh();
		}
	}

	private void OnDisable()
	{
		ClearCache();
	}

	private void LateUpdate()
	{
		if (m_resourceType == ResourceType.Live2D && m_reinforceFrames > 0 && ApplyLive2DHx(m_targetHxValue))
		{
			m_reinforceFrames--;
		}
	}

	[ContextMenu("Refresh HX Visibility")]
	public void Refresh()
	{
		m_resourceType = ResolveResourceType();
		bool flag = !I18NManager.AntiHXEnabled;
		m_targetHxValue = (flag ? 0f : 1f);
		switch (m_resourceType)
		{
		case ResourceType.Spine:
			ApplySpineHx(flag);
			m_reinforceFrames = 0;
			break;
		case ResourceType.Live2D:
			ApplyLive2DHx(m_targetHxValue);
			m_reinforceFrames = 8;
			break;
		default:
			m_reinforceFrames = 0;
			break;
		}
	}

	private void ApplySpineHx(bool active)
	{
		if (m_hxNode == null)
		{
			Transform transform = FindByPathOrFallback("BgBox/Position/hx", "BgBox/hx");
			m_hxNode = ((transform != null) ? transform.gameObject : null);
		}
		if (m_hxNode != null && m_hxNode.activeSelf != active)
		{
			m_hxNode.SetActive(active);
		}
	}

	private bool ApplyLive2DHx(float value)
	{
		if (!EnsureLive2DReferences())
		{
			return false;
		}
		if (!Mathf.Approximately(m_hxParameter.Value, value))
		{
			m_hxParameter.Value = value;
		}
		if (m_parameterStore != null)
		{
			m_parameterStore.SaveParameters();
		}
		return Mathf.Approximately(m_hxParameter.Value, value);
	}

	private ResourceType ResolveResourceType()
	{
		if (HasChildContent(transform.Find("BgBox/Position/L2DRoot")))
		{
			return ResourceType.Live2D;
		}
		if (HasChildContent(FindByPathOrFallback("BgBox/Position/SpineRoot", "BgBox/SpineRoot")))
		{
			return ResourceType.Spine;
		}
		return ResourceType.None;
	}

	private Transform FindByPathOrFallback(string path, string fallbackPath)
	{
		return transform.Find(path) ?? transform.Find(fallbackPath);
	}

	private bool EnsureLive2DReferences()
	{
		if (m_hxParameter != null && m_parametersInspector != null)
		{
			return true;
		}
		if (m_live2DObject == null)
		{
			m_live2DObject = transform.Find("BgBox/Position/L2DRoot/Live2DObject");
		}
		if (m_live2DObject == null || !m_live2DObject.gameObject.activeInHierarchy)
		{
			return false;
		}
		m_parametersInspector = m_live2DObject.GetComponent<CubismParametersInspector>();
		if (m_parametersInspector == null)
		{
			return false;
		}
		m_parameterStore = m_parametersInspector.GetComponent<CubismParameterStore>();
		m_hxParameter = FindHxParameter(m_parametersInspector.GetComponentsInChildren<CubismParameter>(includeInactive: true));
		return m_hxParameter != null;
	}

	private void ClearLive2DParamCache()
	{
		m_parametersInspector = null;
		m_hxParameter = null;
		m_parameterStore = null;
	}

	private static CubismParameter FindHxParameter(CubismParameter[] parameters)
	{
		if (parameters == null)
		{
			return null;
		}
		foreach (CubismParameter cubismParameter in parameters)
		{
			if (cubismParameter != null && IsHxParameter(cubismParameter))
			{
				return cubismParameter;
			}
		}
		return null;
	}

	private static bool IsHxParameter(CubismParameter parameter)
	{
		if (parameter.Id == "hx" || parameter.name == "hx")
		{
			return true;
		}
		CubismDisplayInfoParameterName component = parameter.GetComponent<CubismDisplayInfoParameterName>();
		if (component == null)
		{
			return false;
		}
		if (!(component.Name == "hx"))
		{
			return component.DisplayName == "hx";
		}
		return true;
	}

	private static bool HasChildContent(Transform root)
	{
		if (root != null)
		{
			return root.childCount > 0;
		}
		return false;
	}

	private void ClearCache()
	{
		m_resourceType = ResourceType.None;
		m_hxNode = null;
		m_live2DObject = null;
		ClearLive2DParamCache();
		m_reinforceFrames = 0;
	}
}
