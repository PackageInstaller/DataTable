namespace VGame.Function
{
	[FriendOf(typeof(DataAnalysisComponent))]
	public class DataAnalysisComponentAwakeSystem : AwakeSystem<DataAnalysisComponent>
	{
		protected override void Awake(DataAnalysisComponent self)
		{
			((DataAnalysisComponent)(self)).OpenPanelTime = (0);
			((DataAnalysisComponent)(self)).OpenPanelDic = (Dictionary<string, int>)(new Dictionary<string, int>
			{
				{
					"ReflectionCardBagSelectPanel",
					0
				},
				{
					"CharacterUnlockPanel",
					ExprUtility.Multiply((-1691519837), (0))
				},
				{
					"BagPanel",
					0
				},
				{
					"AchievementPanel",
					0
				},
				{
					"AssistCardPanel",
					ExprUtility.Multiply((-1691519837), (0))
				},
				{
					"AssistCardDetailPanel",
					0
				},
				{
					"MatchRecordPanel",
					0
				},
				{
					"DormPanel",
					ExprUtility.Multiply((-1691519837), (0))
				}
			});
			((DataAnalysisComponent)(self)).OriginToPanel = (Dictionary<string, Dictionary<string, int>>)(new Dictionary<string, Dictionary<string, int>>
			{
				{
					"CharacterDetailsPanel",
					new Dictionary<string, int>()
				},
				{
					"Pnl_StyleDetail",
					new Dictionary<string, int>()
				},
				{
					"UnLockCharacterTip",
					new Dictionary<string, int>()
				}
			});
			((DataAnalysisComponent)(self)).PanelTimeDic = (Dictionary<string, long>)(new Dictionary<string, long>
			{
				{
					"CharacterDetailsPanel",
					0
				},
				{
					"CharacterUnlockPanel",
					ExprUtility.Multiply((-1691519837), (0))
				},
				{
					"BattlePreparePanel",
					ExprUtility.Multiply((-1691519837), (0))
				},
				{
					"DormPanel",
					ExprUtility.Multiply((-1691519837), (0))
				}
			});
		}
	}
}
