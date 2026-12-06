using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleSelectDetailedInfoCtrl : HotBehaviour
{
	public RawImage BG;

	public RectTransform BuffPanel;

	public RectTransform TalentPanel;

	public RectTransform SkillPanel;

	public GameObject BuffGroup;

	public GameObject TalentGroup;

	public GameObject SkillGroup;

	private CallbackVoid _callback;

	public static BattleSelectDetailedInfoCtrl GetInfoCtrl(CallbackVoid callback)
	{
		BattleSelectDetailedInfoCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleCardInfo/SelectDetailedInfo", -1, string.Empty, isSetSizeZero: true).GetHotComponent<BattleSelectDetailedInfoCtrl>();
		hotComponent.Init(callback);
		return hotComponent;
	}

	private void Init(CallbackVoid callback)
	{
		_callback = callback;
	}

	public void ShowBuffPanel(List<BaseSkillStatus> buffList)
	{
		BuffPanel.gameObject.SetActive(value: true);
		float num = BuffPanel.sizeDelta.y - 7f;
		for (int i = 0; i < buffList.Count; i++)
		{
			if (buffList.get_Item(i).StatusId != -1)
			{
				if (num < 600f)
				{
					num += 98f;
				}
				BuffInfoItemCtrl buffInfoItemCtrl = BuffInfoItemCtrl.Show(BuffGroup);
				buffInfoItemCtrl.Init(buffList.get_Item(i));
			}
		}
		BuffPanel.sizeDelta = new Vector2(BuffPanel.sizeDelta.x, num);
	}

	public void ShowSkillPanel(BaseUnitModel model)
	{
		SkillPanel.gameObject.SetActive(value: true);
		float num = SkillPanel.sizeDelta.y - 193.7f;
		if (model.ActiveSkill != null)
		{
			foreach (SkillInfo item in model.ActiveSkill)
			{
				IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicActiveSkill = LogicCache.DicActiveSkill;
				BattleSkillInfoItemCtrl battleSkillInfoItemCtrl = BattleSkillInfoItemCtrl.Show(SkillGroup);
				battleSkillInfoItemCtrl.Init(SkillMode.Active, item, dicActiveSkill.get_Item(item.ID + "_" + item.Lv).get_Item("icon"));
				num += battleSkillInfoItemCtrl.GetHight();
			}
		}
		if (model.CommandSkill != null)
		{
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicCommandSkill = LogicCache.DicCommandSkill;
			BattleSkillInfoItemCtrl battleSkillInfoItemCtrl2 = BattleSkillInfoItemCtrl.Show(SkillGroup);
			battleSkillInfoItemCtrl2.Init(SkillMode.Command, model.CommandSkill, dicCommandSkill.get_Item(model.CommandSkill.ID + "_" + model.CommandSkill.Lv).get_Item("icon"));
			num += battleSkillInfoItemCtrl2.GetHight();
		}
		if (model.PassiveSkill != null)
		{
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicPassiveSkill = LogicCache.DicPassiveSkill;
			BattleSkillInfoItemCtrl battleSkillInfoItemCtrl3 = BattleSkillInfoItemCtrl.Show(SkillGroup);
			battleSkillInfoItemCtrl3.Init(SkillMode.Passive, model.PassiveSkill, dicPassiveSkill.get_Item(model.PassiveSkill.ID + "_" + model.PassiveSkill.Lv).get_Item("icon"));
			num += battleSkillInfoItemCtrl3.GetHight();
		}
		if (num > 800f)
		{
			num = 800f;
		}
		SkillPanel.sizeDelta = new Vector2(SkillPanel.sizeDelta.x, num);
	}

	public void ShowTalentPanel(List<SkillInfo> talentList)
	{
		TalentPanel.gameObject.SetActive(value: true);
		float num = TalentPanel.sizeDelta.y - 119f;
		for (int i = 0; i < talentList.Count; i++)
		{
			BattleTalentInfoItemCtrl battleTalentInfoItemCtrl = BattleTalentInfoItemCtrl.Show(TalentGroup);
			battleTalentInfoItemCtrl.Init(talentList.get_Item(i));
			num += battleTalentInfoItemCtrl.GetHight();
		}
		if (num > 700f)
		{
			num = 700f;
		}
		TalentPanel.sizeDelta = new Vector2(TalentPanel.sizeDelta.x, num);
	}

	public void OnClickClose()
	{
		if (_callback != null)
		{
			_callback();
		}
		HotBehaviour.Destroy(gameObject);
	}
}
