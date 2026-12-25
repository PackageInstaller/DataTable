using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalipTermItemUICtrl : UIControllerBase
{
	[AutoBind("./VerbSSR", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./VerbSSR/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDescText;

	[AutoBind("./Verb/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockTipText;

	[AutoBind("./Verb", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockTipObj;

	[AutoBind("./VerbSSR/TitleIconImage/QualityFontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Verb/TitleIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleObj;

	public void ShowItem(int p1, SBSectHuanShouCrystalTermInfo p2, SBSectHuanShouCrystalInstance p3)
	{
		if (p2 != null)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(p2.TermType);
			if (configDataSBSectHuanShouCrystalTermInfo == null)
			{
				Debug.LogErrorFormat("termInfo == null, SBSectHuanShouCrystalTermInfo.SlotIdx = {0}, termType = {1}", p2.SlotIdx, p2.TermType);
			}
			if (configDataSBSectHuanShouCrystalTermInfo != null && configDataSBSectHuanShouCrystalTermInfo.m_rarity2EffectDict.TryGetValue(p2.Rarity, out var value))
			{
				m_effectDescText.text = ConfigDataUtils._0024Shb(value.DescStrKey);
				HuanShouUtils.SetRareImg(m_rarityImage, p2.Rarity);
				bool flag = p3._0024Zne(p2.SlotIdx);
				m_mainStateController.SetToUIStateExtra(flag ? "Normal" : "Gray");
				m_lockTipObj.SetActiveSafely(!flag);
				m_titleObj.SetActiveSafely(p2: false);
				if (!flag)
				{
					m_lockTipText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HuanShouCrystalTermUnlockTip), UIUtility.GetComplexChineseNumber(p2.SlotIdx));
				}
			}
		}
		else
		{
			m_mainStateController.SetActiveSafely(p2: false);
			m_lockTipObj.SetActiveSafely(p2: true);
			m_titleObj.SetActiveSafely(p2: true);
			int crystalCiTiaoSlotUnlockNeedStage = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(p1);
			m_lockTipText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
