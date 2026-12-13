using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

public class GraphicConnector
{
	private static readonly List<GraphicConnector> s_Connectors = new List<GraphicConnector>();

	private static readonly Dictionary<Type, GraphicConnector> s_ConnectorMap = new Dictionary<Type, GraphicConnector>();

	private static readonly GraphicConnector s_EmptyConnector = new GraphicConnector();

	protected virtual int priority => -1;

	public virtual AdditionalCanvasShaderChannels extraChannel => AdditionalCanvasShaderChannels.TexCoord1;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
		AddConnector(new GraphicConnector());
	}

	protected static void AddConnector(GraphicConnector _1)
	{
		s_Connectors.Add(_1);
		s_Connectors.Sort((GraphicConnector graphicConnector2, GraphicConnector graphicConnector) => graphicConnector.priority - graphicConnector2.priority);
	}

	public static GraphicConnector FindConnector(Graphic _1)
	{
		if (!_1)
		{
			return s_EmptyConnector;
		}
		Type type = _1.GetType();
		GraphicConnector value = null;
		if (s_ConnectorMap.TryGetValue(type, out value))
		{
			return value;
		}
		foreach (GraphicConnector s_Connector in s_Connectors)
		{
			if (s_Connector.IsValid(_1))
			{
				s_ConnectorMap.Add(type, s_Connector);
				return s_Connector;
			}
		}
		return s_EmptyConnector;
	}

	protected virtual bool IsValid(Graphic _1)
	{
		return true;
	}

	public virtual Shader FindShader(string _1)
	{
		return Shader.Find("Hidden/" + _1);
	}

	public virtual void OnEnable(Graphic _1)
	{
	}

	public virtual void OnDisable(Graphic _1)
	{
	}

	public virtual void SetVerticesDirty(Graphic _1)
	{
		if ((bool)_1)
		{
			_1.SetVerticesDirty();
		}
	}

	public virtual void SetMaterialDirty(Graphic _1)
	{
		if ((bool)_1)
		{
			_1.SetMaterialDirty();
		}
	}

	public virtual void GetPositionFactor(EffectArea _1, int _1, Rect _1, Vector2 _1, out float _1, out float _1)
	{
		if (_1 == EffectArea.Fit)
		{
			_1 = Mathf.Clamp01((_1.x - _1.xMin) / _1.width);
			_1 = Mathf.Clamp01((_1.y - _1.yMin) / _1.height);
		}
		else
		{
			_1 = Mathf.Clamp01(_1.x / _1.width + 0.5f);
			_1 = Mathf.Clamp01(_1.y / _1.height + 0.5f);
		}
	}

	public virtual bool IsText(Graphic _1)
	{
		if ((bool)_1)
		{
			return _1 is Text;
		}
		return false;
	}

	public virtual void SetExtraChannel(ref UIVertex _1, Vector2 _1)
	{
		_1.uv1 = _1;
	}

	public virtual void GetNormalizedFactor(EffectArea _1, int _1, Matrix2x3 _1, Vector2 _1, out Vector2 _1)
	{
		_1 *= _1;
	}
}
