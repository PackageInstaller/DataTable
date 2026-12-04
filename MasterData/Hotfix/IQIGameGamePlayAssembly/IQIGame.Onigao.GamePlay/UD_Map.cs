using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Map : UIBaseData
{
	public int regionCid { get; private set; }

	public int targetEntityMcid { get; private set; }

	public bool playQuestTrackHint { get; private set; }

	public static UD_Map Create(int regionCid, int targetEntityMcid = 0, bool playQuestTrackHint = false)
	{
		UD_Map uD_Map = ClassPool<UD_Map>.Get();
		uD_Map.regionCid = regionCid;
		uD_Map.targetEntityMcid = targetEntityMcid;
		uD_Map.playQuestTrackHint = playQuestTrackHint;
		return uD_Map;
	}

	public override void OnPoolReset()
	{
		regionCid = 0;
		targetEntityMcid = 0;
		playQuestTrackHint = false;
	}
}
