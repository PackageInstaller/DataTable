using System;
using System.Collections.Generic;
using UnityEngine;

namespace IWanna.EditorMono;

[Serializable]
public class GridConfig
{
	[SerializeField]
	private bool m_ShowGrid = true;

	[SerializeField]
	private bool m_SnapToGrid = true;

	[SerializeField]
	private float m_CellSize = 0.64f;

	[SerializeField]
	private float m_StageWidth = 19.2f;

	[SerializeField]
	private float m_StageHeight = 10.8f;

	[SerializeField]
	private float m_OriginX;

	[SerializeField]
	private float m_OriginY;

	[SerializeField]
	private Color m_GridColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);

	[SerializeField]
	private Color m_PointColor = new Color(0.8f, 0.8f, 0.8f, 0.85f);

	[SerializeField]
	private float m_DeleteBrushRadius = 0.3f;

	public bool ShowGrid
	{
		get
		{
			return m_ShowGrid;
		}
		set
		{
			m_ShowGrid = value;
		}
	}

	public bool SnapToGrid
	{
		get
		{
			return m_SnapToGrid;
		}
		set
		{
			m_SnapToGrid = value;
		}
	}

	public float CellSize
	{
		get
		{
			return m_CellSize;
		}
		set
		{
			m_CellSize = Mathf.Max(0.1f, value);
		}
	}

	public float StageWidth
	{
		get
		{
			return m_StageWidth;
		}
		set
		{
			m_StageWidth = Mathf.Max(1f, value);
		}
	}

	public float StageHeight
	{
		get
		{
			return m_StageHeight;
		}
		set
		{
			m_StageHeight = Mathf.Max(1f, value);
		}
	}

	public float OriginX
	{
		get
		{
			return m_OriginX;
		}
		set
		{
			m_OriginX = value;
		}
	}

	public float OriginY
	{
		get
		{
			return m_OriginY;
		}
		set
		{
			m_OriginY = value;
		}
	}

	public float CenterX
	{
		get
		{
			return m_OriginX + m_StageWidth * 0.5f;
		}
		set
		{
			m_OriginX = value - m_StageWidth * 0.5f;
		}
	}

	public float CenterY
	{
		get
		{
			return m_OriginY + m_StageHeight * 0.5f;
		}
		set
		{
			m_OriginY = value - m_StageHeight * 0.5f;
		}
	}

	public Color GridColor
	{
		get
		{
			return m_GridColor;
		}
		set
		{
			m_GridColor = value;
		}
	}

	public Color PointColor
	{
		get
		{
			return m_PointColor;
		}
		set
		{
			m_PointColor = value;
		}
	}

	public float DeleteBrushRadius
	{
		get
		{
			return m_DeleteBrushRadius;
		}
		set
		{
			m_DeleteBrushRadius = Mathf.Max(0.1f, value);
		}
	}

	public Vector3 Center => new Vector3(m_OriginX + m_StageWidth * 0.5f, m_OriginY + m_StageHeight * 0.5f, 0f);

	public Vector3 BottomLeft => new Vector3(m_OriginX, m_OriginY, 0f);

	public Vector3 BottomRight => new Vector3(m_OriginX + m_StageWidth, m_OriginY, 0f);

	public Vector3 TopLeft => new Vector3(m_OriginX, m_OriginY + m_StageHeight, 0f);

	public Vector3 TopRight => new Vector3(m_OriginX + m_StageWidth, m_OriginY + m_StageHeight, 0f);

	public static GridConfig DMLNDJJNMFP(IDictionary<string, string> DMLAAAJAFLL)
	{
		GridConfig gridConfig = new GridConfig();
		if (DMLAAAJAFLL == null)
		{
			return gridConfig;
		}
		if (DMLAAAJAFLL.TryGetValue("OriginX", out var value))
		{
			gridConfig.m_OriginX = float.Parse(value);
		}
		else
		{
			gridConfig.m_OriginX = 0f;
		}
		if (DMLAAAJAFLL.TryGetValue("OriginY", out var value2))
		{
			gridConfig.m_OriginY = float.Parse(value2);
		}
		else
		{
			gridConfig.m_OriginY = 0f;
		}
		if (DMLAAAJAFLL.TryGetValue("StageWidth", out var value3))
		{
			gridConfig.m_StageWidth = float.Parse(value3);
		}
		if (DMLAAAJAFLL.TryGetValue("StageHeight", out var value4))
		{
			gridConfig.m_StageHeight = float.Parse(value4);
		}
		if (DMLAAAJAFLL.TryGetValue("CellSize", out var value5))
		{
			gridConfig.m_CellSize = float.Parse(value5);
		}
		return gridConfig;
	}

	public Vector3 EMBMOPMEAJE(Vector3 OPADFCOKLIM)
	{
		float x = Mathf.Round(OPADFCOKLIM.x / m_CellSize) * m_CellSize;
		float y = Mathf.Round(OPADFCOKLIM.y / m_CellSize) * m_CellSize;
		return new Vector3(x, y, 0f);
	}

	public Vector3 EIDLBNJGPKN(Vector3 OPADFCOKLIM, Vector2 EFLKHHPLIGF)
	{
		Vector3 bottomLeft = BottomLeft;
		float num = OPADFCOKLIM.x - bottomLeft.x;
		float num2 = OPADFCOKLIM.y - bottomLeft.y;
		float x = Mathf.Floor(num / m_CellSize) * m_CellSize + bottomLeft.x;
		float y = Mathf.Floor(num2 / m_CellSize) * m_CellSize + bottomLeft.y;
		return new Vector3(x, y, 0f);
	}
}
