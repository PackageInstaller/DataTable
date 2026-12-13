using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaAffixItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./BuffBgImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_bgImage;

	[AutoBind("./TypeState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./IconState", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_iconStateCtrl;

	[AutoBind("./DebuffLevelImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_diffcultScoreTxt;

	[AutoBind("./BuffLockGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffSupportTxt;

	[AutoBind("./BuffLockText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultLockTxt;

	public int m_affixId { get; private set; }

	public int m_levelId { get; private set; }

	public void SetAffixInfo(int _1, int _1, BuddhaParameterComp _1)
	{
		SetAffixData(_1, _1, _1);
		UpdateState(_1);
	}

	public void SetAffixInfoForTipUI(int _1, int _1, BuddhaParameterComp _1)
	{
		m_levelId = _1;
		m_affixId = _1;
		bool flag = BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId);
		if (flag)
		{
			m_diffcultScoreTxt.text = BuddhaHelper._0024tmB(_1, _1).ToString();
		}
		if (BuddhaUIUtil.IsNewUI(m_levelId))
		{
			BuddhaUIUtil.IsAffixSuffix(m_affixId);
			bool flag2 = null == _1 || _1.IsAffixUnlockDepend(m_affixId);
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
			ConfigDataBuddhaCityInfo buddhaCityConfig = BuddhaUIUtil.GetBuddhaCityConfig(m_levelId);
			ConfigDataBuddhaAffixEffectGroupInfo configDataBuddhaAffixEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixEffectGroupInfo(buddhaCityConfig.AffixEffectGroup);
			string text = ((!flag2) ? configDataBuddhaAffixEffectGroupInfo.HiddenImage : configDataBuddhaAffixInfo.Icon);
			string text2;
			if (flag2)
			{
				text2 = (flag ? configDataBuddhaAffixEffectGroupInfo.DebufBgImage : configDataBuddhaAffixEffectGroupInfo.BufBgImage);
			}
			else
			{
				text2 = configDataBuddhaAffixEffectGroupInfo.HiddenBgImage;
			}
			m_icon.SetSpriteSafely(AssetUtility.GetSprite(text));
			m_bgImage.SetSpriteSafely(AssetUtility.GetSprite(text2));
			string text3 = ((!flag || !flag2) ? "Buff" : "Debuff");
			if (null != m_typeStateCtrl)
			{
				m_typeStateCtrl.SetToUIStateExtra(text3);
			}
			if (null != m_iconStateCtrl)
			{
				m_iconStateCtrl.SetToUIStateExtra((!flag) ? "Buff" : "Debuff");
			}
			if (null != m_stateCtrl)
			{
				m_stateCtrl.SetToUIStateExtra("Normal");
			}
		}
		else
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
			m_icon.SetSpriteSafely(AssetUtility.GetSprite(configDataBuddhaAffixInfo2.Icon));
			m_stateCtrl.SetToUIStateExtra(flag ? "Debuff" : "Buff");
		}
	}

	public void UpdateState(BuddhaParameterComp _1)
	{
		if (BuddhaUIUtil.IsNewUI(m_levelId))
		{
			UpdateStateVersionNew(_1);
		}
		else
		{
			UpdateStateVersionOld(_1);
		}
	}

	private void SetAffixData(int _1, int _1, BuddhaParameterComp _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		m_levelId = _1;
		m_affixId = _1;
		bool flag = BuddhaUIUtil.IsAffixUnLock(m_levelId, m_affixId);
		if (BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId))
		{
			m_diffcultScoreTxt.text = BuddhaHelper._0024tmB(_1, _1).ToString();
		}
		if (!flag)
		{
			if (configDataBuddhaAffixInfo.Price > 0)
			{
				m_buffSupportTxt.text = configDataBuddhaAffixInfo.Price.ToString();
			}
			else
			{
				m_difficultLockTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BuddhaTips5), configDataBuddhaAffixInfo.UnlockScore);
			}
		}
	}

	private void UpdateStateVersionOld(BuddhaParameterComp _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
		m_icon.SetSpriteSafely(AssetUtility.GetSprite(configDataBuddhaAffixInfo.Icon));
		bool flag = BuddhaUIUtil.IsAffixUnLock(m_levelId, m_affixId);
		bool flag2 = BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId);
		bool flag3 = null != _1 && _1.ExistMutexAffix(m_affixId);
		bool num = null != _1 && _1.selectAffixIds.Contains(m_affixId);
		string text;
		if (flag2)
		{
			if (flag)
			{
				text = (flag3 ? "DebuffMutex" : "Debuff");
			}
			else
			{
				text = "DebuffLock";
			}
		}
		else if (flag)
		{
			text = (flag3 ? "BuffMutex" : "Buff");
		}
		else
		{
			text = "BuffLock";
		}
		if (num)
		{
			text = (flag2 ? "DebuffSelect" : "BuffSelect");
		}
		else
		{
			text = text;
		}
		if (!m_stateCtrl.CheckCurrentUIState(text))
		{
			m_stateCtrl.SetToUIStateExtra(text, false, false);
		}
	}

	private void UpdateStateVersionNew(BuddhaParameterComp _1)
	{
		bool flag = BuddhaUIUtil.IsAffixUnLock(m_levelId, m_affixId);
		bool flag2 = BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId);
		bool flag3 = BuddhaUIUtil.IsAffixPrefix(m_affixId);
		bool flag4 = BuddhaUIUtil.IsAffixSuffix(m_affixId);
		bool flag5 = null == _1 || _1.IsAffixUnlockDepend(m_affixId);
		bool flag6 = null != _1 && _1.ExistMutexAffix(m_affixId);
		bool flag7 = null != _1 && _1.selectAffixIds.Contains(m_affixId);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
		ConfigDataBuddhaCityInfo buddhaCityConfig = BuddhaUIUtil.GetBuddhaCityConfig(m_levelId);
		ConfigDataBuddhaAffixEffectGroupInfo configDataBuddhaAffixEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixEffectGroupInfo(buddhaCityConfig.AffixEffectGroup);
		string text = ((!flag5) ? configDataBuddhaAffixEffectGroupInfo.HiddenImage : configDataBuddhaAffixInfo.Icon);
		string text2;
		if (flag5)
		{
			if (flag7)
			{
				if (flag2)
				{
					text2 = (flag4 ? configDataBuddhaAffixEffectGroupInfo.DebufSuffixSelectBgImage : configDataBuddhaAffixEffectGroupInfo.DebufSelectBgImage);
				}
				else
				{
					text2 = (flag4 ? configDataBuddhaAffixEffectGroupInfo.BufSuffixSelectBgImage : configDataBuddhaAffixEffectGroupInfo.BufSelectBgImage);
				}
			}
			else if (flag2)
			{
				text2 = (flag3 ? configDataBuddhaAffixEffectGroupInfo.DebufPrefixBgImage : configDataBuddhaAffixEffectGroupInfo.DebufBgImage);
			}
			else
			{
				text2 = (flag3 ? configDataBuddhaAffixEffectGroupInfo.BufPrefixBgImage : configDataBuddhaAffixEffectGroupInfo.BufBgImage);
			}
		}
		else
		{
			text2 = configDataBuddhaAffixEffectGroupInfo.HiddenBgImage;
		}
		m_icon.SetSpriteSafely(AssetUtility.GetSprite(text));
		m_bgImage.SetSpriteSafely(AssetUtility.GetSprite(text2));
		string text3 = ((!flag2 || !flag5) ? "Buff" : "Debuff");
		if (null != m_typeStateCtrl)
		{
			m_typeStateCtrl.SetToUIStateExtra(text3);
		}
		string text4;
		if (flag5)
		{
			if (flag)
			{
				text4 = ((!flag6) ? "Normal" : "Mutex");
			}
			else
			{
				text4 = (flag2 ? "DebuffLock" : "BuffLock");
			}
		}
		else
		{
			text4 = "Normal";
		}
		if (null != m_stateCtrl)
		{
			m_stateCtrl.SetToUIStateExtra(text4);
		}
		if (flag5)
		{
			if (flag7)
			{
				if (flag2)
				{
					text4 = (flag4 ? "DebuffSuffixSelect" : "DebuffSelect");
				}
				else
				{
					text4 = (flag4 ? "BuffSuffixSelect" : "BuffSelect");
				}
			}
			else if (flag2)
			{
				if (flag3)
				{
					text4 = "DebuffPrefix";
				}
				else
				{
					text4 = (flag4 ? "DebuffNotice" : "Debuff");
				}
			}
			else if (flag4)
			{
				text4 = "BuffPrefix";
			}
			else
			{
				text4 = (flag4 ? "BuffNotice" : "Buff");
			}
		}
		else
		{
			text4 = (flag2 ? "Debuff" : "Buff");
		}
		if (null != m_iconStateCtrl)
		{
			m_iconStateCtrl.SetToUIStateExtra(text4);
		}
	}
}
