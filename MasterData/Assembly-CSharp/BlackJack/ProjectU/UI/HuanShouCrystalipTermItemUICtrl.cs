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

	public void ShowItem(int _1, SBSectHuanShouCrystalTermInfo _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 != null)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(_1.TermType);
			if (configDataSBSectHuanShouCrystalTermInfo == null)
			{
				Debug.LogErrorFormat("termInfo == null, SBSectHuanShouCrystalTermInfo.SlotIdx = {0}, termType = {1}", _1.SlotIdx, _1.TermType);
			}
			if (configDataSBSectHuanShouCrystalTermInfo != null && configDataSBSectHuanShouCrystalTermInfo.m_rarity2EffectDict.TryGetValue(_1.Rarity, out var value))
			{
				m_effectDescText.text = ConfigDataUtils._0024MGb(value.DescStrKey);
				HuanShouUtils.SetRareImg(m_rarityImage, _1.Rarity);
				bool flag = _1._0024Kme(_1.SlotIdx);
				m_mainStateController.SetToUIStateExtra(flag ? "Normal" : "Gray");
				m_lockTipObj.SetActiveSafely(!flag);
				m_titleObj.SetActiveSafely(_1: false);
				if (!flag)
				{
					m_lockTipText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HuanShouCrystalTermUnlockTip), UIUtility.GetComplexChineseNumber(_1.SlotIdx));
				}
			}
		}
		else
		{
			m_mainStateController.SetActiveSafely(_1: false);
			m_lockTipObj.SetActiveSafely(_1: true);
			m_titleObj.SetActiveSafely(_1: true);
			int crystalCiTiaoSlotUnlockNeedStage = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(_1);
			m_lockTipText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
