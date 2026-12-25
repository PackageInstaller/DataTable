using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSingleStarCryItemUIController : UIControllerBase
{
	public Action<CharacterSingleStarCryItemUIController> OnStaryCryitemCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotBigBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelGroup;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./SlotDi", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotDi;

	public bool IsUnlock { get; private set; }

	public int CharId { get; private set; }

	public int StarCryId { get; private set; }

	public int UnitInfoId { get; private set; }

	public void ShowItem(int p1, int p2, int p3, bool p4)
	{
		CharId = p2;
		IsUnlock = p4;
		StarCryId = p1;
		UnitInfoId = p3;
		if (!p4)
		{
			m_panelState.SetToUIStateExtra("Lock");
			return;
		}
		if (p1 == 0)
		{
			m_panelState.SetToUIStateExtra("Empty");
			ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(p2, p3);
			if (unitLevelConf != null)
			{
				m_slotDi.sprite = AssetUtility.GetSprite(unitLevelConf.OutIcon);
			}
			return;
		}
		m_panelState.SetToUIStateExtra("Normal");
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p1);
		if (configDataStarCrystalInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
			m_slotImage.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
			m_valueText.text = configDataStarCrystalInfo.Level.ToString();
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf2 = ArtifactUtils.GetUnitLevelConf(p2, p3);
		if (unitLevelConf2 != null)
		{
			m_slotDi.sprite = AssetUtility.GetSprite(unitLevelConf2.OutIcon);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotBigBtn.onClick.AddListener(OnBtnCb);
	}

	private void OnBtnCb()
	{
		if (OnStaryCryitemCb != null)
		{
			OnStaryCryitemCb(this);
		}
	}
}
