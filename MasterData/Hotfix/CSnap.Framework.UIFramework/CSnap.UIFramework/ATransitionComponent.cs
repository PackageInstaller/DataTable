using System;
using UnityEngine;

namespace CSnap.UIFramework;

public abstract class ATransitionComponent : MonoBehaviour
{
	public abstract void Animate(Transform target, Action callWhenFinished);
}
