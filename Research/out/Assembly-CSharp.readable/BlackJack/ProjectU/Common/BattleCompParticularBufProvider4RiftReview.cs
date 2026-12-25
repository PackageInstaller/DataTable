using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompParticularBufProvider4RiftReview : BattleCompParticularBufProvider
{
	protected IBattleCompBasicCtx m_compBasic;

	public BattleCompParticularBufProvider4RiftReview(IBattleCompOwner p1, IList<ParticularBufInfo> p2, IList<ParticularBufInfo> p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compBasic = m_owner._0024rDd();
		return true;
	}

	public override List<IBufProvider> _0024sGd(BattleActorChar p1)
	{
		int iD = m_compBasic._0024yeC().ID;
		ConfigDataRiftReviewLevelInfo configDataRiftReviewLevelInfoByBattleSceneId = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfoByBattleSceneId(iD);
		if (configDataRiftReviewLevelInfoByBattleSceneId == null || configDataRiftReviewLevelInfoByBattleSceneId.AttackTeamBufGrids.Count == 0)
		{
			return base._0024sGd(p1);
		}
		List<IBufProvider> list = base._0024sGd(p1);
		Grid2D pos = p1._0024GGC();
		if (configDataRiftReviewLevelInfoByBattleSceneId.AttackTeamBufGrids.Exists((ConfActorPose confActorPose) => confActorPose.X == pos.X && confActorPose.Y == pos.Y))
		{
			int attackTeamBufId = configDataRiftReviewLevelInfoByBattleSceneId.AttackTeamBufId;
			ParticularBufInfo p2 = new ParticularBufInfo
			{
				CharId = p1._0024IJC(),
				BufSrcType = BufSrcType.RiftReview,
				BufId = attackTeamBufId,
				Pos = pos
			};
			if (list.Count == 0)
			{
				list = new List<IBufProvider>();
			}
			list.Add(new ParticularBufProvider(p2));
		}
		return list;
	}
}
