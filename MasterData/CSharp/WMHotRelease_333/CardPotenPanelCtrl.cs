using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class CardPotenPanelCtrl : WMBaseDialog
{
	public List<Image> PotenLvBgs;

	public List<GameObject> UnlockedGos;

	public List<Text> UnlockedStageTexts;

	public List<GameObject> LockedGos;

	public List<Text> LockedStageTexts;

	public List<Transform> NormalEffectAnchors;

	public List<Transform> UnlockEffectAnchors;

	public List<GameObject> CanLvUpBgs;

	private GameObject[] _canLvUpEffectArray = new GameObject[5];

	private GameObject[] _reachedLvEffectArray = new GameObject[5];

	private GameObject[] _lvUnlockEffectArray = new GameObject[5];

	public Image CurPotenLvImg;

	public Text CurPotenLvText;

	public GameObject PotenLvMax;

	public Text CompletedText;

	public Text TipsText;

	public GameObject LevelUpTips;

	public Text LevelUpText;

	public GameObject LevelUpBtn;

	public Text SpecialityTitle;

	public ToggleGroup SpecsGroup;

	public GameObject SpecDetailsPanel;

	public Text SpecNameText;

	public Text SpecLevelText;

	public Text SpecDescText;

	public VerticalLayoutGroup SpecContentViewVLG;

	public VerticalLayoutGroup SpecBuffVLG;

	public Text SpecBuffDescText;

	public Text SpecLevelUpTips;

	public GameObject PanelCloseMask;

	public Button[] ClickPotenDetailBtns;

	private const int MaxPotenLevel = 5;

	private const int MinPotenLevel = 1;

	private CardBaseModel _model;

	private int _curOnSpecItemIndex = -1;

	private int _nextResEnoughLv = -1;

	private List<IReadOnlyDictionary<string, string>> _config;

	private IReadOnlyDictionary<string, string> _nextLevelConfig;

	private Dictionary<int, bool> _lvReachStatusList;

	private List<CardPotenSpecItemCtrl> _specItemList = new List<CardPotenSpecItemCtrl>();

	private List<Text> _specBuffDescTextList;

	private Action<bool> _onShowSpecDetailsPanelCb;

	private void Start()
	{
		InitStart();
		for (int i = 0; i < ClickPotenDetailBtns.Length; i++)
		{
			int index = i;
			ClickPotenDetailBtns[i].onClick.AddListener(() =>
			{
				OnClickPotenDetail(index + 1);
			});
		}
	}

	private void InitStart()
	{
		_specBuffDescTextList = new List<Text> { SpecBuffDescText };
	}

	public static CardPotenPanelCtrl GetPanel(Transform parent)
	{
		return LogicUtils.AddChild<CardPotenPanelCtrl>(parent, "ScenePrefabs/CardPotential/CardPotenPanel", -1, string.Empty);
	}

	public void Show(CardBaseModel model, Action<bool> onShowSpecDetailsPanelCb)
	{
		_dialogLogName = "潜能界面";
		_onShowSpecDetailsPanelCb = onShowSpecDetailsPanelCb;
		RefreshModel(model);
	}

	public void RefreshModel(CardBaseModel model)
	{
		_model = model;
		_config = LogicCache.DicCardPotenConfig.get_Item(model.CardId.ToString());
		RefreshUI();
	}

	private void RefreshUI()
	{
		WMResourcesHelper.LoadSpriteToImage(CurPotenLvImg, "CardPoten", "ui-rwzl-qn-dqn" + _model.Potential);
		CurPotenLvImg.SetNativeSize();
		CurPotenLvText.text = string.Format(HotBehaviour.LANG("1633"), _model.Potential);
		int value = _model.Potential + 1;
		value = Mathf.Clamp(value, 1, 5);
		_lvReachStatusList = new Dictionary<int, bool>();
		_nextLevelConfig = null;
		for (int i = 0; i < _config.Count; i++)
		{
			int num = int.Parse(_config.get_Item(i).get_Item("id"));
			if (num != 0)
			{
				bool flag = _model.Potential >= num;
				string text = string.Format(HotBehaviour.LANG("1633"), num);
				_lvReachStatusList.Add(num - 1, flag);
				PotenLvBgs.get_Item(num - 1).gameObject.SetActive(flag);
				UnlockedGos.get_Item(num - 1).SetActive(flag);
				UnlockedStageTexts.get_Item(num - 1).text = text;
				LockedGos.get_Item(num - 1).SetActive(!flag);
				LockedStageTexts.get_Item(num - 1).text = text;
				CanLvUpBgs.get_Item(num - 1).SetActive(value: false);
				if ((bool)_canLvUpEffectArray[num - 1])
				{
					_canLvUpEffectArray[num - 1].SetActive(value: false);
				}
				if (num == value)
				{
					_nextLevelConfig = _config.get_Item(i);
				}
			}
		}
		bool flag2 = _model.Potential == 5;
		PotenLvMax.SetActive(flag2);
		LevelUpTips.SetActive(!flag2);
		LevelUpBtn.SetActive(!flag2);
		if (!flag2)
		{
			ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
			string[] array = _nextLevelConfig.get_Item("cost").Split(';');
			bool flag3 = true;
			for (int j = 0; j < array.Length; j++)
			{
				if (!string.IsNullOrEmpty(array[j]))
				{
					string[] array2 = array[j].Split('-');
					int id = int.Parse(array2[1]);
					int count = int.Parse(array2[2]);
					if (flag3)
					{
						flag3 = resourceContainer.CheckResEnoughById(id, count);
					}
				}
			}
			if (flag3)
			{
				ShowCanLvUpEffect(value - 1);
				UnlockedGos.get_Item(value - 1).SetActive(value: true);
				LockedGos.get_Item(value - 1).SetActive(value: false);
			}
			_nextResEnoughLv = ((!flag3) ? (-1) : value);
		}
		string text2 = LogicCache.DicCardSkillConfig.get_Item(_model.CardId.ToString()).get_Item("speciality_skill");
		string[] array3 = text2.Split(';');
		List<string> tacticsSkillId = _model.TacticsSkillId;
		for (int k = 0; k < array3.Length; k++)
		{
			string specId = array3[k];
			bool isLocked = !tacticsSkillId.Contains(specId);
			int curSpecLv = ((!isLocked) ? _model.TacticsSkillLv.get_Item(tacticsSkillId.IndexOf(specId)) : 0);
			int index = k;
			if (k + 1 > _specItemList.Count)
			{
				CardPotenSpecItemCtrl item = CardPotenSpecItemCtrl.GetItem(SpecsGroup.transform);
				item.Init(index + 1, int.Parse(specId), curSpecLv, SpecsGroup, (bool isOn) =>
				{
					SwitchAndRefreshSpecDetailsPanel(index, isOn, int.Parse(specId), curSpecLv, isLocked);
				}, isLocked);
				_specItemList.Add(item);
			}
			else
			{
				_specItemList.get_Item(k).Refresh(int.Parse(specId), curSpecLv, SpecsGroup, (bool isOn) =>
				{
					SwitchAndRefreshSpecDetailsPanel(index, isOn, int.Parse(specId), curSpecLv, isLocked);
				}, isLocked);
				_specItemList.get_Item(k).gameObject.SetActive(value: true);
			}
		}
		for (int num2 = array3.Length; num2 < _specItemList.Count; num2++)
		{
			_specItemList.get_Item(num2).gameObject.SetActive(value: false);
		}
		RefreshSpecDetails();
	}

	private void ShowCanLvUpEffect(int index)
	{
		CanLvUpBgs.get_Item(index).SetActive(value: true);
		if ((bool)_canLvUpEffectArray[index])
		{
			_canLvUpEffectArray[index].SetActive(value: true);
		}
		else
		{
			_canLvUpEffectArray[index] = Common.AddChild(NormalEffectAnchors.get_Item(index), "Effect/UIEffect/Poten/ui_effect_rwzl").gameObject;
		}
	}

	private void SwitchAndRefreshSpecDetailsPanel(int curIndex, bool isShow, int specId, int curSpecLevel, bool isLocked)
	{
		_curOnSpecItemIndex = ((!isShow) ? (-1) : curIndex);
		SpecDetailsPanel.SetActive(isShow);
		PanelCloseMask.SetActive(isShow);
		if (_onShowSpecDetailsPanelCb != null)
		{
			_onShowSpecDetailsPanelCb(isShow);
		}
		if (!isShow)
		{
			return;
		}
		int num = int.Parse(LogicCache.DicSpecialitySkillLvUpConfig.get_Item(_model.Potential).get_Item("max_lv"));
		bool flag = curSpecLevel == num;
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, specId, curSpecLevel);
		SpecNameText.text = skillInfo.skBase.Name;
		SpecLevelText.text = string.Format(HotBehaviour.LANG((!flag) ? "1639" : "1647"), curSpecLevel + 1);
		SpecDescText.text = skillInfo.skBase.DescWithoutBuff;
		SpecDescText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, SpecDescText.preferredHeight);
		SpecLevelUpTips.gameObject.SetActive(!flag);
		if (!flag)
		{
			if (!isLocked)
			{
				for (int i = _model.Potential; i <= 5; i++)
				{
					int num2 = int.Parse(LogicCache.DicSpecialitySkillLvUpConfig.get_Item(i).get_Item("now_tactics_lv").Split(';')[curIndex]);
					if (num2 > curSpecLevel)
					{
						SpecLevelUpTips.text = string.Format(HotBehaviour.LANG("1640"), i);
						break;
					}
				}
			}
			else
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSpecSkillLockConfig.get_Item(_model.Stars + "_" + (curIndex + 1)).get_Item(0);
				SpecLevelUpTips.text = string.Format(HotBehaviour.LANG("1676"), readOnlyDictionary.get_Item("elite"));
			}
		}
		float scrollAreaHeight = (SpecContentViewVLG.transform.parent as RectTransform).rect.size.y;
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicTacticsSkill.get_Item(specId + "_" + curSpecLevel);
		string text = readOnlyDictionary2.get_Item("buffs");
		if (string.IsNullOrEmpty(text))
		{
			SpecBuffVLG.gameObject.SetActive(value: false);
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				float size = Mathf.Max(scrollAreaHeight, SpecContentViewVLG.preferredHeight);
				(SpecContentViewVLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
			});
			return;
		}
		SpecBuffVLG.gameObject.SetActive(value: true);
		string[] array = text.Split(';');
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			Text text2;
			if (num3 + 1 > _specBuffDescTextList.Count)
			{
				text2 = UnityEngine.Object.Instantiate(SpecBuffDescText.gameObject).GetComponent<Text>();
				text2.transform.SetParent(SpecBuffVLG.transform);
				text2.transform.localScale = Vector3.one;
				text2.transform.localPosition = Vector3.zero;
				text2.transform.localEulerAngles = Vector3.zero;
				_specBuffDescTextList.Add(text2);
			}
			else
			{
				text2 = _specBuffDescTextList.get_Item(num3);
				text2.gameObject.SetActive(value: true);
			}
			string key = array[num3];
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(key, LogicCache.DicSkillStatus);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<color=#0072FF>");
			stringBuilder.Append(dicByKey.get_Item("name"));
			stringBuilder.Append("</color>\n");
			stringBuilder.Append(dicByKey.get_Item("desc"));
			text2.text = stringBuilder.ToString();
			text2.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text2.preferredHeight);
		}
		for (int num4 = array.Length; num4 < _specBuffDescTextList.Count; num4++)
		{
			_specBuffDescTextList.get_Item(num4).gameObject.SetActive(value: false);
		}
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			(SpecBuffVLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, SpecBuffVLG.preferredHeight);
			float size = Mathf.Max(scrollAreaHeight, (float)(SpecContentViewVLG.padding.top + SpecContentViewVLG.padding.bottom) + SpecContentViewVLG.spacing + SpecDescText.preferredHeight + SpecBuffVLG.preferredHeight);
			(SpecContentViewVLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		});
	}

	private void OnCloseSpecDetails()
	{
		if (_curOnSpecItemIndex != -1)
		{
			_specItemList.get_Item(_curOnSpecItemIndex).Toggle.isOn = false;
		}
	}

	private void RefreshSpecDetails()
	{
		if (_curOnSpecItemIndex != -1 && SpecDetailsPanel.activeSelf)
		{
			string text = LogicCache.DicCardSkillConfig.get_Item(_model.CardId.ToString()).get_Item("speciality_skill");
			string[] array = text.Split(';');
			List<string> tacticsSkillId = _model.TacticsSkillId;
			string text2 = array[_curOnSpecItemIndex];
			bool flag = !tacticsSkillId.Contains(text2);
			int curSpecLevel = ((!flag) ? _model.TacticsSkillLv.get_Item(tacticsSkillId.IndexOf(text2)) : 0);
			SwitchAndRefreshSpecDetailsPanel(_curOnSpecItemIndex, isShow: true, int.Parse(text2), curSpecLevel, flag);
		}
	}

	public void OnClickUp()
	{
		CardPotenStageUpPanelCtrl cardPotenStageUpPanelCtrl = CardPotenStageUpPanelCtrl.GetPanel();
		cardPotenStageUpPanelCtrl.Show(_model, _nextLevelConfig, () =>
		{
			cardPotenStageUpPanelCtrl.RefreshModel(_model, _nextLevelConfig);
		});
	}

	private void ShowLvUnlockEffect(int level)
	{
	}

	public void OnClickPotenDetail(int potenLv)
	{
		CardPotenStageDetailPanelCtrl panel = CardPotenStageDetailPanelCtrl.GetPanel();
		panel.Show(_model, potenLv);
	}
}
