using UnityEngine;
using UnityEngine.UI;

public class CardGroupTeamBtnCtrl : HotBehaviour
{
	public GameObject SelectIcon;

	public Button Btn;

	public Text TeamName;

	private int _teamId;

	private CallBackInt _onClickTeanBtn;

	public static CardGroupTeamBtnCtrl GetTeamBtn(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardGroupV2/TeamBtn.prefab", -1, string.Empty).GetHotComponent<CardGroupTeamBtnCtrl>();
	}

	public void Init(int id, CallBackInt onClickTeanBtn)
	{
		_teamId = id;
		TeamName.text = id.ToString("00");
		_onClickTeanBtn = onClickTeanBtn;
		Btn.onClick.AddListener(OnClickBtn);
	}

	private void OnClickBtn()
	{
		ShowSelectUI(isShow: true);
		if (_onClickTeanBtn != null)
		{
			_onClickTeanBtn(_teamId);
		}
	}

	public void ShowSelectUI(bool isShow)
	{
		SelectIcon.SetActive(isShow);
		TeamName.text = ((!isShow) ? ("<color=#908f8a>" + _teamId.ToString("00") + "</color>") : ("<color=#eae6dd>" + _teamId.ToString("00") + "</color>"));
	}
}
