using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouAbilityItemUIController : UIControllerBase
{
	[AutoBind("./TitleIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityStateCtrl;

	[AutoBind("./TitleIconImage/QualityFontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentTxtStateCtrl;

	[AutoBind("./DiamondImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_diamond;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void Refresh(int _1, ISBSectHuanShouCrystalInstance _1)
	{
		if (_1 != null && _1._0024xFe())
		{
			int crystalCiTiaoSlotUnlockNeedStage = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(_1);
			List<SBSectHuanShouCrystalTermInfo> list = _1._0024XFe();
			bool flag = list != null && list.Count > _1;
			bool flag2 = _1._0024vFe() >= _1;
			m_rarityStateCtrl.SetActiveSafely(flag);
			m_diamond.SetActiveSafely(!flag);
			if (flag)
			{
				SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = list.get_Item(_1);
				SetRarity(sBSectHuanShouCrystalTermInfo?.Rarity ?? SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1);
				if (flag2)
				{
					m_rarityStateCtrl.SetToUIStateExtra("Normal", true, false);
					m_contentTxtStateCtrl.SetToUIStateExtra("Normal", true);
					m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo);
				}
				else
				{
					m_rarityStateCtrl.SetToUIStateExtra("Grey", true, false);
					m_contentTxtStateCtrl.SetToUIStateExtra("Grey", true);
					m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo) + "\n" + string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg10), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
				}
			}
			else
			{
				m_contentTxtStateCtrl.SetToUIStateExtra("Grey", true);
				m_contentTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
			}
		}
		else
		{
			int crystalCiTiaoSlotUnlockNeedStage2 = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(_1);
			List<SBSectHuanShouCrystalTermInfo> list2 = _1?._0024XFe();
			bool flag3 = _1 != null && _1._0024vFe() + 1 >= crystalCiTiaoSlotUnlockNeedStage2;
			m_rarityStateCtrl.SetActiveSafely(flag3);
			m_diamond.SetActiveSafely(!flag3);
			if (flag3)
			{
				SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo2 = ((list2 != null && list2.Count > _1) ? list2.get_Item(_1) : null);
				SetRarity(sBSectHuanShouCrystalTermInfo2?.Rarity ?? SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1);
				m_rarityStateCtrl.SetToUIStateExtra("Normal", true);
				m_contentTxtStateCtrl.SetToUIStateExtra("Normal", true);
				m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo2);
			}
			else
			{
				m_contentTxtStateCtrl.SetToUIStateExtra("Grey", true);
				m_contentTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage2));
			}
		}
	}

	private void SetRarity(SBSectHuanShouCrystalTermRarity _1)
	{
		HuanShouUtils.SetRareImg(m_rarityImg, _1);
	}
}
