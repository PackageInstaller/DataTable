using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityPlayMediaPackActionData : EEPEntityGroupActionData
{
	public string mediaPackageName;

	public EEPBindBodyType bindBodyType;

	public Vector3 bindOffset;

	public Vector3 bindRotate;

	public Vector3 bindScale = Vector3.one;

	public bool isFixedDuration = true;

	public float duration;
}
