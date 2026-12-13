using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoLevelUpUIController : UIControllerBase
{
	private enum NewReward
	{
		Skill,
		FuMo,
		FuMoSlot
	}

	private int m_fabaoId;

	private SpineActor m_fabaoSpine;

	private List<GameObject> m_newObjs = new List<GameObject>(3);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./Detail/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/LevelUp/Level1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftLevelTxt;

	[AutoBind("./Detail/LevelUp/Level2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightLevelTxt;

	[AutoBind("./Detail/Reward/RewardItem/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNumTxt;

	[AutoBind("./Detail/Reward/RewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItem;

	[AutoBind("./Detail/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newRewardRoot;

	[AutoBind("./Detail/Reward/RewardNew", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newRewardPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_newRewardPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		if ((bool)m_fabaoSpine)
		{
			Object.Destroy(m_fabaoSpine.gameObject);
		}
		m_fabaoSpine = null;
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int _1, int _1, int _1)
	{
		RefreshFaBaoInfo(_1, _1);
		RefreshLevelInfo(_1, _1, _1);
	}

	private void RefreshFaBaoInfo(int _1, int _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
		if (configDataFaBaoInfo != null)
		{
			m_nameTxt.text = ConfigDataUtils._0024kGb(configDataFaBaoInfo.NameStrKey);
			if (m_fabaoSpine != null)
			{
				if (m_fabaoId != _1)
				{
					Object.Destroy(m_fabaoSpine.gameObject);
					m_fabaoSpine = FaBaoUtility.CreateSpine(configDataFaBaoInfo.Spine, m_spineDummy);
				}
			}
			else
			{
				m_fabaoSpine = FaBaoUtility.CreateSpine(configDataFaBaoInfo.Spine, m_spineDummy);
			}
			m_fabaoId = _1;
		}
		else
		{
			m_nameTxt.text = "";
			if (m_fabaoSpine != null)
			{
				Object.Destroy(m_fabaoSpine.gameObject);
				m_fabaoSpine = null;
			}
		}
	}

	private void RefreshLevelInfo(int _1, int _1, int _1)
	{
		m_leftLevelTxt.text = UIUtility.GetComplexChineseNumber(_1);
		m_rightLevelTxt.text = UIUtility.GetComplexChineseNumber(_1);
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = FaBaoUtility.GetFaBaoLevelConfig(_1, _1);
		ConfigDataFaBaoLevelInfo faBaoLevelConfig2 = FaBaoUtility.GetFaBaoLevelConfig(_1, _1);
		if (faBaoLevelConfig2 != null)
		{
			m_rewardNumTxt.text = "+" + faBaoLevelConfig2.SkillPointByForge;
			m_rewardItem.SetActiveSafely(faBaoLevelConfig2.SkillPointByForge > 0);
		}
		else
		{
			m_rewardNumTxt.text = "+";
		}
		int i = 0;
		if (faBaoLevelConfig != null && faBaoLevelConfig2 != null)
		{
			if (faBaoLevelConfig.SkillGroup != faBaoLevelConfig2.SkillGroup)
			{
				SetNewReward(GetOrCreateNewReward(i++), NewReward.Skill);
			}
			if (faBaoLevelConfig.EnchantGroup != faBaoLevelConfig2.EnchantGroup || faBaoLevelConfig.EnchantBufIds.Count != faBaoLevelConfig2.EnchantBufIds.Count)
			{
				SetNewReward(GetOrCreateNewReward(i++), NewReward.FuMo);
			}
			if (IsUnlockNewFuMoSlot(_1, _1, _1))
			{
				SetNewReward(GetOrCreateNewReward(i++), NewReward.FuMoSlot);
			}
		}
		for (; i < m_newObjs.Count; i++)
		{
			m_newObjs.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	private bool IsUnlockNewFuMoSlot(int _1, int _1, int _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
		if (configDataFaBaoInfo == null || configDataFaBaoInfo.EnchantSlots == null || configDataFaBaoInfo.EnchantSlots.Count < 1)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataFaBaoEnchantSlotInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoEnchantSlotInfo())
		{
			if (item.Value.FaBaoLevel == _1 && configDataFaBaoInfo.EnchantSlots.Contains(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	private void SetNewReward(GameObject _1, NewReward _1)
	{
		if (!(_1 == null))
		{
			switch (_1)
			{
			case NewReward.Skill:
				_1.transform.Find("Text").GetComponent<Text>().text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FaBaoLevelUpGetNewSkill);
				break;
			case NewReward.FuMo:
				_1.transform.Find("Text").GetComponent<Text>().text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FaBaoLevelUpGetNewFuMoBuff);
				break;
			case NewReward.FuMoSlot:
				_1.transform.Find("Text").GetComponent<Text>().text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FaBaoLevelUpGetNewFuMoSlot);
				break;
			}
		}
	}

	private GameObject GetOrCreateNewReward(int _1)
	{
		if (_1 < m_newObjs.Count)
		{
			m_newObjs.get_Item(_1).SetActiveSafely(_1: true);
			return m_newObjs.get_Item(_1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_newRewardPrefab, m_newRewardRoot.transform);
		m_newObjs.Add(gameObject);
		gameObject.SetActiveSafely(_1: true);
		return gameObject;
	}
}
