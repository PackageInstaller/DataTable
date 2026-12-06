using System.Collections.Generic;
using UnityEngine.UI;

public class BlacklistDialogCtrl : WMBaseDialog
{
	public Text PlayerName;

	private string _uid;

	private string _areaId;

	private CallBackVoid _onClick;

	public static BlacklistDialogCtrl GetDialog()
	{
		return LogicUtils.AddChild<BlacklistDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/PersonalInfo/BlacklistDialog.prefab", -1, string.Empty);
	}

	public void Init(string playerName, string uid, string areaId, CallBackVoid onClick)
	{
		_onClick = onClick;
		_uid = uid;
		_areaId = areaId;
		PlayerName.text = string.Format(HotBehaviour.LANG("815"), playerName);
	}

	public void OnClickNo()
	{
		HideDialog();
	}

	public void OnClickYes()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("friendUid", (object)_uid);
		dictionary.set_Item("friendAeraId", (object)_areaId);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_block_friend", dictionary, (object rst) =>
		{
			HideDialog();
			if (_onClick != null)
			{
				_onClick();
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}
}
