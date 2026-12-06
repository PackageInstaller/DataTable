using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSkillItemCtrl : HotBehaviour
{
	public delegate void CallBackSkill(SkillInfo skillInfo, SkillMode skillMode, int index);

	public GameObject Choose;

	public RawImage SkillIcon;

	public Text SkillName;

	public Text SkillLevel;

	public Text ThisSkillType;

	public Toggle CardSkillToggle;

	private SkillInfo _skillInfo;

	private SkillMode _skillMode;

	private int _index;

	private CallBackSkill _callBackSkill;

	private CallbackVoid _closeSkillInfo;

	public static CardSkillItemCtrl Show(GameObject parent, SkillMode skillMode, int skillId, int skillLv, int index, CallBackSkill callBackSkill, string skillType, CallbackVoid CloseSkillInfo = null, string prefabPath = "ScenePrefabs/CardSkillUp/CardSkillItem")
	{
		CardSkillItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, prefabPath, -1, string.Empty).GetHotComponent<CardSkillItemCtrl>();
		hotComponent.Init(skillMode, skillId, skillLv, index, callBackSkill, skillType, CloseSkillInfo);
		return hotComponent;
	}

	public void Init(SkillMode skillMode, int skillId, int skillLv, int index, CallBackSkill callBackSkill, string skillType, CallbackVoid closeSkillInfo = null)
	{
		_index = index;
		_skillMode = skillMode;
		_callBackSkill = callBackSkill;
		_closeSkillInfo = closeSkillInfo;
		ThisSkillType.text = HotBehaviour.LANG(skillType);
		SkillInfo skillInfo = (_skillInfo = SkillInfoManager.inst.GetSkillInfo(skillMode, skillId, skillLv));
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (skillMode == SkillMode.Command)
		{
			SkillLevel.text = HotBehaviour.LANG("1648");
		}
		else
		{
			SkillLevel.text = dicCardSkillLevelName.get_Item(skillLv).get_Item("new_name");
		}
		SkillName.text = skillInfo.skBase.Name;
		if (!string.IsNullOrEmpty(skillInfo.skBase.sIcon))
		{
			WMResourcesHelper.LoadTextureToRawImage(SkillIcon, "Textures/SkillIcons/" + skillInfo.skBase.sIcon, (Texture tex) =>
			{
				SkillIcon.SetNativeSize();
			});
		}
		gameObject.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
		gameObject.GetComponent<Toggle>().onValueChanged.AddListener(OnClickUse);
	}

	public void OnClickUse(bool isOn)
	{
		if (isOn)
		{
			Choose.SetActive(value: true);
			_callBackSkill(_skillInfo, _skillMode, _index);
			return;
		}
		Choose.SetActive(value: false);
		if (_closeSkillInfo != null)
		{
			_closeSkillInfo();
		}
	}
}
