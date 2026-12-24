namespace VGame.Function
{
	[FriendOf(typeof(GloryMemoryComponent))]
	public class GloryMemoryComponentAwakeSystem : AwakeSystem<GloryMemoryComponent>
	{
		protected override void Awake(GloryMemoryComponent self)
		{
			self.TeamBriefList = new List<GloryMemoryTeamBriefData>();
			self.TeamDetailDict = new Dictionary<int, GloryMemoryTeamDetailData>();
			self.BackgroundStoryDict = new Dictionary<int, List<GloryMemoryChapterProgressData>>();
			self.UnsaveTeamIdList = new List<int>();
		}
	}
}
