using System;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class ItemTipsParam : IParameterData
{
	public Transform targetCast;

	public Action CloseCallback;

	public bool hideBgBtn;

	public ItemTipsParam(Transform transform)
	{
		targetCast = transform;
	}
}
