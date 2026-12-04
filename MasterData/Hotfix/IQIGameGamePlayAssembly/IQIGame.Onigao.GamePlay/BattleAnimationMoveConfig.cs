using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[CreateAssetMenu(fileName = "BattleAnimationMoveAsset", menuName = "Create Scriptable Config/BattleAnimationMoveAsset")]
public class BattleAnimationMoveConfig : ScriptableObject
{
	public CameraCurveConfig.AnimationCurveArr curves = new CameraCurveConfig.AnimationCurveArr(3);

	public float maxMove;
}
