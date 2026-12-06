using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReportPlayerNicknameDialogCtrl : WMBaseDialog
{
	public RawImage Mask;

	public Text PlayerNameText;

	public Text ReportTimesInfoText;

	private bool _inited;

	private long _lastReportTime;

	private int _cdSeconds;

	private int _todayReportTimes;

	private int _reportLimitTimes;

	private PlayerModel _playerModel;

	public static ReportPlayerNicknameDialogCtrl GetDialog()
	{
		return LogicUtils.AddChild<ReportPlayerNicknameDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/PersonalInfo/ReportPlayerNicknameDialog", -1, string.Empty);
	}

	public void Show(PlayerModel playerModel)
	{
		_playerModel = playerModel;
		EffectUtils.ShowBlurEffect(gameObject, Mask, () =>
		{
			PlayerNameText.text = playerModel.nickname;
			RpcClient.inst.RpcWait("main.logic_player_information.get_report_information", null, (object rst) =>
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				_lastReportTime = long.Parse(dictionary.get_Item("lastTime").ToString());
				_cdSeconds = int.Parse(dictionary.get_Item("cd").ToString());
				_todayReportTimes = int.Parse(dictionary.get_Item("times").ToString());
				_reportLimitTimes = int.Parse(dictionary.get_Item("limitTimes").ToString());
				ReportTimesInfoText.text = "<color=#EA6D08>" + (_reportLimitTimes - _todayReportTimes) + "</color>/" + _reportLimitTimes;
				_inited = true;
			}, (string err) =>
			{
				Debug.LogError("ReportPlayerNicknameDialogCtrl.Show error: " + err);
				AlertManager.ShowMini(err);
			});
		});
	}

	private void OnClickCancel()
	{
		HideDialog();
	}

	private void OnClickConfirm()
	{
		if (!_inited)
		{
			return;
		}
		if (_todayReportTimes >= _reportLimitTimes)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1736"));
			return;
		}
		if (_lastReportTime + _cdSeconds > RpcClient.inst.ServerTime)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1737"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("beReportedUid", (object)_playerModel.userID);
		dictionary.set_Item("beReportedName", (object)_playerModel.nickname);
		RpcClient.inst.RpcWait("main.logic_player_information.reportPlayer", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1738"));
			HideDialog();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}
}
