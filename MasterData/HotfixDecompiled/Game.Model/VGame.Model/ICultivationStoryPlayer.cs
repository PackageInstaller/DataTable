namespace VGame.Model
{
	public interface ICultivationStoryPlayer
	{
		CultivationStoryComponent Owner { get; set; }

		void Init();

		ETTask<ECultivationStoryEndType> Play(ICultivationLogicStoryData logicData, ECultivationStorySourceType sourceType, EStoryDisposeMode disposeMode);

		ETTask<ECultivationStoryEndType> Play(List<ICultivationLogicStoryData> logicList, ECultivationStorySourceType sourceType, EStoryDisposeMode disposeMode);

		void Stop();
	}
}
