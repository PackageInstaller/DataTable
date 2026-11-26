using Lens.Framework.UI;
using UnityEngine;

[BinderParams(typeof(Transform))]
public enum TransformBinderWrapAttributeType
{
	position = 10001,
	localPosition = 20001,
	eulerAngles = 30001,
	localEulerAngles = 40001,
	rotation = 50002,
	localRotation = 60002,
	localScale = 70001,
	right = 80001,
	up = 90001,
	forward = 100001
}
