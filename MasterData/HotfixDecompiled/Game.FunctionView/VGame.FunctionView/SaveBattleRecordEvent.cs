namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SaveBattleRecordEvent : AEvent<Evt_SaveBattleRecord>
	{
		protected override void Run(Scene scene, Evt_SaveBattleRecord evt)
		{
			try
			{
				switch (0)
				{
				}
				RecordSafeSaveSystem.TrySave((Scene)(((Entity)(scene)).ClientScene()), (evt));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((string)("保存录像失败"));
				Log.Error((Exception)(ex));
			}
		}
	}
}
