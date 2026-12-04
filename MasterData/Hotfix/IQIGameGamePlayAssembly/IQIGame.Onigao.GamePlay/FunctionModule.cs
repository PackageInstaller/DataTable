using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class FunctionModule : Singleton<FunctionModule>
{
	private List<int> showQueue = new List<int>(8);

	private float _frameReductionTimer;

	private bool _isUIFunctionOnLoading;

	private Action _onCallWhenUIClose;

	private FunctionModule()
	{
		_onCallWhenUIClose = OnCallWhenUIClose;
	}

	public void InitModule()
	{
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
	}

	public void ClearModule()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		showQueue.Clear();
		_isUIFunctionOnLoading = false;
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		_frameReductionTimer += unscaledDeltaTime;
		if (!(_frameReductionTimer < 1f))
		{
			_frameReductionTimer = 0f;
			if (CanShow())
			{
				CheckShowUI();
			}
		}
	}

	public void TryShowFunctionOn(int functionTypeCid)
	{
		CfgFunctionType cfgFunctionType = TableCenter.functionType.Get(functionTypeCid);
		if (cfgFunctionType != null && cfgFunctionType.IsShow)
		{
			showQueue.Add(functionTypeCid);
			showQueue.Sort();
			CheckShowUI();
		}
	}

	private void CheckShowUI()
	{
		if (CanShow())
		{
			PopupUI().Forget();
		}
	}

	private bool CanShow()
	{
		if (showQueue.Count > 0 && !_isUIFunctionOnLoading && !ManagerCenter.UI.IsWindowShowing<UIFunctionOn>() && Singleton<GameplayAreaManager>.Instance.isSceneReady)
		{
			return !ManagerCenter.UI.IsAnyWindowAboveLayer(EUILayer.Main);
		}
		return false;
	}

	private async UniTaskVoid PopupUI()
	{
		int functionCid = showQueue.get_Item(0);
		_isUIFunctionOnLoading = true;
		try
		{
			if (await ManagerCenter.UI.ShowWindowAsync<UIFunctionOn>(UD_FunctionOn.Create(functionCid, _onCallWhenUIClose)))
			{
				showQueue.Remove(functionCid);
			}
		}
		finally
		{
			_isUIFunctionOnLoading = false;
		}
	}

	private void OnCallWhenUIClose()
	{
		CheckShowUI();
	}

	public bool CheckIsOpenAndTip(int functionCid)
	{
		bool flag = CheckIsOpen(functionCid);
		if (!flag)
		{
			NoticeModule.ShowNoticeNoCall(p1: TableCenter.functionType.Get(functionCid).LockNotice, cfgNoticeId: NoticeConstant.ID_CommonFloat);
		}
		return flag;
	}

	public bool CheckIsOpen(int functionCid)
	{
		if (functionCid == 0)
		{
			return true;
		}
		CfgFunctionType cfgFunctionType = TableCenter.functionType.Get(functionCid);
		if (cfgFunctionType == null)
		{
			return false;
		}
		List<int> list = GameDataCenter.PlayerData?.functionTypes;
		if (list == null || !list.Contains(functionCid) || (cfgFunctionType.PreFunctionType > 0 && !list.Contains(cfgFunctionType.PreFunctionType)))
		{
			return false;
		}
		return true;
	}
}
