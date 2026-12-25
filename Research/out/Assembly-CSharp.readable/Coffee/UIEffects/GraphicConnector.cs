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

	protected static void AddConnector(GraphicConnector p1)
	{
		s_Connectors.Add(p1);
		s_Connectors.Sort((GraphicConnector graphicConnector2, GraphicConnector graphicConnector) => graphicConnector.priority - graphicConnector2.priority);
	}

	public static GraphicConnector FindConnector(Graphic p1)
	{
		if (!p1)
		{
			return s_EmptyConnector;
		}
		Type type = p1.GetType();
		GraphicConnector value = null;
		if (s_ConnectorMap.TryGetValue(type, out value))
		{
			return value;
		}
		foreach (GraphicConnector s_Connector in s_Connectors)
		{
			if (s_Connector.IsValid(p1))
			{
				s_ConnectorMap.Add(type, s_Connector);
				return s_Connector;
			}
		}
		return s_EmptyConnector;
	}

	protected virtual bool IsValid(Graphic p1)
	{
		return true;
	}

	public virtual Shader FindShader(string p1)
	{
		return Shader.Find("Hidden/" + p1);
	}

	public virtual void OnEnable(Graphic p1)
	{
	}

	public virtual void OnDisable(Graphic p1)
	{
	}

	public virtual void SetVerticesDirty(Graphic p1)
	{
		if ((bool)p1)
		{
			p1.SetVerticesDirty();
		}
	}

	public virtual void SetMaterialDirty(Graphic p1)
	{
		if ((bool)p1)
		{
			p1.SetMaterialDirty();
		}
	}

	public virtual void GetPositionFactor(EffectArea p1, int p2, Rect p3, Vector2 p4, out float p5, out float p6)
	{
		if (p1 == EffectArea.Fit)
		{
			p5 = Mathf.Clamp01((p4.x - p3.xMin) / p3.width);
			p6 = Mathf.Clamp01((p4.y - p3.yMin) / p3.height);
		}
		else
		{
			p5 = Mathf.Clamp01(p4.x / p3.width + 0.5f);
			p6 = Mathf.Clamp01(p4.y / p3.height + 0.5f);
		}
	}

	public virtual bool IsText(Graphic p1)
	{
		if ((bool)p1)
		{
			return p1 is Text;
		}
		return false;
	}

	public virtual void SetExtraChannel(ref UIVertex p1, Vector2 p2)
	{
		p1.uv1 = p2;
	}

	public virtual void GetNormalizedFactor(EffectArea p1, int p2, Matrix2x3 p3, Vector2 p4, out Vector2 p5)
	{
		p5 = p3 * p4;
	}
}
