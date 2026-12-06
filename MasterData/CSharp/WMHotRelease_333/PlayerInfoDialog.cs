using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoDialog : WMBaseDialog
{
	public RawImage BG;

	public Text UID;

	public Text Lv;

	public Text NickName;

	public static PlayerInfoDialog GetDialog()
	{
		PlayerInfoDialog playerInfoDialog = LogicUtils.AddChild<PlayerInfoDialog>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/PlayerInfo/PlayerInfoDialog.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(playerInfoDialog.transform);
		return playerInfoDialog;
	}

	public void ShowInfo()
	{
		PlayerModel model = LocalPlayer.inst.model;
		UID.text = model.userID;
		Lv.text = model.level.ToString();
		RefreshNickName(model.nickname);
		RpcClient.inst.RpcWait("main.logic_player_information.on_enter", null, (object rst) =>
		{
		}, (string err) =>
		{
			Debug.LogError(err);
		});
	}

	public void ClickChangeName()
	{
	}

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnNickNameChanged += RefreshNickName;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnNickNameChanged -= RefreshNickName;
	}

	private void RefreshNickName(string nickName)
	{
		NickName.text = nickName;
	}
}
