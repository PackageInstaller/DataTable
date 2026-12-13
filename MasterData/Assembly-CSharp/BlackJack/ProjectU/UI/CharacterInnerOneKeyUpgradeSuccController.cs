using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterInnerOneKeyUpgradeSuccController : UIControllerBase
{
	private List<CommonPropertyInfo> m_propLst = new List<CommonPropertyInfo>();

	private List<InnerPowerSkillInfo> m_skillLst = new List<InnerPowerSkillInfo>();

	private int m_assitId;

	private int m_weaponLevel;

	private int m_propExLevel;

	private GameObjectPool<CharacterSkillItemUIController> m_skillPool = new GameObjectPool<CharacterSkillItemUIController>();

	private GameObjectPool<BattleAssistConditionBaseItemUIController> m_assistCondPool = new GameObjectPool<BattleAssistConditionBaseItemUIController>();

	private ConfigDataInnerPowerUnitInfo m_InnerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController FunCtrl;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/PassiveInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject PassiveInfo;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/PassiveInfo/InfoText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weapenTxt;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/PassiveInfo/InfoText1 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propexTxt;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/PropertyInfo/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject PropertyGroup;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/SkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_statusSkillGroup;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/SkillInfoSimple", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assitParent;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/SkillInfoSimple/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistName;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/SkillInfoSimple/BattleAsssitGroup/BattleAsssitIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assitIcon;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/SkillInfoSimple/ConditionContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./Detail/ScrollRect/Viewport/Content/SkillInfoSimple/ConditionContent/ConditionItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_conditionItem1;

	private event Action OnTipPanelClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_skillPool.Setup(asset, m_statusSkillGroup);
		m_conditionItem1.SetActiveSafely(_1: false);
		m_assistCondPool.Setup(m_conditionItem1, m_heroGroup);
		transform.Find("BackButtonImage").GetComponent<Button>().onClick.AddListener(() =>
		{
			StateCtrl.SetToUIStateExtra("Close");
			if (OnTipPanelClose != null)
			{
				OnTipPanelClose();
			}
		});
	}

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, ConfigDataInnerPowerUnitInfo _1, Action _1)
	{
		OnTipPanelClose = _1;
		gameObject.SetActiveSafely(_1: true);
		if (_1 == null)
		{
			return;
		}
		m_skillLst.Clear();
		m_propLst.Clear();
		m_assitId = 0;
		m_propExLevel = 0;
		m_weaponLevel = 0;
		UpdateResults(_1, _1, _1);
		CharacterUtil.ShowPropertyGroup(PropertyGroup, m_propLst);
		PassiveInfo.SetActiveSafely(m_weaponLevel > 0 || m_propExLevel > 0);
		m_weapenTxt.SetActiveSafely(m_weaponLevel > 0);
		m_weapenTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VarstrInfo_3), m_weaponLevel);
		m_propexTxt.SetActiveSafely(m_propExLevel > 0);
		string input = ConfigDataUtils._0024KGb(StringTableId.StringTableId_InnerPropertyExt);
		string pattern = "\\d";
		string text = Regex.Replace(input, pattern, m_propExLevel.ToString());
		m_propexTxt.text = text;
		m_skillPool.Deactive();
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		foreach (InnerPowerSkillInfo item in m_skillLst)
		{
			CreateOrGetSkillItemCtrl().ShowSkillItemInfo(item.Id, item.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, staticActor);
		}
		m_statusSkillGroup.SetActiveSafely(m_skillLst.Count > 0);
		m_assistCondPool.Deactive();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_assitId);
		if (configDataBattleAssistInfo != null)
		{
			if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
			{
				m_assitIcon.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			}
			m_assistName.text = ConfigDataUtils._0024kGb(configDataBattleAssistInfo.SceneNameStrKey);
			bool _2 = false;
			m_assistCondPool.Allocate(out _2).UpdateInfo(configDataBattleAssistInfo.EyeCharacter);
			ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
			if (configDataBattleAssistActiveCondGroupInfo != null)
			{
				foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
				{
					ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond);
					if (configDataBattleAssistActiveCondInfo != null)
					{
						m_assistCondPool.Allocate(out _2).UpdateInfo(configDataBattleAssistActiveCondInfo);
					}
				}
			}
		}
		m_assitParent.SetActiveSafely(m_assitId > 0);
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl()
	{
		bool  = false;
		return m_skillPool.Allocate(out );
	}

	private void UpdateResults(int _1, ConfigDataInnerPowerUnitInfo _1, ConfigDataInnerPowerUnitInfo _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(_1, _1);
		if (configDataInnerPowerInfo == null || _1 == null || _1 == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(innerPowerBranch))
		{
			return;
		}
		List<InnerPowerSkillInfo> list = new List<InnerPowerSkillInfo>(2);
		List<ConfigDataInnerPowerUnitInfo> list2 = configDataInnerPowerInfo.Branch2Units.get_Item(innerPowerBranch);
		for (int i = 0; i < list2.Count; i++)
		{
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = list2.get_Item(i);
			if (configDataInnerPowerUnitInfo.NeedCharLevel < _1.NeedCharLevel || configDataInnerPowerUnitInfo.NeedCharLevel > _1.NeedCharLevel)
			{
				continue;
			}
			InnerPowerSkillInfo innerSkill = CharacterInnerUIUtil.GetInnerSkill(_1, configDataInnerPowerUnitInfo);
			MergeProperties(configDataInnerPowerUnitInfo.Properties);
			if (configDataInnerPowerUnitInfo.UnitType == InnerPowerUnitType.InnerPowerUnitType_BattleAssist)
			{
				m_assitId = configDataInnerPowerUnitInfo.BattleAssistId;
			}
			else if (configDataInnerPowerUnitInfo.UnitType == InnerPowerUnitType.InnerPowerUnitType_PropertyExt)
			{
				m_propExLevel += 5;
			}
			else if (configDataInnerPowerUnitInfo.UnitType == InnerPowerUnitType.InnerPowerUnitType_WeaponLevel)
			{
				m_weaponLevel = Mathf.Max(m_weaponLevel, configDataInnerPowerUnitInfo.WeaponLevel);
			}
			else if (innerSkill != null)
			{
				m_skillLst.Add(innerSkill);
			}
			list.Clear();
			CharacterInnerUIUtil.GetInnerDSkill(_1, configDataInnerPowerUnitInfo, list);
			if (list.Count <= 0)
			{
				continue;
			}
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(_1);
			if (staticActor == null)
			{
				continue;
			}
			for (int j = 0; j < list.Count; j++)
			{
				InnerPowerSkillInfo innerPowerSkillInfo = list.get_Item(j);
				if ((innerPowerSkillInfo.Main <= 0 || staticActor._0024Shd(InnerPowerBranch.InnerPowerBranch_Main) >= innerPowerSkillInfo.Main) && (innerPowerSkillInfo.S1 <= 0 || staticActor._0024Shd(InnerPowerBranch.InnerPowerBranch_Support1) >= innerPowerSkillInfo.S1) && (innerPowerSkillInfo.S2 <= 0 || staticActor._0024Shd(InnerPowerBranch.InnerPowerBranch_Support2) >= innerPowerSkillInfo.S2))
				{
					m_skillLst.Add(innerPowerSkillInfo);
				}
			}
		}
	}

	private void MergeProperties(List<CommonPropertyInfo> _1)
	{
		if (_1 == null || _1.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			CommonPropertyInfo pro = _1.get_Item(i);
			CommonPropertyInfo commonPropertyInfo = m_propLst.Find((CommonPropertyInfo commonPropertyInfo2) => commonPropertyInfo2.Id == pro.Id);
			if (commonPropertyInfo != null)
			{
				commonPropertyInfo.Value += pro.Value;
			}
			else
			{
				m_propLst.Add(new CommonPropertyInfo(pro));
			}
		}
	}
}
