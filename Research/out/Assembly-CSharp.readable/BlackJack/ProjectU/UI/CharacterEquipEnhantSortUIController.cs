using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterEquipEnhantSortUIController : UIControllerBase
{
	public int mQualityFlag;

	public int mTagFlag;

	public List<CharacterEquipEnhantSortUIToggle> mTogglesQuality = new List<CharacterEquipEnhantSortUIToggle>();

	private CharacterEquipEnhantSortUIToggle mToggleAllQuality;

	public List<CharacterEquipEnhantSortUIToggle> mTogglesType = new List<CharacterEquipEnhantSortUIToggle>();

	private CharacterEquipEnhantSortUIToggle mToggleAllType;

	[AutoBind("./ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_toggleGroup;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantSortListPanel;

	public event Action EventOnConfirm;

	public event Action EventOnCancel;

	public void UpdateView(List<BagItem> p1)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i).m_type != ItemType.ItemType_EnchantmentScroll)
			{
				continue;
			}
			num |= 1 << (int)p1.get_Item(i).ItemConfig.Rarity;
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.get_Item(i).m_itemId);
			if (configDataEnchantmentScrollInfo != null)
			{
				for (int j = 0; j < configDataEnchantmentScrollInfo.TrinketType.Count; j++)
				{
					num2 |= 1 << (int)configDataEnchantmentScrollInfo.TrinketType.get_Item(j);
				}
			}
		}
		if (mQualityFlag == -1)
		{
			mToggleAllQuality.SetState(p1: true, p2: true);
		}
		for (int k = 0; k < mTogglesQuality.Count; k++)
		{
			int num3 = 1 << k + 2;
			bool p2 = mQualityFlag != -1 && (mQualityFlag & num3) != 0;
			if ((num & num3) != 0)
			{
				mTogglesQuality.get_Item(k).SetState(p1: true, p2);
			}
			else
			{
				mTogglesQuality.get_Item(k).SetState(p1: false, p2);
			}
		}
		if (mTagFlag == -1)
		{
			mToggleAllType.SetState(p1: true, p2: true);
		}
		for (int l = 0; l < mTogglesType.Count; l++)
		{
			int num4 = 1 << l + 1;
			bool p3 = mTagFlag != -1 && (mTagFlag & num4) != 0;
			if ((num2 & num4) != 0)
			{
				mTogglesType.get_Item(l).SetState(p1: true, p3);
			}
			else
			{
				mTogglesType.get_Item(l).SetState(p1: false, p3);
			}
		}
	}

	public void ResetToggleState()
	{
		mQualityFlag = -1;
		mTagFlag = -1;
		for (int i = 0; i < mTogglesQuality.Count; i++)
		{
			mTogglesQuality.get_Item(i).SetState(p1: true, p2: false);
		}
		for (int j = 0; j < mTogglesType.Count; j++)
		{
			mTogglesType.get_Item(j).SetState(p1: true, p2: false);
		}
		mToggleAllQuality.SetState(p1: true, p2: true);
		mToggleAllType.SetState(p1: true, p2: true);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmButton.onClick.AddListener(OnConfirmCb);
		m_closeButton.onClick.AddListener(OnCloseCb);
		InitToggle();
	}

	private void InitToggle()
	{
		mTogglesQuality.Clear();
		mTogglesType.Clear();
		int childCount = m_toggleGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			CharacterEquipEnhantSortUIToggle characterEquipEnhantSortUIToggle = new CharacterEquipEnhantSortUIToggle();
			characterEquipEnhantSortUIToggle.Create(m_toggleGroup.transform.GetChild(i).gameObject);
			if (i == 0)
			{
				mToggleAllQuality = characterEquipEnhantSortUIToggle;
				mToggleAllQuality.OnClickAction = OnToggleAllQuality;
			}
			else if (i == 4)
			{
				mToggleAllType = characterEquipEnhantSortUIToggle;
				mToggleAllType.OnClickAction = OnToggleAllType;
			}
			else if (i < 4)
			{
				characterEquipEnhantSortUIToggle.mIdx = mTogglesQuality.Count;
				characterEquipEnhantSortUIToggle.OnClickAction = OnToggleQualityChg;
				mTogglesQuality.Add(characterEquipEnhantSortUIToggle);
			}
			else
			{
				characterEquipEnhantSortUIToggle.mIdx = mTogglesType.Count;
				characterEquipEnhantSortUIToggle.OnClickAction = OnToggletTypeChg;
				mTogglesType.Add(characterEquipEnhantSortUIToggle);
			}
		}
	}

	private void OnToggleAllQuality(CharacterEquipEnhantSortUIToggle p1)
	{
		p1.SetState(p1: true, p2: true);
		mQualityFlag = -1;
		for (int i = 0; i < mTogglesQuality.Count; i++)
		{
			if (mTogglesQuality.get_Item(i).mbEnable)
			{
				mTogglesQuality.get_Item(i).SetState(p1: true, p2: false);
			}
		}
	}

	private void OnToggleAllType(CharacterEquipEnhantSortUIToggle p1)
	{
		p1.SetState(p1: true, p2: true);
		mTagFlag = -1;
		for (int i = 0; i < mTogglesType.Count; i++)
		{
			if (mTogglesType.get_Item(i).mbEnable)
			{
				mTogglesType.get_Item(i).SetState(p1: true, p2: false);
			}
		}
	}

	private void OnToggleQualityChg(CharacterEquipEnhantSortUIToggle p1)
	{
		p1.SetState(p1: true, !p1.mbSel);
		if (mQualityFlag == -1)
		{
			mToggleAllQuality.SetState(p1: true, p2: false);
			mQualityFlag = 0;
		}
		if (p1.mbSel)
		{
			mQualityFlag |= 1 << p1.mIdx + 2;
		}
		else
		{
			mQualityFlag &= ~(1 << p1.mIdx + 2);
		}
		if (mQualityFlag == 0)
		{
			mQualityFlag = -1;
			mToggleAllQuality.SetState(p1: true, p2: true);
		}
	}

	private void OnToggletTypeChg(CharacterEquipEnhantSortUIToggle p1)
	{
		p1.SetState(p1: true, !p1.mbSel);
		if (mTagFlag == -1)
		{
			mToggleAllType.SetState(p1: true, p2: false);
			mTagFlag = 0;
		}
		if (p1.mbSel)
		{
			mTagFlag |= 1 << p1.mIdx + 1;
		}
		else
		{
			mTagFlag &= ~(1 << p1.mIdx + 1);
		}
		if (mTagFlag == 0)
		{
			mTagFlag = -1;
			mToggleAllType.SetState(p1: true, p2: true);
		}
	}

	private void OnConfirmCb()
	{
		if (EventOnConfirm != null)
		{
			EventOnConfirm();
		}
	}

	private void OnCloseCb()
	{
		if (EventOnCancel != null)
		{
			EventOnCancel();
		}
	}
}
