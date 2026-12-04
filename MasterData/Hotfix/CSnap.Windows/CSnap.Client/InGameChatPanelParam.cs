using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class InGameChatPanelParam : IParameterData
{
	public Transform targetCast;

	public InGameChatPanelParam(Transform transform)
	{
		targetCast = transform;
	}
}
