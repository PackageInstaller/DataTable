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

	public void Init(bool _1)
	{
		if (_1)
		{
			m_contentTxt = transform.Find("ScrollView/Viewport/Content/Text").GetComponent<Text>();
		}
		else
		{
			m_contentTxt = transform.Find("Text").GetComponent<Text>();
		}
	}

	public void RefreshForList(int _1, ISBSectHuanShouCrystalInstance _1)
	{
		m_index = _1;
		if (_1 != null && _1._0024jme())
		{
			int crystalCiTiaoSlotUnlockNeedStage = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(_1);
			List<SBSectHuanShouCrystalTermInfo> list = _1._0024Jme();
			bool flag = list != null && list.Count > _1;
			bool flag2 = _1._0024hme() >= _1;
			m_rarityImg.transform.parent.SetActiveSafely(flag);
			m_selectBtn.SetActiveSafely(flag & flag2);
			if (flag)
			{
				SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo = list.get_Item(_1);
				SetRarity(sBSectHuanShouCrystalTermInfo.Rarity);
				if (flag2)
				{
					m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo);
				}
				else
				{
					m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo) + "\n" + string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg10), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
				}
			}
			else
			{
				m_contentTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage));
			}
		}
		else
		{
			int crystalCiTiaoSlotUnlockNeedStage2 = HuanShouUtils.GetCrystalCiTiaoSlotUnlockNeedStage(_1);
			List<SBSectHuanShouCrystalTermInfo> list2 = _1?._0024Jme();
			bool flag3 = _1 != null && _1._0024hme() + 1 >= crystalCiTiaoSlotUnlockNeedStage2;
			m_rarityImg.transform.parent.SetActiveSafely(flag3);
			m_selectBtn.SetActiveSafely(flag3);
			if (flag3)
			{
				SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo2 = ((list2 != null && list2.Count > _1) ? list2.get_Item(_1) : null);
				SetRarity(sBSectHuanShouCrystalTermInfo2?.Rarity ?? SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1);
				m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(sBSectHuanShouCrystalTermInfo2);
			}
			else
			{
				m_contentTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg7), UIUtility.GetComplexChineseNumber(crystalCiTiaoSlotUnlockNeedStage2));
			}
		}
	}

	public void RefreshForSmelting(int _1, bool _1, SBSectHuanShouCrystalTermInfo _1)
	{
		m_index = _1;
		SetTermGroup((SBSectHuanShouCrystalTermGroupType)_1);
		m_selectBtn.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			SetRarity(_1.Rarity);
			m_contentTxt.text = HuanShouUtils.GetCrystalCiTiaoDesc(_1);
		}
		else
		{
			SetRarity(SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1);
			m_contentTxt.text = "empty";
		}
	}

	public void SetSelect(bool _1)
	{
		if (m_selectBtn.gameObject.activeSelf)
		{
			m_selectBtnStateCtrl.SetToUIStateExtra(_1 ? "Selected" : "Unselected", true);
		}
	}

	private void SetTermGroup(SBSectHuanShouCrystalTermGroupType _1)
	{
		if (!(m_qualityStateCtrl == null))
		{
			switch (_1)
			{
			case SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic:
				m_qualityStateCtrl.SetToUIStateExtra("Basic", true, false);
				break;
			case SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Better:
				m_qualityStateCtrl.SetToUIStateExtra("Advanced", true, false);
				break;
			case SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Advanced:
				m_qualityStateCtrl.SetToUIStateExtra("HighLevel", true, false);
				break;
			}
		}
	}

	private void SetRarity(SBSectHuanShouCrystalTermRarity _1)
	{
		HuanShouUtils.SetRareImg(m_rarityImg, _1);
	}

	private void OnSelectBtnClick(UIControllerBase _1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(this);
		}
	}
}
