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
		m_newRewardPrefab.SetActiveSafely(p2: false);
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

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int p1, int p2, int p3)
	{
		RefreshFaBaoInfo(p1, p3);
		RefreshLevelInfo(p1, p2, p3);
	}

	private void RefreshFaBaoInfo(int p1, int p2)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1);
		if (configDataFaBaoInfo != null)
		{
			m_nameTxt.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
			if (m_fabaoSpine != null)
			{
				if (m_fabaoId != p1)
				{
					Object.Destroy(m_fabaoSpine.gameObject);
					m_fabaoSpine = FaBaoUtility.CreateSpine(configDataFaBaoInfo.Spine, m_spineDummy);
				}
			}
			else
			{
				m_fabaoSpine = FaBaoUtility.CreateSpine(configDataFaBaoInfo.Spine, m_spineDummy);
			}
			m_fabaoId = p1;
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

	private void RefreshLevelInfo(int p1, int p2, int p3)
	{
		m_leftLevelTxt.text = UIUtility.GetComplexChineseNumber(p2);
		m_rightLevelTxt.text = UIUtility.GetComplexChineseNumber(p3);
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = FaBaoUtility.GetFaBaoLevelConfig(p1, p2);
		ConfigDataFaBaoLevelInfo faBaoLevelConfig2 = FaBaoUtility.GetFaBaoLevelConfig(p1, p3);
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
			if (IsUnlockNewFuMoSlot(p1, p2, p3))
			{
				SetNewReward(GetOrCreateNewReward(i++), NewReward.FuMoSlot);
			}
		}
		for (; i < m_newObjs.Count; i++)
		{
			m_newObjs.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	private bool IsUnlockNewFuMoSlot(int p1, int p2, int p3)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1);
		if (configDataFaBaoInfo == null || configDataFaBaoInfo.EnchantSlots == null || configDataFaBaoInfo.EnchantSlots.Count < 1)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataFaBaoEnchantSlotInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoEnchantSlotInfo())
		{
			if (item.Value.FaBaoLevel == p3 && configDataFaBaoInfo.EnchantSlots.Contains(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	private void SetNewReward(GameObject p1, NewReward p2)
	{
		if (!(p1 == null))
		{
			switch (p2)
			{
			case NewReward.Skill:
				p1.transform.Find("Text").GetComponent<Text>().text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoLevelUpGetNewSkill);
				break;
			case NewReward.FuMo:
				p1.transform.Find("Text").GetComponent<Text>().text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoLevelUpGetNewFuMoBuff);
				break;
			case NewReward.FuMoSlot:
				p1.transform.Find("Text").GetComponent<Text>().text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FaBaoLevelUpGetNewFuMoSlot);
				break;
			}
		}
	}

	private GameObject GetOrCreateNewReward(int p1)
	{
		if (p1 < m_newObjs.Count)
		{
			m_newObjs.get_Item(p1).SetActiveSafely(p2: true);
			return m_newObjs.get_Item(p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_newRewardPrefab, m_newRewardRoot.transform);
		m_newObjs.Add(gameObject);
		gameObject.SetActiveSafely(p2: true);
		return gameObject;
	}
}
