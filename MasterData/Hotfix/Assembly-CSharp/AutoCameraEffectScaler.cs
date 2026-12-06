using System.Collections.Generic;
using UnityEngine;

public class AutoCameraEffectScaler : MonoBehaviour
{
	public float scale = 1f;

	private static List<AutoCameraEffectScaler> KHBGMBMNMOP = new List<AutoCameraEffectScaler>(32);

	public static IReadOnlyList<AutoCameraEffectScaler> AFNJFIFJEIP => KHBGMBMNMOP;

	private void OnDestroy()
	{
		KHBGMBMNMOP.Remove(this);
	}

	private void Awake()
	{
		KHBGMBMNMOP.Add(this);
	}
}
