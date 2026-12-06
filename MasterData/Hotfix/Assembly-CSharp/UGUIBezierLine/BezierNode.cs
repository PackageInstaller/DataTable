using System;
using UnityEngine;

namespace UGUIBezierLine;

[Serializable]
public class BezierNode
{
	public enum GDGEBFFMNGP
	{
		Free,
		Symmetric,
		Smooth,
		Left,
		Right,
		None
	}

	public enum OADKKMEABCG
	{
		In,
		Out
	}

	public Vector2 anchor;

	public Vector2 inHandle;

	public Vector2 outHandle;

	public GDGEBFFMNGP mode = GDGEBFFMNGP.None;

	public Color colorIn = Color.white;

	public Color colorOut = Color.white;

	public BezierNode(Vector2 HIBJHKBGELE)
	{
		anchor = HIBJHKBGELE;
		inHandle = HIBJHKBGELE;
		outHandle = HIBJHKBGELE;
		mode = GDGEBFFMNGP.None;
		colorIn = Color.white;
		colorOut = Color.white;
	}
}
