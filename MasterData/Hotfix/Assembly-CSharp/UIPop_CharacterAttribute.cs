using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CharacterAttribute : UIBase
{
	public UIComponent_Attribute uicomp_hp;

	public UIComponent_Attribute uicomp_attack;

	public UIComponent_Attribute uicomp_defence;

	public UIComponent_Attribute uicomp_slp;

	public Transform trans_attrAdvancedList;

	public Transform trans_attrAdvancedItem;

	public UIScrollView scrollView;

	private CharacterAttribute _totalAttrList = new CharacterAttribute();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAttribute_InitPanel>(InitPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAttribute_InitPanel>(InitPanel);
	}

	public void InitPanel(Buddy buddy)
	{
		if (buddy == null)
		{
			closeMe();
			return;
		}
		_totalAttrList = buddy.BindChar.GetAttributes();
		CharacterAttribute baseAttribute = buddy.BindChar.GetBaseAttribute();
		CharacterAttribute bonusAttributes = buddy.BindChar.GetBonusAttributes();
		uicomp_hp.SetAttribute(CharacterAttribKey.HP, baseAttribute.Get(CharacterAttribKey.HP), bonusAttributes.Get(CharacterAttribKey.HP));
		uicomp_attack.SetAttribute(CharacterAttribKey.Attack, baseAttribute.Get(CharacterAttribKey.Attack), bonusAttributes.Get(CharacterAttribKey.Attack));
		uicomp_defence.SetAttribute(CharacterAttribKey.Defence, baseAttribute.Get(CharacterAttribKey.Defence), bonusAttributes.Get(CharacterAttribKey.Defence));
		uicomp_slp.SetAttribute(CharacterAttribKey.SlpMax, baseAttribute.Get(CharacterAttribKey.SlpMax), bonusAttributes.Get(CharacterAttribKey.SlpMax));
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

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
