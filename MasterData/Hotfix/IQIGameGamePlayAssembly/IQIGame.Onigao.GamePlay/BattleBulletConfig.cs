using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[CreateAssetMenu(fileName = "BattleBulletAsset", menuName = "Create Scriptable Config/BattleBulletConfigAsset")]
public class BattleBulletConfig : ScriptableObject
{
	public BulletConfig[] bulletConfig;
}
