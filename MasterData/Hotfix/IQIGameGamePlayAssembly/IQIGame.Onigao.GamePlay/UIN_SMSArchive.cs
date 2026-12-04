using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSArchive : UIBaseNode
{
	protected class UIB_UIN_SMSArchive
	{
		public ExButtonBack button_Close { get; protected set; }

		public ExButtonBack button_Cancel { get; protected set; }

		public ExButton button_Look { get; protected set; }

		public ExLoopVerticalScrollRect loopScollArea { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<ExButtonBack>("button_Cancel", out var value2);
			button_Cancel = value2;
			__binding.TryGetVariableValue<ExButton>("button_Look", out var value3);
			button_Look = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScollArea", out var value4);
			loopScollArea = value4;
		}
	}

	private List<int> _smsArchiveList;

	private LoopScrollAdapter<UIN_SMSArchiveItem> _archiveScrollAdapter;

	private int _currentSelectIndex;

	private int _currentWatchingSmsId;

	protected UIB_UIN_SMSArchive ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSArchive();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_archiveScrollAdapter = InitLoopScroll<UIN_SMSArchiveItem>(ui.loopScollArea, OnArchiveItemChanged);
		_archiveScrollAdapter.InitSelector(UnitSelectType.ByExToggle, OnArchiveItemSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnClickClose);
		ui.button_Cancel.onClick.AddListener(OnClickClose);
		ui.button_Look.onClick.AddListener(OnClickLook);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnArchiveItemChanged(UIN_SMSArchiveItem item, int index)
	{
		int num = _smsArchiveList.get_Item(index);
		item.SetData(num, num == _currentWatchingSmsId);
	}

	private void OnArchiveItemSelected(int index, UIN_SMSArchiveItem item, bool isOn)
	{
		if (isOn)
		{
			_currentSelectIndex = index;
		}
	}

	public void SetData(int npcId, int currentWatchingSmsId)
	{
		_smsArchiveList = Singleton<SMSModule>.Instance.GetFinishedSmsList(npcId);
		_currentWatchingSmsId = currentWatchingSmsId;
		_currentSelectIndex = 0;
		ui.button_Look.SetActive(_smsArchiveList.Count > 0);
		Show();
		_archiveScrollAdapter.RefillCells(_smsArchiveList.Count);
	}

	public void OnClickClose()
	{
		Hide();
	}

	private void OnClickLook()
	{
		if (_smsArchiveList != null && _currentSelectIndex >= 0 && _currentSelectIndex < _smsArchiveList.Count)
		{
			MsgDispatcher.Broadcast(MsgEventType.SmsStartSpecial, _smsArchiveList.get_Item(_currentSelectIndex));
			Hide();
		}
	}
}
