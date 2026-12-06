using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_AbyssAreaRank : UIController<AbyssAreaRankModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		AbyssAreaModel model = Singleton<DataModelManager>.Get().GetModel<AbyssAreaModel>();
		if (model.GameData_AbyssStage != null)
		{
			Model.SetAreaId(model.GameData_AbyssStage.ID);
			Model.SetRankType(0);
			FlushData_RefreshRankList();
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssAreaRank_RefreshTitle>()?.Invoke(model.GameData_AbyssStage);
		}
	}

	public void RP_SwitchPage(int type)
	{
		Model.SetRankType(type);
		FlushData_RefreshRankList();
	}

	private void FlushData_RefreshRankList()
	{
		Model.UpdateList(() =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssAreaRank_RefreshList>()?.Invoke(Model.AbyssPlayerInfoList);
		});
	}
}
