using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[CreateAssetMenu(menuName = "CreateCustomAsset/RailEditor/RailConfig")]
public class RailConfig : ScriptableObject
{
	public RailGroup railGroups = new RailGroup();

	public static RailGroup CreateDefaultRailGroup()
	{
		Rail item = new Rail
		{
			ID = 0,
			mainRailId = -1,
			relatedPosition = Vector3.zero,
			relatedRotation = Quaternion.identity,
			relatedScale = Vector3.one,
			speed = 0f,
			radius = 0f,
			description = "Default Rail",
			effectPath = string.Empty,
			mark = string.Empty,
			controlPoints = new List<ControlPoint>
			{
				MakeControlPoint(0, new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, -0.1f)),
				MakeControlPoint(1, new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f / 3f)),
				MakeControlPoint(2, new Vector3(0f, 0f, 2f), new Vector3(0f, 0f, -0.1f))
			}
		};
		return new RailGroup
		{
			ID = 0,
			position = Vector3.zero,
			rotation = Quaternion.identity,
			scale = Vector3.one,
			isRelatedTRS = false,
			description = "Default RailGroup",
			effectPath = string.Empty,
			rails = new List<Rail> { item }
		};
	}

	private static ControlPoint MakeControlPoint(int id, Vector3 pos, Vector3 tangent)
	{
		return new ControlPoint
		{
			ID = id,
			mainControlPointId = -1,
			relatedPosition = pos,
			relatedRotation = Quaternion.identity,
			relatedScale = Vector3.one,
			tangentIn = tangent,
			tangentOut = tangent * -1f,
			speed = 0f,
			radius = 0f,
			bindData = new List<RailBindData>()
		};
	}
}
