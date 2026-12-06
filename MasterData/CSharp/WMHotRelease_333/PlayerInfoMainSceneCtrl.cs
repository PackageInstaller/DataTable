using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoMainSceneCtrl : HotBehaviour
{
	public Text Lv;

	public Text Name;

	public Text Id;

	private void OnEnable()
	{
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnNickNameChanged += RefreshNickName;
			playerDataContainer.OnLevelChanged += ReLevel;
		}
	}

	private void OnDisable()
	{
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnNickNameChanged -= RefreshNickName;
			playerDataContainer.OnLevelChanged -= ReLevel;
		}
	}

	public static PlayerInfoMainSceneCtrl Show(Transform parent)
	{
		PlayerInfoMainSceneCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/PlayerInfoMainScene.prefab", -1, string.Empty).GetHotComponent<PlayerInfoMainSceneCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init()
	{
		PlayerModel model = LocalPlayer.inst.model;
		Id.text = model.userID;
		RefreshNickName(model.nickname);
		ReLevel(model);
	}

	private void RefreshNickName(string nickName)
	{
		Name.text = nickName;
	}

	public void ReLevel(PlayerModel player)
	{
		Lv.text = player.level.ToString("00");
	}

	public void OnClickNameCard()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.PersonalInfo, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			PersonalInfoSceneCtrl.Show(isShowOther: false, string.Empty, string.Empty);
		}
	}
}
