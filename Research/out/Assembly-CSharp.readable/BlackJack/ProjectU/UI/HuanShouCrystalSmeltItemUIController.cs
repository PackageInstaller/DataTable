using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalSmeltItemUIController : UIControllerBase
{
	private int m_index;

	[AutoBind("./QualityGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_qualityStateCtrl;

	[AutoBind("./TitleIconImage/QualityFontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImg;

	public Text m_contentTxt;

	[AutoBind("./SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectBtnStateCtrl;

	public int index => m_index;

	public event Action<HuanShouCrystalSmeltItemUIController> EventOnSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_selectBtn", OnSelectBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSelect = null;
	}

	public void Init(bool p1)
	{
		if (p1)
		{
			m_contentTxt = transform.Find("ScrollView/Viewport/Content/Text").GetComponent<Text>();
		}
		else
		{
			m_contentTxt = transform.Find("Text").GetComponent<Text>();
		}
	}

	public void RefreshForList(int p1, ISBSectHuanShouCrystalInstance p2)
	{
		m_index = p1;
		if (p2 != null && p2._0024yne())
		{
			int crystalCiTiaoSlotUnlockNeedStage = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(p1);
			List<SBSectHuanShouCrystalTermInfo> list = p2._0024Yne();
			bool flag = list != null && list.Count > p1;
			bool flag2 = p2._0024wne() >= p1;
			m_rarityImg.transform.parent.SetActiveSafely(flag);
			m_selectBtn.SetActiveSafely(flag & flag2);
			if (flag)
			{
				SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = list.get_Item(p1);
				SetRarity(sBSectHuanShouCrystalTermInfo.Rarity);
				if (flag2)
				{
					m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo);
				}
				else
				{
					m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo) + "\n" + string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg10), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
				}
			}
			else
			{
				m_contentTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
			}
		}
		else
		{
			int crystalCiTiaoSlotUnlockNeedStage2 = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(p1);
			List<SBSectHuanShouCrystalTermInfo> list2 = p2?._0024Yne();
			bool flag3 = p2 != null && p2._0024wne() + 1 >= crystalCiTiaoSlotUnlockNeedStage2;
			m_rarityImg.transform.parent.SetActiveSafely(flag3);
			m_selectBtn.SetActiveSafely(flag3);
			if (flag3)
			{
				SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo2 = ((list2 != null && list2.Count > p1) ? list2.get_Item(p1) : null);
				SetRarity(sBSectHuanShouCrystalTermInfo2?.Rarity ?? SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1);
				m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo2);
			}
			else
			{
				m_contentTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage2));
			}
		}
	}

	public void RefreshForSmelting(int p1, bool p2, SBSectHuanShouCrystalTermInfo p3)
	{
		m_index = p1;
		SetTermGroup((SBSectHuanShouCrystalTermGroupType)p1);
		m_selectBtn.SetActiveSafely(p2: false);
		if (p3 != null)
		{
			SetRarity(p3.Rarity);
			m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(p3);
		}
		else
		{
			SetRarity(SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1);
			m_contentTxt.text = "empty";
		}
	}

	public void SetSelect(bool p1)
	{
		if (m_selectBtn.gameObject.activeSelf)
		{
			m_selectBtnStateCtrl.SetToUIStateExtra(p1 ? "Selected" : "Unselected", p2: true);
		}
	}

	private void SetTermGroup(SBSectHuanShouCrystalTermGroupType p1)
	{
		if (!(m_qualityStateCtrl == null))
		{
			switch (p1)
			{
			case SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic:
				m_qualityStateCtrl.SetToUIStateExtra("Basic", p2: true, p3: false);
				break;
			case SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Better:
				m_qualityStateCtrl.SetToUIStateExtra("Advanced", p2: true, p3: false);
				break;
			case SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Advanced:
				m_qualityStateCtrl.SetToUIStateExtra("HighLevel", p2: true, p3: false);
				break;
			}
		}
	}

	private void SetRarity(SBSectHuanShouCrystalTermRarity p1)
	{
		HuanShouUtils.SetRareImg(m_rarityImg, p1);
	}

	private void OnSelectBtnClick(UIControllerBase p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(this);
		}
	}
}
