using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCFoodExchangeUI : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int cid = cfgExecution.Params.get_Item(0);
		if (_host == null)
		{
			LogGame.LogError("ExecMCFoodExchangeUI _host不能为null，该执行必须由实体直接触发。");
		}
		else
		{
			Display(cid, _host).Forget();
		}
	}

	private static async UniTaskVoid Display(int cid, TViewEntity host)
	{
		MainCityRegionCtrl region = Singleton<MainCityModule>.Instance.mainController.regionCtrl;
		MainCityGamepadCtrl gamepad = region.gamepadCtrl;
		UniTask sceneTask = UniTask.CompletedTask;
		bool sceneTaskAwaited = false;
		bool success = false;
		gamepad.LockInteract(GamepadLockReason.ShowFoodExchange);
		try
		{
			_ = 2;
			try
			{
				UniTask<bool> uniTask = ManagerCenter.UI.ShowWindowAsync<UIEntityFoodExchange>(UD_EntityFoodExchange.Create(cid));
				if (host != null)
				{
					sceneTask = region.DisplayCameraLookAtEntity(host, hideDefaultUI: true);
				}
				else
				{
					LogGame.LogError("兑换食物buff的执行不由实体触发？");
				}
				if (!(await uniTask))
				{
					LogGame.LogError("兑换食物UI打开失败。");
					goto end_IL_0083;
				}
				UIEntityFoodExchange ui = ManagerCenter.UI.GetInteractTaskUI<UIEntityFoodExchange>();
				sceneTaskAwaited = true;
				await sceneTask;
				if (!region.isValid || ui == null || !ui.isActive || ui != ManagerCenter.UI.GetInteractTaskUI<UIEntityFoodExchange>())
				{
					goto end_IL_0083;
				}
				success = (await ui.AwaitOperation()).type == IQIGame.Onigao.Game.UIInteractResultType.Success;
				goto end_IL_006c;
				end_IL_0083:;
			}
			catch (OperationCanceledException)
			{
				goto end_IL_006c;
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
				goto end_IL_006c;
			}
			return;
			end_IL_006c:;
		}
		finally
		{
			if (!sceneTaskAwaited)
			{
				sceneTask.SuppressCancellationThrow().Forget(LogGame.LogException);
			}
			try
			{
				if (region.isValid)
				{
					await region.StopLookAtEntity();
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception e2)
			{
				LogGame.LogException(e2);
			}
			finally
			{
				gamepad.UnLockInteract(GamepadLockReason.ShowFoodExchange);
			}
		}
		if (success && region.isValid)
		{
			NoticeModule.ShowNoticeNoCall(20132);
		}
	}

	protected override void OnPoolReset()
	{
	}
}
