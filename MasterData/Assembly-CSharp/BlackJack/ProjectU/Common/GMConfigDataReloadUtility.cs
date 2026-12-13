using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Common;

public static class GMConfigDataReloadUtility
{
	private static bool _0024FXA;

	public static void _0024ZNb(Action _1)
	{
		if (!_0024aob(_1: false))
		{
			return;
		}
		MessageBox.Show("确定要重新加载全部策划配置？\n请停留在营地主界面，重载期间不要切换界面。", () =>
		{
			if (_0024aob(_1: true))
			{
				_0024bob(_1);
			}
		}, null);
	}

	private static bool _0024aob(bool _1)
	{
		TipWindowUITask.ShowTipWindow("非Editor环境不支持该操作");
		return false;
	}

	private static bool _0024Aob(bool _1)
	{
		if (UIUtility.CheckUILayerIsTop("WorldMapUI"))
		{
			return true;
		}
		if (_1)
		{
			return UIUtility.CheckUILayerIsTop("MessageBoxUILayer");
		}
		return false;
	}

	private static void _0024bob(Action _1)
	{
		if (!(GameManager.Instance is ProjectUGameManager projectUGameManager))
		{
			TipWindowUITask.ShowTipWindow("当前GameManager不支持重新加载配置");
			return;
		}
		_0024FXA = true;
		TipWindowUITask.ShowTipWindow("开始生成配置资源");
		if (!_0024Bob())
		{
			_0024FXA = false;
			TipWindowUITask.ShowTipWindow("配置资源生成失败，请查看日志");
			return;
		}
		bool callbackCalled = false;
		if (!projectUGameManager.ReloadConfigDataForGM((bool flag) =>
		{
			callbackCalled = true;
			_0024FXA = false;
			TipWindowUITask.ShowTipWindow(flag ? "配置重新加载成功" : "配置重新加载失败，请查看日志");
			if (flag && _1 != null)
			{
				_1();
			}
		}, out var _2))
		{
			_0024FXA = false;
			TipWindowUITask.ShowTipWindow("配置重新加载启动失败，请查看日志");
		}
		else if (!callbackCalled)
		{
			TipWindowUITask.ShowTipWindow($"开始重新加载配置，共{_2}个初始化资源");
		}
	}

	private static bool _0024Bob()
	{
		Debug.LogWarning("ConfigDataBuilder.GenerateConfigDataAsset() is only available in Unity Editor.");
		return false;
	}
}
