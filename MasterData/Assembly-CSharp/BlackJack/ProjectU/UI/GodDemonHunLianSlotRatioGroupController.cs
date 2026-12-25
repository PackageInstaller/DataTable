using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GodDemonHunLianSlotRatioGroupController : UIControllerBase
{
	[AutoBind("./Attack", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_attackStateCtrl;

	[AutoBind("./Attack/PropertyIcon", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_apropertyImg;

	[AutoBind("./Attack/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_avalueTxt;

	[AutoBind("./Attack/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_aaddValueTxt;

	[AutoBind("./Defense", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_defenseStateCtrl;

	[AutoBind("./Defense/PropertyIcon", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_dpropertyImg;

	[AutoBind("./Defense/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dvalueTxt;

	[AutoBind("./Defense/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_daddValueTxt;

	public void UpdateView(StaticActor p1, List<int> p2)
	{
		bool flag = GodDemonUIUtil.GetAttackSlotAddCharNum(p1) > 0;
		bool flag2 = GodDemonUIUtil.GetDefenseSlotAddCharNum(p1) > 0;
		m_attackStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Empty");
		m_defenseStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Empty");
		if (flag)
		{
			ActorSign attackSlotAddSignRestraint = GodDemonUIUtil.GetAttackSlotAddSignRestraint(p1);
			m_apropertyImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(attackSlotAddSignRestraint));
			m_avalueTxt.text = GodDemonUIUtil.GetAttackPercent(p1._0024XgC(), attackSlotAddSignRestraint);
			int attackSlotAddRatio = GodDemonUIUtil.GetAttackSlotAddRatio(p1, p2);
			m_aaddValueTxt.text = GodDemonUIUtil.GetPercentValue(attackSlotAddRatio);
		}
		if (flag2)
		{
			ActorSign defenseSlotAddSignRestriant = GodDemonUIUtil.GetDefenseSlotAddSignRestriant(p1);
			m_dpropertyImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(defenseSlotAddSignRestriant));
			m_dvalueTxt.text = GodDemonUIUtil.GetAttackPercent(defenseSlotAddSignRestriant, p1._0024XgC());
			int defenseSlotAddRatio = GodDemonUIUtil.GetDefenseSlotAddRatio(p1, p2);
			m_daddValueTxt.text = GodDemonUIUtil.GetPercentValue(defenseSlotAddRatio);
		}
	}

	public void UpdateView(CharSimpleInfo p1)
	{
		bool flag = GodDemonUIUtil.GetAttackSlotAddCharNum(p1) > 0;
		bool flag2 = GodDemonUIUtil.GetDefenseSlotAddCharNum(p1) > 0;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		m_attackStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Empty");
		m_defenseStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Empty");
		if (flag)
		{
			ActorSign attackSlotAddSignRestraint = GodDemonUIUtil.GetAttackSlotAddSignRestraint(p1);
			m_apropertyImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(attackSlotAddSignRestraint));
			m_avalueTxt.text = GodDemonUIUtil.GetAttackPercent(configDataCharacterInfo.ActorSign, attackSlotAddSignRestraint);
			int attackSlotAddRatio = GodDemonUIUtil.GetAttackSlotAddRatio(p1);
			m_aaddValueTxt.text = GodDemonUIUtil.GetPercentValue(attackSlotAddRatio);
		}
		if (flag2)
		{
			ActorSign defenseSlotAddSignRestriant = GodDemonUIUtil.GetDefenseSlotAddSignRestriant(p1);
			m_dpropertyImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(defenseSlotAddSignRestriant));
			m_dvalueTxt.text = GodDemonUIUtil.GetAttackPercent(defenseSlotAddSignRestriant, configDataCharacterInfo.ActorSign);
			int defenseSlotAddRatio = GodDemonUIUtil.GetDefenseSlotAddRatio(p1);
			m_daddValueTxt.text = GodDemonUIUtil.GetPercentValue(defenseSlotAddRatio);
		}
	}

	public void UpdateView(BattleActorChar p1, List<int> p2)
	{
		bool flag = GodDemonUIUtil.GetAttackSlotAddCharNum(p1) > 0;
		bool flag2 = GodDemonUIUtil.GetDefenseSlotAddCharNum(p1) > 0;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1._0024IJC());
		m_attackStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Empty");
		m_defenseStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Empty");
		if (flag)
		{
			ActorSign attackSlotAddSignRestraint = GodDemonUIUtil.GetAttackSlotAddSignRestraint(p1);
			m_apropertyImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(attackSlotAddSignRestraint));
			m_avalueTxt.text = GodDemonUIUtil.GetAttackPercent(configDataCharacterInfo.ActorSign, attackSlotAddSignRestraint);
			int attackSlotAddRatio = GodDemonUIUtil.GetAttackSlotAddRatio(p1, p2);
			m_aaddValueTxt.text = GodDemonUIUtil.GetPercentValue(attackSlotAddRatio);
		}
		if (flag2)
		{
			ActorSign defenseSlotAddSignRestriant = GodDemonUIUtil.GetDefenseSlotAddSignRestriant(p1);
			m_dpropertyImg.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(defenseSlotAddSignRestriant));
			m_dvalueTxt.text = GodDemonUIUtil.GetAttackPercent(defenseSlotAddSignRestriant, configDataCharacterInfo.ActorSign);
			int defenseSlotAddRatio = GodDemonUIUtil.GetDefenseSlotAddRatio(p1, p2);
			m_daddValueTxt.text = GodDemonUIUtil.GetPercentValue(defenseSlotAddRatio);
		}
	}

	public void UpdateView(int p1)
	{
		m_attackStateCtrl.SetToUIStateExtra("Empty");
		m_defenseStateCtrl.SetToUIStateExtra("Empty");
	}
}
