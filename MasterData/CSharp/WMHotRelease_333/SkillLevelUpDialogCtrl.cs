using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillLevelUpDialogCtrl : WMBaseDialog
{
	public RawImage Mask;

	public Transform EffectAnchor;

	public Text NowLevel;

	public Text NextLevel;

	public Text SkillLv1;

	public Text SkillLv2;

	public Text SkillName1;

	public Text SkillName2;

	public TextMeshProUGUI SkillDesc1;

	public TextMeshProUGUI SkillDesc2;

	public Text Type1;

	public Text Cd1;

	public Text Rang1;

	public Text Aim1;

	public Text Type2;

	public Text Cd2;

	public Text Rang2;

	public Text Aim2;

	public Text EliteValue;

	public Image EliteIcon;

	public GameObject ResGroup;

	public float LevelingTime;

	public float EffectTime;

	private bool _isEnough = true;

	private CallBackInt _onClickCallBack;

	private int _skillId;

	private CardBaseModel _model;

	private GameObject _effects;

	private UIItemPoolComponentV2 _resPool;

	private CallBackVoid _HidePageMessage;

	private SkillInfo _nextSkillInfo;

	private List<int> _needResId = new List<int>();

	private bool _isClose;

	public bool _isLeveling { get; set; }

	public static SkillLevelUpDialogCtrl GetDialog()
	{
		return LogicUtils.AddChild<SkillLevelUpDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardSkillUp/SkillLevelUpDialog.prefab", -1, string.Empty);
	}

	public void Init(int skillId, CardBaseModel model, CallBackInt OnClickCallBack, CallBackVoid HidePageMessage)
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		_model = model;
		_onClickCallBack = OnClickCallBack;
		_skillId = skillId;
		_HidePageMessage = HidePageMessage;
		_isClose = false;
		_resPool = new UIItemPoolComponentV2(() => CardSubResItemCtrl.Show(ResGroup, string.Empty));
		Refresh();
	}

	public void ShowEffect()
	{
		if ((bool)_effects)
		{
			_effects.SetActive(value: false);
			_effects.SetActive(value: true);
		}
		else
		{
			_effects = Common.AddChild(EffectAnchor, "Effect/UIEffect/SkillLevelUp/effect_SkillLevelUpDialog").gameObject;
		}
	}

	public void OnClickLevelUp()
	{
		string key = "Key161";
		if (!_isEnough)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString(key));
		}
		else if (!_isLeveling)
		{
			_isLeveling = true;
			if (_onClickCallBack != null)
			{
				_onClickCallBack(_skillId);
			}
		}
	}

	public void Hide()
	{
		_isClose = true;
		_HidePageMessage();
		HideDialog();
		_resPool.Clear();
	}

	public void Refresh()
	{
		int num = _model.SkillActiveLvDic.get_Item(_skillId.ToString());
		if (num >= 4)
		{
			WMTimer.Delay(EffectTime, () =>
			{
				HideDialog();
				_isLeveling = false;
				if (!_isClose)
				{
					_HidePageMessage();
				}
			});
			return;
		}
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, _skillId, num);
		SkillInfo skillInfo2 = (_nextSkillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, _skillId, num + 1));
		if (_isLeveling)
		{
			WMTimer.Delay(LevelingTime, () =>
			{
				NowLevel.text = "0" + (skillInfo.Lv + 1);
				NextLevel.text = "0" + (skillInfo.Lv + 2);
				_isLeveling = false;
			});
		}
		else
		{
			NowLevel.text = "0" + (skillInfo.Lv + 1);
			NextLevel.text = "0" + (skillInfo.Lv + 2);
		}
		SkillLv1.text = HotBehaviour.LANG("20") + (skillInfo.Lv + 1);
		SkillLv2.text = HotBehaviour.LANG("20") + (skillInfo.Lv + 2);
		SkillName1.text = skillInfo.skBase.Name;
		SkillDesc1.text = skillInfo.skBase.Desc;
		SkillDesc1.rectTransform.sizeDelta = new Vector2(SkillDesc1.rectTransform.sizeDelta.x, SkillDesc1.preferredHeight + 1f);
		Type1.text = EnumToStr.GetSkillTypeStr(skillInfo.skBase.SkillType);
		if ((skillInfo.skBase.CDType == SkillCDType.Charge || skillInfo.skBase.CDType == SkillCDType.Charge2) && skillInfo.skBase.MaxPower > 0)
		{
			Cd1.text = skillInfo.skBase.MaxPower + HotBehaviour.LANG("787");
		}
		else if (skillInfo.skBase.CDType == SkillCDType.CD && skillInfo.skBase.MaxCD > 0)
		{
			Cd1.text = skillInfo.skBase.MaxCD + HotBehaviour.LANG("3");
		}
		else
		{
			Cd1.text = "--";
		}
		Rang1.text = skillInfo.skBase.SkillRangeDesc;
		Aim1.text = skillInfo.skBase.SkillFieldDesc;
		Type1.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Type1.text));
		Cd1.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Cd1.text));
		Rang1.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Rang1.text));
		Aim1.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Aim1.text));
		SkillName2.text = skillInfo2.skBase.Name;
		SkillDesc2.text = skillInfo2.skBase.Desc;
		SkillDesc2.rectTransform.sizeDelta = new Vector2(SkillDesc2.rectTransform.sizeDelta.x, SkillDesc2.preferredHeight + 1f);
		Type2.text = EnumToStr.GetSkillTypeStr(skillInfo2.skBase.SkillType);
		if ((skillInfo.skBase.CDType == SkillCDType.Charge || skillInfo.skBase.CDType == SkillCDType.Charge2) && skillInfo2.skBase.MaxPower > 0)
		{
			Cd2.text = skillInfo2.skBase.MaxPower + HotBehaviour.LANG("787");
		}
		else if (skillInfo2.skBase.CDType == SkillCDType.CD && skillInfo2.skBase.MaxCD > 0)
		{
			Cd2.text = skillInfo2.skBase.MaxCD + HotBehaviour.LANG("3");
		}
		else
		{
			Cd2.text = "--";
		}
		Rang2.text = skillInfo2.skBase.SkillRangeDesc;
		Aim2.text = skillInfo2.skBase.SkillFieldDesc;
		Type2.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Type2.text));
		Cd2.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Cd2.text));
		Rang2.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Rang2.text));
		Aim2.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(Aim2.text));
		if (_model.Elite >= skillInfo.Lv)
		{
			EliteValue.text = "<color=#88b116>" + _model.Elite + "</color>/" + skillInfo.Lv;
		}
		else
		{
			EliteValue.text = "<color=#dc4e07>" + _model.Elite + "</color>/" + skillInfo.Lv;
		}
		WMResourcesHelper.LoadSpriteToImage(EliteIcon, "CardAttribute", StringConcatCache.GetBigEliteImgName(skillInfo.Lv));
		EliteIcon.SetNativeSize();
		RefreshResInfo();
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ChangeRes;
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (_needResId.Contains(resModel.r_id))
		{
			RefreshResInfo();
		}
	}

	private void RefreshResInfo()
	{
		_resPool.RecycleAll();
		_needResId.Clear();
		_isEnough = true;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(_model.CardId.ToString());
		string[] array = readOnlyDictionary.get_Item("active_skill_res_" + _nextSkillInfo.Lv).Split(';');
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			CardSubResItemCtrl cardSubResItemCtrl = _resPool.GetObject() as CardSubResItemCtrl;
			cardSubResItemCtrl.Init(array[i]);
			int num = int.Parse(array2[1]);
			int count = int.Parse(array2[2]);
			_needResId.Add(num);
			if (_isEnough)
			{
				_isEnough = resourceContainer.CheckResEnoughById(num, count);
			}
		}
	}
}
