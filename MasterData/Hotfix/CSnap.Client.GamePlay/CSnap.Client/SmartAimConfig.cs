using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(fileName = "SmartAimConfig_Default.asset", menuName = "ProjectX/SmartAimConfig")]
public class SmartAimConfig : ScriptableObject
{
	public float MaxDistance = 45f;

	public AnimationCurve LockSlider = new AnimationCurve();

	public float LockSliderSpeedMax = 1f;

	public float LockSliderClearTime = 1f;

	public bool isFireRotate;

	public SmartAimRotateConfig smartAimRotateConfig;

	public float QueueFireListSaveTime = 0.3f;

	public Vector2 NormalSmartAim = new Vector2(1624f, 722f);

	public Vector2 NormalSmartAimInner = new Vector2(154f, 92f);

	public Vector2 SecondSmartAim = new Vector2(1624f, 722f);

	public Vector2 SecondSmartAimInner = new Vector2(154f, 92f);
}
