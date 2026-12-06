using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupSelectSkillItemCtrl : HotBehaviour
{
	public GameObject SelectedGo;

	public RawImage SkillIcon;

	public Text SkillLevel;

	public Toggle Toggle;

	private SkillInfo _skillInfo;

	private SkillMode _skillMode;

	private CallBackLst _onSelectSkill;

	public static CardGroupSelectSkillItemCtrl GetItem(Transform parent, ToggleGroup group)
	{
		CardGroupSelectSkillItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardGroupV2/CardGroupSelectSkillItem", -1, string.Empty).GetHotComponent<CardGroupSelectSkillItemCtrl>();
		hotComponent.Toggle.group = group;
		return hotComponent;
	}

	public void InitAndRefresh(SkillMode skillMode, int skillId, int skillLv, CallBackLst onSelectSkill)
	{
		_skillInfo = SkillInfoManager.inst.GetSkillInfo(skillMode, skillId, skillLv);
		_skillMode = skillMode;
		_onSelectSkill = onSelectSkill;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (skillMode == SkillMode.Command)
		{
			SkillLevel.text = HotBehaviour.LANG("1648");
		}
		else
		{
			SkillLevel.text = dicCardSkillLevelName.get_Item(skillLv).get_Item("new_name");
		}
		if (!string.IsNullOrEmpty(_skillInfo.skBase.sIcon))
		{
			WMResourcesHelper.LoadTextureToRawImage(SkillIcon, "Textures/SkillIcons/" + _skillInfo.skBase.sIcon, (Texture tex) =>
			{
				SkillIcon.SetNativeSize();
			});
		}
		SelectedGo.SetActive(value: false);
		Toggle.onValueChanged.RemoveAllListeners();
		Toggle.isOn = false;
		Toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	public void OnToggleValueChanged(bool isOn)
	{
		if (isOn && _onSelectSkill != null)
		{
			_onSelectSkill(new List<object> { _skillInfo, _skillMode });
		}
		SelectedGo.SetActive(isOn);
	}
}
