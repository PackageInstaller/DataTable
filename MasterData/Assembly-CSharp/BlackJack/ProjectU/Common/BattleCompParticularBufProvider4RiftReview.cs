using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider4RiftReview : BattleCompParticularBufProvider
{
	protected IBattleCompBasicCtx m_compBasic;

	public BattleCompParticularBufProvider4RiftReview(IBattleCompOwner _1, IList<ParticularBufInfo> _1, IList<ParticularBufInfo> _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compBasic = m_owner._0024nyC();
		return true;
	}

	public override List<IBufProvider> _0024obd(BattleActorChar _1)
	{
		int iD = m_compBasic._0024hzc().ID;
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfoByBattleSceneId = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfoByBattleSceneId(iD);
		if (configDataRiftReviewLevelInfoByBattleSceneId == null || configDataRiftReviewLevelInfoByBattleSceneId.AttackTeamBufGrids.Count == 0)
		{
			return base._0024obd(_1);
		}
		List<IBufProvider> list = base._0024obd(_1);
		Grid2D pos = _1._0024pbC();
		if (configDataRiftReviewLevelInfoByBattleSceneId.AttackTeamBufGrids.Exists((ConfActorPose confActorPose) => confActorPose.X == pos.X && confActorPose.Y == pos.Y))
		{
			int attackTeamBufId = configDataRiftReviewLevelInfoByBattleSceneId.AttackTeamBufId;
			ParticularBufInfo particularBufInfo = new ParticularBufInfo
			{
				CharId = _1._0024QeC(),
				BufSrcType = BufSrcType.RiftReview,
				BufId = attackTeamBufId,
				Pos = pos
			};
			if (list.Count == 0)
			{
				list = new List<IBufProvider>();
			}
			list.Add(new ParticularBufProvider(particularBufInfo));
		}
		return list;
	}
}
