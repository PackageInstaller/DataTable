using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_EquipSuitDetail : UIBase
{
	[Header("基础属性")]
	public UIComponent_Attribute uicomp_hp;

	public UIComponent_Attribute uicomp_attack;

	public UIComponent_Attribute uicomp_defence;

	public UIComponent_Attribute uicomp_slp;

	[Header("进阶属性")]
	public Transform trans_attrAdvancedList;

	public Transform trans_attrAdvancedItem;

	[Header("套装")]
	public GameObject[] arrObj_effectActive = new GameObject[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	public GameObject[] arrObj_effectInactive = new GameObject[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	public UILabel[] arrLabel_effectTitle = new UILabel[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	public UILabel[] arrLabel_effectContent = new UILabel[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	private CharacterAttribute _totalAttrList = new CharacterAttribute();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitDetail_UpdateAttr>(CallBack_UpdateSuitAttr);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitDetail_UpdateAttr>(CallBack_UpdateSuitAttr);
	}

	public void CB_close()
	{
		closeMe();
	}

	private void CallBack_UpdateSuitAttr(CompSuitData[] suitsData, Buddy buddy, List<CompSuitGroupData> suitGroupDatas)
	{
		if (buddy != null)
		{
			RefreshBaseAttrInfo(buddy);
			RefreshSuitGroupEffect(suitGroupDatas);
		}
	}

	public void RefreshBaseAttrInfo(Buddy buddy)
	{
		if (buddy == null || !(buddy.BindChar != null))
		{
			return;
		}
		_totalAttrList = buddy.EquipWear.GetSuitsAttributes();
		uicomp_hp.SetAttribute(CharacterAttribKey.HP, _totalAttrList.Get(CharacterAttribKey.HP));
		uicomp_attack.SetAttribute(CharacterAttribKey.Attack, _totalAttrList.Get(CharacterAttribKey.Attack));
		uicomp_defence.SetAttribute(CharacterAttribKey.Defence, _totalAttrList.Get(CharacterAttribKey.Defence));
		uicomp_slp.SetAttribute(CharacterAttribKey.SlpMax, _totalAttrList.Get(CharacterAttribKey.SlpMax));
		GLMisc.HideAllChild(trans_attrAdvancedList);
		List<VecInt2> showAdvanceList = GetShowAdvanceList();
		for (int i = 0; i < showAdvanceList.Count; i++)
		{
			CharacterAttribKey x = (CharacterAttribKey)showAdvanceList.get_Item(i).x;
			if (x != CharacterAttribKey.SlpMax)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_attrAdvancedList, i.ToString(), trans_attrAdvancedItem);
				UIComponent_Attribute component = childWithClone.GetComponent<UIComponent_Attribute>();
				if (component != null)
				{
					component.SetAttribute(x, _totalAttrList.Get(x));
				}
				else
				{
					GLMisc.SetActive(childWithClone, in_enable: false);
				}
			}
		}
	}

	public void RefreshSuitGroupEffect(List<CompSuitGroupData> suitGroupDatas)
	{
		if (suitGroupDatas.Count == 0)
		{
			RefreshNoGroupEffect();
			return;
		}
		for (int i = 0; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			if (i < suitGroupDatas.Count)
			{
				RefreshGroupEffect(suitGroupDatas.get_Item(i), i);
				continue;
			}
			GLMisc.SetActive(arrObj_effectActive[i], in_enable: false);
			GLMisc.SetActive(arrObj_effectInactive[i], in_enable: false);
		}
	}

	public void RefreshNoGroupEffect()
	{
		GLMisc.SetActive(arrObj_effectActive, in_enable: false);
		for (int i = 0; i < arrObj_effectInactive.Length; i++)
		{
			GLMisc.SetActive(arrObj_effectInactive[i], i == 0);
		}
	}

	public void RefreshGroupEffect(CompSuitGroupData comGroup, int index)
	{
		if (!comGroup.Valid())
		{
			return;
		}
		GLMisc.SetActive(arrObj_effectActive[index], in_enable: true);
		GLMisc.SetActive(arrObj_effectInactive[index], in_enable: false);
		string text = string.Empty;
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(comGroup.Group);
		for (int i = 0; i < GlobalConfig.SUIT_GROUP_MAX; i++)
		{
			if (i < GlobalConfig.SuitEffectStage.Count && comGroup.activeEffect >= GlobalConfig.SuitEffectStage.get_Item(i) && i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
			{
				int num = GlobalConfig.SuitEffectStage.get_Item(i);
				switch (i)
				{
				case 0:
					text = text + GLMisc.StringText("UI_SuitGroupDescCommon", num.ToString(), suitGroupEffectText[i]) + "\n";
					break;
				case 1:
					text += GLMisc.StringText("UI_SuitGroupDescCommon", num.ToString(), suitGroupEffectText[i]);
					break;
				}
			}
		}
		GLMisc.SetText(arrLabel_effectTitle[index], comGroup.Group.name);
		GLMisc.SetText(arrLabel_effectContent[index], text);
	}

	private List<VecInt2> GetShowAdvanceList()
	{
		List<VecInt2> list = new List<VecInt2>();
		List<int> intList = GlobalConfig.GetIntList(GlobalConfigKey.GLOBAL_CONFIG_ADVANCE_ATTRIBUTE_SHOW);
		List<VecInt2> list2 = _totalAttrList.ToValue(ignoreZero: false);
		for (int i = 0; i < intList.Count; i++)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j).x == intList.get_Item(i))
				{
					list.Add(list2.get_Item(j));
				}
			}
		}
		return list;
	}
}
