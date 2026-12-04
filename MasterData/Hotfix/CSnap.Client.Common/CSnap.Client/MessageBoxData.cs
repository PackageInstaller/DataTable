using System;
using System.Collections.Generic;

namespace CSnap.Client;

public class MessageBoxData
{
	public int type;

	public string title;

	public string message;

	public Action confirmCallBack;

	public Action cancelCallBack;

	public Action closeCallBack;

	public int confirmTxt;

	public List<RewardData> rewardList;

	public string toggleKey;

	public string toggleTip;

	public Action<bool> toggleCallback;

	public MessageBoxData()
	{
	}

	public MessageBoxData(int _type, string _title, string _message, Action _confirmCallBack = null, Action _cancelCallBack = null, Action _closeCallBack = null, string _toggleTip = "", Action<bool> _toggleCallback = null, int _confirmTxt = 0, List<RewardData> _rewardList = null)
	{
		type = _type;
		title = _title;
		message = _message;
		confirmCallBack = _confirmCallBack;
		cancelCallBack = _cancelCallBack;
		closeCallBack = _closeCallBack;
		toggleTip = _toggleTip;
		toggleCallback = _toggleCallback;
		confirmTxt = _confirmTxt;
		rewardList = _rewardList;
	}

	public MessageBoxData(int _type, int _title, int _message, Action _confirmCallBack = null, Action _cancelCallBack = null, Action _closeCallBack = null, int _toggleTip = 0, Action<bool> _toggleCallback = null, int _confirmTxt = 0, List<RewardData> _rewardList = null)
	{
		type = _type;
		LocalizationManager.Instance.TryGetLanguage((ulong)_title, out title);
		LocalizationManager.Instance.TryGetLanguage((ulong)_message, out message);
		confirmCallBack = _confirmCallBack;
		cancelCallBack = _cancelCallBack;
		closeCallBack = _closeCallBack;
		if (_toggleTip == 0)
		{
			_toggleTip = 105;
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)_toggleTip, out toggleTip);
		toggleCallback = _toggleCallback;
		confirmTxt = _confirmTxt;
		rewardList = _rewardList;
	}
}
