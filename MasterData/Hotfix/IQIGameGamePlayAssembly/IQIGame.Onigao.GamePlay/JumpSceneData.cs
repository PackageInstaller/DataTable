using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class JumpSceneData : UIBaseData
{
	public int targetRegionCid;

	public int targetEntityMcId;

	public override void OnPoolReset()
	{
		targetRegionCid = 0;
		targetEntityMcId = 0;
	}

	public static JumpSceneData Create(int targetRegionCid, int targetEntityMcId)
	{
		JumpSceneData jumpSceneData = ClassPool<JumpSceneData>.Get();
		jumpSceneData.targetRegionCid = targetRegionCid;
		jumpSceneData.targetEntityMcId = targetEntityMcId;
		return jumpSceneData;
	}
}
