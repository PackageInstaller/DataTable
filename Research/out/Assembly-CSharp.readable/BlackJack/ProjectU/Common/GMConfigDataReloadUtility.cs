using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Common;

public static class GMConfigDataReloadUtility
{
	private static bool _0024byA;

	public static void _0024FOb(Action p1)
	{
		if (!_0024gOb(p1: false))
		{
			return;
		}
		MessageBox.Show("确定要重新加载全部策划配置？\n请停留在营地主界面，重载期间不要切换界面。", () =>
		{
			if (_0024gOb(p1: true))
			{
				_0024hOb(p1);
			}
		}, null);
	}

	private static bool _0024gOb(bool p1)
	{
		TipWindowUITask.ShowTipWindow("非Editor环境不支持该操作");
		return false;
	}

	private static bool _0024GOb(bool p1)
	{
		if (UIUtility.CheckUILayerIsTop("WorldMapUI"))
		{
			return true;
		}
		if (p1)
		{
			return UIUtility.CheckUILayerIsTop("MessageBoxUILayer");
		}
		return false;
	}

	private static void _0024hOb(Action p1)
	{
		if (!(GameManager.Instance is ProjectUGameManager projectUGameManager))
		{
			TipWindowUITask.ShowTipWindow("当前GameManager不支持重新加载配置");
			return;
		}
		_0024byA = true;
		TipWindowUITask.ShowTipWindow("开始生成配置资源");
		if (!_0024HOb())
		{
			_0024byA = false;
			TipWindowUITask.ShowTipWindow("配置资源生成失败，请查看日志");
			return;
		}
		bool callbackCalled = false;
		if (!projectUGameManager.ReloadConfigDataForGM((bool flag) =>
		{
			callbackCalled = true;
			_0024byA = false;
			TipWindowUITask.ShowTipWindow(flag ? "配置重新加载成功" : "配置重新加载失败，请查看日志");
			if (flag && p1 != null)
			{
				p1();
			}
		}, out var p2))
		{
			_0024byA = false;
			TipWindowUITask.ShowTipWindow("配置重新加载启动失败，请查看日志");
		}
		else if (!callbackCalled)
		{
			TipWindowUITask.ShowTipWindow($"开始重新加载配置，共{p2}个初始化资源");
		}
	}

	private static bool _0024HOb()
	{
		Debug.LogWarning("ConfigDataBuilder.GenerateConfigDataAsset() is only available in Unity Editor.");
		return false;
	}
}
