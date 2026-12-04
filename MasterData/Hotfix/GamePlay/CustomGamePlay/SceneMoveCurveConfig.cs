using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "SceneMoveCurveAsset", menuName = "ScriptableObjects/SceneMoveCurveAsset")]
public class SceneMoveCurveConfig : ScriptableObject
{
	[Header("曲线类型")]
	public ESceneObjMoveCurveType CurveType = ESceneObjMoveCurveType.SpeedCurve;

	[Header("曲线倍率")]
	public float Ratio = 1f;

	[Header("采样曲线")]
	public AnimationCurve AnimationCurve;
}
