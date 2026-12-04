using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;

namespace IQIGame.Onigao.GamePlay;

public class NetTipController : Singleton<NetTipController>
{
	private bool logicSessionIsDisconnected;

	private bool logicSessionIsClosed;

	private NetTipController()
	{
	}

	public void UpdateStatus(NetTipStatus updateReason)
	{
		NetSession session = Singleton<NetManager>.Instance.GetSession("Game");
		NetSession session2 = Singleton<NetManager>.Instance.GetSession("Logic");
		switch (updateReason)
		{
		case NetTipStatus.GameSessionClosed:
		{
			UD_NetTip uD_NetTip4 = UD_NetTip.NewFromPool();
			uD_NetTip4.content = TableCenter.text.Get(1000002).Text;
			uD_NetTip4.cancelAction = ConfirmGameSessionClosed;
			ManagerCenter.UI.ShowWindowSync<UINetTip>(uD_NetTip4);
			break;
		}
		case NetTipStatus.GameSessionDisconnected:
		{
			UD_NetTip uD_NetTip2 = UD_NetTip.NewFromPool();
			uD_NetTip2.content = TableCenter.text.Get(1000002).Text;
			uD_NetTip2.cancelAction = ConfirmGameSessionClosed;
			uD_NetTip2.connectAction = UserClickGameReconnect;
			ManagerCenter.UI.ShowWindowSync<UINetTip>(uD_NetTip2);
			break;
		}
		case NetTipStatus.GameSessionReconnectSuccess:
		{
			bool flag = logicSessionIsDisconnected;
			bool flag2 = logicSessionIsClosed;
			logicSessionIsDisconnected = false;
			logicSessionIsClosed = false;
			if (session2 == null)
			{
				break;
			}
			if (session2.closed)
			{
				if (flag2)
				{
					ConfirmLogicSessionClosed();
				}
			}
			else if (!session2.IsAvailable && flag)
			{
				UserClickLogicReconnect();
			}
			break;
		}
		case NetTipStatus.LogicSessionClosed:
			if (session != null)
			{
				logicSessionIsClosed = true;
				if (session.IsAvailable)
				{
					UD_NetTip uD_NetTip3 = UD_NetTip.NewFromPool();
					uD_NetTip3.content = TableCenter.text.Get(1000003).Text;
					uD_NetTip3.cancelAction = ConfirmLogicSessionClosed;
					ManagerCenter.UI.ShowWindowSync<UINetTip>(uD_NetTip3);
				}
			}
			break;
		case NetTipStatus.LogicSessionDisconnected:
			if (session != null)
			{
				logicSessionIsDisconnected = true;
				if (session.IsAvailable)
				{
					UD_NetTip uD_NetTip = UD_NetTip.NewFromPool();
					uD_NetTip.content = TableCenter.text.Get(1000003).Text;
					uD_NetTip.cancelAction = ConfirmLogicSessionClosed;
					uD_NetTip.connectAction = UserClickLogicReconnect;
					ManagerCenter.UI.ShowWindowSync<UINetTip>(uD_NetTip);
				}
			}
			break;
		case NetTipStatus.LogicSessionReconnectSuccess:
			logicSessionIsDisconnected = false;
			logicSessionIsClosed = false;
			break;
		}
	}

	private void ConfirmGameSessionClosed()
	{
		Singleton<NetManager>.Instance.DestroySession("Game");
		Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
	}

	private void UserClickGameReconnect()
	{
		UserClickGameReconnectAync().Forget();
	}

	private async UniTaskVoid UserClickGameReconnectAync()
	{
		NetSession session = Singleton<NetManager>.Instance.GetSession("Game");
		if (session == null)
		{
			LogGame.LogError("error net status UserClickGameReconnect");
			Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
		}
		else
		{
			await session.ReconnectManually((bool isClosed) =>
			{
				UpdateStatus((!isClosed) ? NetTipStatus.GameSessionDisconnected : NetTipStatus.GameSessionClosed);
			});
		}
	}

	private void ConfirmLogicSessionClosed()
	{
		logicSessionIsClosed = false;
		logicSessionIsDisconnected = false;
		Singleton<NetManager>.Instance.DestroySession("Logic");
		if (!Singleton<CreateRoleModule>.Instance.IsCompleteCreateRole() && !Singleton<CreateRoleModule>.Instance.IsJumpCreateRole())
		{
			Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
		}
		else
		{
			ReturnToMainCityAfterPatchAsync().Forget();
		}
	}

	private async UniTask ReturnToMainCityAfterPatchAsync()
	{
		await HotUpdateEntry.StartPatchWithUI(2);
		if (!PatchLogicUtility.IsQuitting && !PatchLogicUtility.RequiresRestart && !Singleton<GameplayAreaManager>.Instance.isOutOfGame)
		{
			await Singleton<GameplayAreaManager>.Instance.SwitchToMainCityDefaultRegion();
		}
	}

	private void UserClickLogicReconnect()
	{
		UserClickLogicReconnectAsync().Forget();
	}

	private async UniTaskVoid UserClickLogicReconnectAsync()
	{
		logicSessionIsClosed = false;
		logicSessionIsDisconnected = false;
		NetSession session = Singleton<NetManager>.Instance.GetSession("Logic");
		if (session == null)
		{
			LogGame.LogError("error net status UserClickLogicReconnect");
			return;
		}
		await session.ReconnectManually((bool isClosed) =>
		{
			UpdateStatus(isClosed ? NetTipStatus.LogicSessionClosed : NetTipStatus.LogicSessionDisconnected);
		});
	}

	public void Clear()
	{
		logicSessionIsDisconnected = false;
		logicSessionIsClosed = false;
		ManagerCenter.UI.CloseWindow<UINetTip>();
	}
}
