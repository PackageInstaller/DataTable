using CSnap.Math;
using UnityEngine;

namespace CSnap.Gameplay;

public interface IControllerExtend
{
	void SetFocus(GameObject go);

	void SetFocus(float3 pos);

	void SetFocus(uint entityID);
}
