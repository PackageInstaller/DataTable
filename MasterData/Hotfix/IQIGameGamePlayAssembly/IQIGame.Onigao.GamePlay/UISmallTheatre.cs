using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UISmallTheatre : UIInteractTaskWindow<int>
{
	protected class UIB_UISmallTheatre
	{
		public RectTransform content { get; protected set; }

		public GameObject dialogItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("content", out var value);
			content = value;
			__binding.TryGetVariableValue<GameObject>("dialogItem", out var value2);
			dialogItem = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISmallTheatre",
		layer = EUILayer.LowerNormal
	};

	private UIItemPool<UIN_SmallTheatreItem> _itemPool;

	private List<UniTask> _tempTasks = new List<UniTask>();

	private int _curDialogCid;

	private uint _delayTimer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISmallTheatre ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int CurrentDialogCid => _curDialogCid;

	protected override void BeforeInit()
	{
		ui = new UIB_UISmallTheatre();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_itemPool = InitPool<UIN_SmallTheatreItem>(ui.dialogItem);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data == null)
		{
			CloseLater().Forget();
			return;
		}
		UD_SmallTheatre uD_SmallTheatre = data as UD_SmallTheatre;
		Play(uD_SmallTheatre.cid, uD_SmallTheatre.dialogCid);
	}

	private async UniTaskVoid CloseLater()
	{
		await UniTask.DelayFrame(1);
		Close();
	}

	protected override void OnHide()
	{
		StopAll();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void Play(int cid, int startDialogCid)
	{
		StopAll();
		if (startDialogCid == 0)
		{
			startDialogCid = TableCenter.smallTheater.Get(cid).StartDialog;
		}
		PushDialog(startDialogCid).Forget();
	}

	private void StopAll()
	{
		foreach (UIN_SmallTheatreItem listItem in _itemPool.listItems)
		{
			listItem.Kill();
		}
		_itemPool.HideAll();
		if (_delayTimer != 0)
		{
			_delayTimer.StopTimer();
			_delayTimer = 0u;
		}
	}

	private async UniTask PushDialog(int dialogCid)
	{
		_curDialogCid = dialogCid;
		_tempTasks.Clear();
		CfgSmallTheaterDialog cfgSmallTheaterDialog = TableCenter.smallTheaterDialog.Get(dialogCid);
		UIN_SmallTheatreItem curItem = _itemPool.GetOne();
		curItem.Show(cfgSmallTheaterDialog);
		LayoutRebuilder.ForceRebuildLayoutImmediate(curItem.transform);
		ManagerCenter.Audio.PlayAudioById(990003);
		foreach (UIN_SmallTheatreItem listItem in _itemPool.listItems)
		{
			UniTask item = listItem.Roll(curItem.transform.rect.height + 20f);
			_tempTasks.Add(item);
		}
		try
		{
			await UniTask.WhenAll(_tempTasks);
		}
		catch (Exception ex)
		{
			if (!(ex is OperationCanceledException))
			{
				LogGame.LogException(ex);
			}
			return;
		}
		finally
		{
			_tempTasks.Clear();
		}
		CheckRemoveOutOfRange();
		try
		{
			await curItem.PlayShow();
		}
		catch (Exception ex2)
		{
			if (!(ex2 is OperationCanceledException))
			{
				LogGame.LogException(ex2);
			}
			return;
		}
		int time = ((cfgSmallTheaterDialog.TimeDelay == 0f) ? 2000 : cfgSmallTheaterDialog.TimeDelay.SecToMillisec());
		_delayTimer = ManagerCenter.Timer.StartOneTimer(time.MillisecToSec());
		try
		{
			await _delayTimer.AwaitTimer();
		}
		catch (Exception ex3)
		{
			if (!(ex3 is OperationCanceledException))
			{
				LogGame.LogException(ex3);
			}
			return;
		}
		_delayTimer = 0u;
		if (isActive)
		{
			if (cfgSmallTheaterDialog.NextDialog == 0)
			{
				CallTaskComplete(isOK: true, 0);
			}
			else
			{
				PushDialog(cfgSmallTheaterDialog.NextDialog).Forget();
			}
		}
	}

	private void CheckRemoveOutOfRange()
	{
		List<UIN_SmallTheatreItem> list = ListPool<UIN_SmallTheatreItem>.Get();
		foreach (UIN_SmallTheatreItem listItem in _itemPool.listItems)
		{
			if (listItem.OutOfRange(ui.content.rect))
			{
				list.Add(listItem);
			}
		}
		foreach (UIN_SmallTheatreItem item in list)
		{
			_itemPool.HideOne(item);
		}
		ListPool<UIN_SmallTheatreItem>.Put(list);
	}
}
