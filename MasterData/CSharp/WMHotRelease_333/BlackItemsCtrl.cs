using UnityEngine;
using UnityEngine.UI;

public class BlackItemsCtrl : HotBehaviour
{
	public Text Id;

	public Text Nickname;

	public Text Lv;

	public GameObject Check;

	public GameObject White;

	public RawImage PlayerFace;

	public Text LoginTime;

	public Toggle ToggleCheck;

	private string _areaId;

	private string _uid;

	public static BlackItemsCtrl GetFriendsItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FriendsScene/BlackInfoItem.prefab", -1, string.Empty).GetHotComponent<BlackItemsCtrl>();
	}

	public void InitShow(string uid, string nickName, string level, bool isCheck, string areaId)
	{
		_uid = uid;
		_areaId = areaId;
		Id.text = "UID : " + uid;
		Nickname.text = "| " + nickName;
		Lv.text = "LV" + level;
		Check.SetActive(isCheck);
		White.SetActive(!isCheck);
		ToggleCheck.onValueChanged.RemoveAllListeners();
		ToggleCheck.onValueChanged.AddListener(OnClickCheck);
	}

	public void OnClickCheck(bool isChange)
	{
		PersonalInfoSceneCtrl.Show(isShowOther: true, _uid, _areaId);
	}
}
