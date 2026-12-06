using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class EnemyInfoPanelCtrl : WMBaseDialog
{
	public Text HpText;

	public Text ArmorText;

	public Text WeaponForceText;

	public Text DefenseText;

	public Text MotorText;

	public Text CausalText;

	public Text Accurate;

	public Text DestroyText;

	public RawImage CardFace;

	public Text Name;

	public Image ArmySoldierIcon;

	public Text SoldierName;

	public Text Desc;

	public VerticalLayoutGroup Content;

	public CanvasGroup ContentCanvas;

	public VerticalLayoutGroup SkillGroup;

	public VerticalLayoutGroup TalentGroup;

	public RectTransform BuffGroup;

	public GameObject BuffTittle;

	private MonsterStaticModel _model;

	private int _index;

	private List<int> _monsterList;

	private List<int> _unLockMonsterId;

	private IReadOnlyDictionary<string, string> _monsterInfo;

	private bool _isLock;

	private bool _isWaite;

	public static EnemyInfoPanelCtrl GetPanel()
	{
		EnemyInfoPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/FileScene/EnemyInfoPanel", -1, string.Empty).GetHotComponent<EnemyInfoPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(int monsterId, int index, List<int> monsterList, List<int> unLockMonsterId)
	{
		_model = new MonsterStaticModel(monsterId, 0, 1);
		_index = index;
		_monsterList = monsterList;
		_unLockMonsterId = unLockMonsterId;
		_isLock = !_unLockMonsterId.Contains(monsterId);
		_monsterInfo = LogicCache.GetDicByKey(monsterId, LogicCache.DicMonsterConfig);
		HpText.text = _model.Hp.ToString();
		ArmorText.text = _model.Armor.ToString();
		WeaponForceText.text = _model.WeaponForce.ToString();
		DefenseText.text = _model.Defense.ToString();
		MotorText.text = _model.MotorValue.ToString();
		CausalText.text = _model.CausalAmend.ToString();
		Accurate.text = _model.FireCtrl.ToString();
		DestroyText.text = _model.Destroy.ToString();
		Name.text = _model.NumberNormal;
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", StringConcatCache.GetArmySoldierImgName(_model.ArmySoldier));
		ArmySoldierIcon.SetNativeSize();
		WMResourcesHelper.LoadTextureToRawImage(CardFace, "Textures/MonsterFace/" + _monsterInfo.get_Item("head1") + ".png", (Texture tex) =>
		{
			CardFace.SetNativeSize();
		});
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey((int)_model.ArmySoldier + "_" + (int)_model.ArmySpecify, LogicCache.DicArmyTypeConfig);
		SoldierName.text = dicByKey.get_Item("name");
		Desc.text = _monsterInfo.get_Item("detailed_desc");
		List<int> list = new List<int>();
		SkillGroup.transform.DestroyAllChildren();
		TalentGroup.transform.DestroyAllChildren();
		BuffGroup.DestroyAllChildren();
		ContentCanvas.alpha = 0f;
		_isWaite = true;
		ContentCanvas.DOFade(1f, 0.3f).OnComplete(() =>
		{
			_isWaite = false;
		});
		if (!LogicCache.DicMonsterSkillConfig.ContainsKey(monsterId.ToString()))
		{
			_isLock = true;
			Debug.LogError("该敌方id在t_monster_skill中未配置");
		}
		if (_isLock)
		{
			EnemySkillInfoItemCtrl enemySkillInfoItemCtrl = EnemySkillInfoItemCtrl.Show(SkillGroup.gameObject);
			enemySkillInfoItemCtrl.InitWithNoSkill(showBG: true);
			EnemySkillInfoItemCtrl enemySkillInfoItemCtrl2 = EnemySkillInfoItemCtrl.Show(TalentGroup.gameObject);
			enemySkillInfoItemCtrl2.InitWithNoSkill(showBG: false);
			BuffTittle.SetActive(value: false);
			LayoutRebuilder.ForceRebuildLayoutImmediate(SkillGroup.GetComponent<RectTransform>());
			LayoutRebuilder.ForceRebuildLayoutImmediate(TalentGroup.GetComponent<RectTransform>());
			LayoutRebuilder.ForceRebuildLayoutImmediate(BuffGroup);
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(Content.GetComponent<RectTransform>());
			});
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMonsterSkillConfig.get_Item(monsterId.ToString());
		string[] array = readOnlyDictionary.get_Item("active_skill").Split(';');
		for (int num = 0; num < array.Length; num++)
		{
			if (string.IsNullOrEmpty(array[num]) || array[num] == "-1")
			{
				continue;
			}
			SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, int.Parse(array[num]), 0);
			string iconName = LogicCache.DicActiveSkill.get_Item(skillInfo.ID + "_" + skillInfo.Lv).get_Item("icon");
			EnemySkillInfoItemCtrl enemySkillInfoItemCtrl3 = EnemySkillInfoItemCtrl.Show(SkillGroup.gameObject);
			enemySkillInfoItemCtrl3.Init(skillInfo, iconName);
			if (skillInfo.skBase.BuffData.Count == 0)
			{
				continue;
			}
			for (int num2 = 0; num2 < skillInfo.skBase.BuffData.Count; num2++)
			{
				int id = skillInfo.skBase.BuffData.get_Item(num2).Id;
				if (!list.Contains(id))
				{
					list.Add(id);
				}
			}
		}
		string text = readOnlyDictionary.get_Item("append_skill");
		if (!string.IsNullOrEmpty(text) && text != "-1")
		{
			SkillInfo skillInfo2 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, int.Parse(text), 0);
			string iconName2 = LogicCache.DicCommandSkill.get_Item(skillInfo2.ID + "_" + skillInfo2.Lv).get_Item("icon");
			EnemySkillInfoItemCtrl enemySkillInfoItemCtrl4 = EnemySkillInfoItemCtrl.Show(SkillGroup.gameObject);
			enemySkillInfoItemCtrl4.Init(skillInfo2, iconName2);
			if (skillInfo2.skBase.BuffData.Count != 0)
			{
				for (int num3 = 0; num3 < skillInfo2.skBase.BuffData.Count; num3++)
				{
					int id2 = skillInfo2.skBase.BuffData.get_Item(num3).Id;
					if (!list.Contains(id2))
					{
						list.Add(id2);
					}
				}
			}
		}
		else if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("active_skill")) || readOnlyDictionary.get_Item("active_skill") == "-1")
		{
			EnemySkillInfoItemCtrl enemySkillInfoItemCtrl5 = EnemySkillInfoItemCtrl.Show(SkillGroup.gameObject);
			enemySkillInfoItemCtrl5.InitWithNoSkill(showBG: true);
		}
		string[] array2 = readOnlyDictionary.get_Item("speciality_skill").Split(';');
		for (int num4 = 0; num4 < array2.Length; num4++)
		{
			if (string.IsNullOrEmpty(array2[num4]) || array2[num4] == "-1")
			{
				continue;
			}
			SkillInfo skillInfo3 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, int.Parse(array2[num4]), 0);
			EnemyTalentInfoItemCtrl enemyTalentInfoItemCtrl = EnemyTalentInfoItemCtrl.Show(TalentGroup.gameObject);
			enemyTalentInfoItemCtrl.Init(skillInfo3.skBase.Name, skillInfo3.skBase.Desc);
			if (skillInfo3.skBase.BuffData.Count == 0)
			{
				continue;
			}
			for (int num5 = 0; num5 < skillInfo3.skBase.BuffData.Count; num5++)
			{
				int id3 = skillInfo3.skBase.BuffData.get_Item(num5).Id;
				if (!list.Contains(id3))
				{
					list.Add(id3);
				}
			}
		}
		if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("speciality_skill")) || readOnlyDictionary.get_Item("speciality_skill") == "-1")
		{
			EnemySkillInfoItemCtrl enemySkillInfoItemCtrl6 = EnemySkillInfoItemCtrl.Show(TalentGroup.gameObject);
			enemySkillInfoItemCtrl6.InitWithNoSkill(showBG: false);
		}
		BuffTittle.SetActive(list.Count != 0);
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			int num7 = list.get_Item(num6);
			IReadOnlyDictionary<string, string> dicByKey2 = LogicCache.GetDicByKey(num7.ToString(), LogicCache.DicSkillStatus);
			CardSkillBuffItemCtrl cardSkillBuffItemCtrl = CardSkillBuffItemCtrl.Show(BuffGroup, "ScenePrefabs/FileScene/EnemyBuffInfoItem");
			cardSkillBuffItemCtrl.Init(num7.ToString(), dicByKey2.get_Item("desc"));
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(SkillGroup.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(TalentGroup.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(BuffGroup);
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(Content.GetComponent<RectTransform>());
		});
	}

	public void toLastModel()
	{
		if (!_isWaite)
		{
			if (_index == 0)
			{
				_index = _monsterList.Count;
			}
			_index = (_index - 1) % _monsterList.Count;
			int monsterId = _monsterList.get_Item(_index);
			Init(monsterId, _index, _monsterList, _unLockMonsterId);
		}
	}

	public void toNextModel()
	{
		if (!_isWaite)
		{
			_index = (_index + 1) % _monsterList.Count;
			int monsterId = _monsterList.get_Item(_index);
			Init(monsterId, _index, _monsterList, _unLockMonsterId);
		}
	}
}
