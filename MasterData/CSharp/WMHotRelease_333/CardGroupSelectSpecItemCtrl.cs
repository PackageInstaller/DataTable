using UnityEngine;
using UnityEngine.UI;

public class CardGroupSelectSpecItemCtrl : HotBehaviour
{
	public Text Name1;

	public Text Name2;

	public Toggle Toggle;

	public GameObject SelectedGo;

	public GameObject LockedGo;

	private CallBackInt _onSelect;

	private int _skillId;

	public static CardGroupSelectSpecItemCtrl GetItem(Transform parent, ToggleGroup group)
	{
		CardGroupSelectSpecItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardGroupV2/CardGroupSelectSpecItem", -1, string.Empty).GetHotComponent<CardGroupSelectSpecItemCtrl>();
		hotComponent.Toggle.group = group;
		return hotComponent;
	}

	public void InitAndRefresh(int skillId, int level, bool locked, CallBackInt onSelect)
	{
		_skillId = skillId;
		_onSelect = onSelect;
		string name = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, skillId, level).skBase.Name;
		Name1.text = name;
		Name2.text = name;
		LockedGo.SetActive(locked);
		SelectedGo.SetActive(value: false);
		Toggle.onValueChanged.RemoveAllListeners();
		Toggle.isOn = false;
		Toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	public void OnToggleValueChanged(bool isOn)
	{
		if (isOn && _onSelect != null)
		{
			_onSelect(_skillId);
		}
		SelectedGo.SetActive(isOn);
	}
}
