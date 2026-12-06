using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CardPotenSpecItemCtrl : HotBehaviour
{
	public Toggle Toggle;

	public Text NameText;

	public Text LvText;

	public Text OrderText;

	public Text SelectedOrderText;

	public GameObject SelectedBg;

	public GameObject SelectedUnlockedOrder;

	public GameObject Lock;

	private CallBackBool _onValueChanged;

	private bool _isLocked;

	private bool _isOn;

	public static CardPotenSpecItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddChild<CardPotenSpecItemCtrl>(parent, "ScenePrefabs/CardPotential/CardPotenSpecItem", -1, string.Empty, isSetSizeZero: false);
	}

	public void Init(int order, int skillId, int level, ToggleGroup toggleGroup, CallBackBool onValueChanged, bool isLocked = false)
	{
		OrderText.text = order.ToString("00");
		SelectedOrderText.text = order.ToString("00");
		Refresh(skillId, level, toggleGroup, onValueChanged, isLocked);
	}

	public void Refresh(int skillId, int level, ToggleGroup toggleGroup, CallBackBool onValueChanged, bool isLocked = false)
	{
		_onValueChanged = onValueChanged;
		_isLocked = isLocked;
		Toggle.group = toggleGroup;
		Lock.SetActive(isLocked);
		OrderText.DOFade((!isLocked) ? 1f : 0.2f, 0f);
		LvText.text = string.Format(HotBehaviour.LANG("1639"), level + 1);
		NameText.text = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, skillId, level).skBase.Name;
		Toggle.onValueChanged.RemoveAllListeners();
		Toggle.onValueChanged.AddListener(OnValueChanged);
	}

	private void OnValueChanged(bool isOn)
	{
		if (_isOn != isOn)
		{
			_isOn = isOn;
			SelectedBg.SetActive(isOn);
			if (_onValueChanged != null)
			{
				_onValueChanged(isOn);
			}
			SelectedUnlockedOrder.SetActive(!_isLocked && isOn);
		}
	}
}
