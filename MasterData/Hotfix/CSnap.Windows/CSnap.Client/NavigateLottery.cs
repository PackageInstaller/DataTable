using CSnap.Core;
using Model;
using cfg.client;

namespace CSnap.Client;

public class NavigateLottery : NavigateScreen
{
	public override bool DoNavigate(int navId)
	{
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(navId);
		if (navigate != null)
		{
			return DoNavigate(navigate);
		}
		return false;
	}

	public override bool DoCustomNavigate(string param1, string param2)
	{
		if (!int.TryParse(param1, out var _))
		{
			return false;
		}
		return DoCustomNavigate(int.Parse(param1), 0);
	}

	public override bool DoCustomNavigate(int param1, int param2)
	{
		if (!ModelFacade4Lobby.GetModel<ModelLottery>().CheckLotteryIsOpen(param1))
		{
			return false;
		}
		string text = "LotteryMainWindowController";
		int num = param1;
		if (num > 2)
		{
			text = "LotteryWindowController";
			num -= 3;
		}
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(text))
		{
			Signals.Get<LotteryRefreshTab>().Dispatch(num);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(text, new LotteryMainParameterData(num));
		}
		return true;
	}

	public override bool DoNavigate(Navigate tbNavigate)
	{
		if (!ModelFacade4Lobby.GetModel<ModelLottery>().CheckLotteryIsOpen(tbNavigate.IParam1))
		{
			return false;
		}
		string text = "LotteryMainWindowController";
		int num = tbNavigate.IParam1;
		if (num > 2)
		{
			text = "LotteryWindowController";
			num -= 3;
		}
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(text))
		{
			Signals.Get<LotteryRefreshTab>().Dispatch(num);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen(text, new LotteryMainParameterData(num));
		}
		return true;
	}
}
