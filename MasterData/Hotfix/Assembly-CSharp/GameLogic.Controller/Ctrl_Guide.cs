using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_Guide : UIController<GuideModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		FlushData_RefreshPage();
	}

	public void RP_PrePage()
	{
		Model.SwitchToPrePage();
		FlushData_RefreshPage();
	}

	public void RP_NextPage()
	{
		Model.SwitchToNextPage();
		FlushData_RefreshPage();
	}

	private void FlushData_RefreshPage()
	{
		GameData_Guide guideData = Model.GetGuideData();
		if (guideData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Guide_RefreshPage>()?.Invoke(guideData.title, guideData.pic, guideData.context, guideData.video, Model.Page, Model.Total);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Guide_RefreshPage>()?.Invoke(string.Empty, string.Empty, string.Empty, string.Empty, Model.Page, Model.Total);
		}
	}
}
