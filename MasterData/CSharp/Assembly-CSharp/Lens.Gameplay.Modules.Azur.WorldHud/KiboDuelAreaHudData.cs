using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class KiboDuelAreaHudData : HudDataHandler
{
	private KiBoDuelAreaData Area;

	public ECampType ownerCamp = ECampType.Nature;

	public ECampType occupyingCamep = ECampType.Nature;

	public float SelfPercent = 0.5f;

	public override void OnReset()
	{
		base.OnReset();
		Area = null;
		ownerCamp = ECampType.Nature;
		occupyingCamep = ECampType.Nature;
		SelfPercent = 0.5f;
	}

	public override void Init(int uuid, WorldHudDefine.EWorldHudType hudType, WorldHudDefine.IUserTokenData userToken = null)
	{
		base.Init(uuid, hudType, userToken);
		KiboDuelAreaToken kiboDuelAreaToken = (KiboDuelAreaToken)userToken;
		Area = kiboDuelAreaToken.area;
	}

	public override void CollectHudInfo()
	{
		ownerCamp = Area.ownerCamp;
		occupyingCamep = Area.occupyingCamp;
		SelfPercent = Area.percent;
	}
}
