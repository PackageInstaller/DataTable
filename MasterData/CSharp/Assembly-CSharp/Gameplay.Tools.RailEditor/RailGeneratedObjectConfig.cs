using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("GeneratedObject_")]
public class RailGeneratedObjectConfig : RailConfigBase
{
	public RailGeneratedObjectType objectType;

	public RailGeneratedSeparateType separateType = RailGeneratedSeparateType.Even;

	public int m_ControlPointStartIndex;

	public int m_ControlPointEndIndex;

	public int totalCount;

	public Vector3 m_PositionOffset = Vector3.zero;

	public RailGeneratedOffsetMode offsetMode;

	public Color color = Color.white;

	public RailGeneratedObjectConfig()
	{
		Type = ERailConfigType.RailGeneratedObject;
	}
}
