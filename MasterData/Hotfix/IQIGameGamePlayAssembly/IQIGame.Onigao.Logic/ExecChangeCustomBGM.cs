using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ExecChangeCustomBGM : BaseServiceExecution
{
	public override void Execute(LevelRegion region, LevelPlayer player)
	{
		ExecParamChangeCustomBGM obj = _config as ExecParamChangeCustomBGM;
		int regionCid = obj.regionCid;
		int audioCid = obj.audioCid;
		LevelRegion levelRegion = ((regionCid == 0) ? region : region.level.GetRegion(regionCid));
		levelRegion.customBgmCid = audioCid;
		region.NotifyCustomBgmChange(levelRegion, audioCid);
	}
}
