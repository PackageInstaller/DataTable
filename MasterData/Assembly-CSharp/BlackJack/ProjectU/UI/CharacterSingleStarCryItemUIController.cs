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

	public void ShowItem(int _1, int _1, int _1, bool _1)
	{
		CharId = _1;
		IsUnlock = _1;
		StarCryId = _1;
		UnitInfoId = _1;
		if (!_1)
		{
			m_panelState.SetToUIStateExtra("Lock");
			return;
		}
		if (_1 == 0)
		{
			m_panelState.SetToUIStateExtra("Empty");
			ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(_1, _1);
			if (unitLevelConf != null)
			{
				m_slotDi.sprite = AssetUtility.GetSprite(unitLevelConf.OutIcon);
			}
			return;
		}
		m_panelState.SetToUIStateExtra("Normal");
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(_1);
		if (configDataStarCrystalInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
			m_slotImage.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
			m_valueText.text = configDataStarCrystalInfo.Level.ToString();
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf2 = ArtifactUtils.GetUnitLevelConf(_1, _1);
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
