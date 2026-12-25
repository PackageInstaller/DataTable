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

	public void SetAffixInfo(int p1, int p2, BuddhaParameterComp p3)
	{
		SetAffixData(p1, p2, p3);
		UpdateState(p3);
	}

	public void SetAffixInfoForTipUI(int p1, int p2, BuddhaParameterComp p3)
	{
		m_levelId = p2;
		m_affixId = p1;
		bool flag = BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId);
		if (flag)
		{
			m_diffcultScoreTxt.text = BuddhaHelper._0024AoB(p2, p1).ToString();
		}
		if (BuddhaUIUtil.IsNewUI(m_levelId))
		{
			BuddhaUIUtil.IsAffixSuffix(m_affixId);
			bool flag2 = null == p3 || p3.IsAffixUnlockDepend(m_affixId);
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
			ConfigDataBuddhaCityInfo buddhaCityConfig = BuddhaUIUtil.GetBuddhaCityConfig(m_levelId);
			ConfigDataBuddhaAffixEffectGroupInfo configDataBuddhaAffixEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixEffectGroupInfo(buddhaCityConfig.AffixEffectGroup);
			string p4 = ((!flag2) ? configDataBuddhaAffixEffectGroupInfo.HiddenImage : configDataBuddhaAffixInfo.Icon);
			string p5;
			if (flag2)
			{
				p5 = (flag ? configDataBuddhaAffixEffectGroupInfo.DebufBgImage : configDataBuddhaAffixEffectGroupInfo.BufBgImage);
			}
			else
			{
				p5 = configDataBuddhaAffixEffectGroupInfo.HiddenBgImage;
			}
			m_icon.SetSpriteSafely(AssetUtility.GetSprite(p4));
			m_bgImage.SetSpriteSafely(AssetUtility.GetSprite(p5));
			string p6 = ((!flag || !flag2) ? "Buff" : "Debuff");
			if (null != m_typeStateCtrl)
			{
				m_typeStateCtrl.SetToUIStateExtra(p6);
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

	public void UpdateState(BuddhaParameterComp p1)
	{
		if (BuddhaUIUtil.IsNewUI(m_levelId))
		{
			UpdateStateVersionNew(p1);
		}
		else
		{
			UpdateStateVersionOld(p1);
		}
	}

	private void SetAffixData(int p1, int p2, BuddhaParameterComp p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p1);
		if (configDataBuddhaAffixInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		m_levelId = p2;
		m_affixId = p1;
		bool flag = BuddhaUIUtil.IsAffixUnLock(m_levelId, m_affixId);
		if (BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId))
		{
			m_diffcultScoreTxt.text = BuddhaHelper._0024AoB(p2, p1).ToString();
		}
		if (!flag)
		{
			if (configDataBuddhaAffixInfo.Price > 0)
			{
				m_buffSupportTxt.text = configDataBuddhaAffixInfo.Price.ToString();
			}
			else
			{
				m_difficultLockTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuddhaTips5), configDataBuddhaAffixInfo.UnlockScore);
			}
		}
	}

	private void UpdateStateVersionOld(BuddhaParameterComp p1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
		m_icon.SetSpriteSafely(AssetUtility.GetSprite(configDataBuddhaAffixInfo.Icon));
		bool flag = BuddhaUIUtil.IsAffixUnLock(m_levelId, m_affixId);
		bool flag2 = BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId);
		bool flag3 = null != p1 && p1.ExistMutexAffix(m_affixId);
		bool num = null != p1 && p1.selectAffixIds.Contains(m_affixId);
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
			m_stateCtrl.SetToUIStateExtra(text, p2: false, p3: false);
		}
	}

	private void UpdateStateVersionNew(BuddhaParameterComp p1)
	{
		bool flag = BuddhaUIUtil.IsAffixUnLock(m_levelId, m_affixId);
		bool flag2 = BuddhaUIUtil.isEnemyAffix(m_levelId, m_affixId);
		bool flag3 = BuddhaUIUtil.IsAffixPrefix(m_affixId);
		bool flag4 = BuddhaUIUtil.IsAffixSuffix(m_affixId);
		bool flag5 = null == p1 || p1.IsAffixUnlockDepend(m_affixId);
		bool flag6 = null != p1 && p1.ExistMutexAffix(m_affixId);
		bool flag7 = null != p1 && p1.selectAffixIds.Contains(m_affixId);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(m_affixId);
		ConfigDataBuddhaCityInfo buddhaCityConfig = BuddhaUIUtil.GetBuddhaCityConfig(m_levelId);
		ConfigDataBuddhaAffixEffectGroupInfo configDataBuddhaAffixEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixEffectGroupInfo(buddhaCityConfig.AffixEffectGroup);
		string p2 = ((!flag5) ? configDataBuddhaAffixEffectGroupInfo.HiddenImage : configDataBuddhaAffixInfo.Icon);
		string p3;
		if (flag5)
		{
			if (flag7)
			{
				if (flag2)
				{
					p3 = (flag4 ? configDataBuddhaAffixEffectGroupInfo.DebufSuffixSelectBgImage : configDataBuddhaAffixEffectGroupInfo.DebufSelectBgImage);
				}
				else
				{
					p3 = (flag4 ? configDataBuddhaAffixEffectGroupInfo.BufSuffixSelectBgImage : configDataBuddhaAffixEffectGroupInfo.BufSelectBgImage);
				}
			}
			else if (flag2)
			{
				p3 = (flag3 ? configDataBuddhaAffixEffectGroupInfo.DebufPrefixBgImage : configDataBuddhaAffixEffectGroupInfo.DebufBgImage);
			}
			else
			{
				p3 = (flag3 ? configDataBuddhaAffixEffectGroupInfo.BufPrefixBgImage : configDataBuddhaAffixEffectGroupInfo.BufBgImage);
			}
		}
		else
		{
			p3 = configDataBuddhaAffixEffectGroupInfo.HiddenBgImage;
		}
		m_icon.SetSpriteSafely(AssetUtility.GetSprite(p2));
		m_bgImage.SetSpriteSafely(AssetUtility.GetSprite(p3));
		string p4 = ((!flag2 || !flag5) ? "Buff" : "Debuff");
		if (null != m_typeStateCtrl)
		{
			m_typeStateCtrl.SetToUIStateExtra(p4);
		}
		string p5;
		if (flag5)
		{
			if (flag)
			{
				p5 = ((!flag6) ? "Normal" : "Mutex");
			}
			else
			{
				p5 = (flag2 ? "DebuffLock" : "BuffLock");
			}
		}
		else
		{
			p5 = "Normal";
		}
		if (null != m_stateCtrl)
		{
			m_stateCtrl.SetToUIStateExtra(p5);
		}
		if (flag5)
		{
			if (flag7)
			{
				if (flag2)
				{
					p5 = (flag4 ? "DebuffSuffixSelect" : "DebuffSelect");
				}
				else
				{
					p5 = (flag4 ? "BuffSuffixSelect" : "BuffSelect");
				}
			}
			else if (flag2)
			{
				if (flag3)
				{
					p5 = "DebuffPrefix";
				}
				else
				{
					p5 = (flag4 ? "DebuffNotice" : "Debuff");
				}
			}
			else if (flag4)
			{
				p5 = "BuffPrefix";
			}
			else
			{
				p5 = (flag4 ? "BuffNotice" : "Buff");
			}
		}
		else
		{
			p5 = (flag2 ? "Debuff" : "Buff");
		}
		if (null != m_iconStateCtrl)
		{
			m_iconStateCtrl.SetToUIStateExtra(p5);
		}
	}
}
