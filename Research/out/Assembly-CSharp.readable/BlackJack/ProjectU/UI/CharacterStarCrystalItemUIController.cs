using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterStarCrystalItemUIController : UIControllerBase
{
	public enum StarCrystalItemStatus
	{
		Locked,
		Opened,
		Inserted
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./IconImageDi", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImageDi;

	[AutoBind("./IconImageDi/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotImage;

	public StarCrystalItemStatus ItemStatus { get; private set; }

	public bool IsUnlock { get; private set; }

	public int CharId { get; private set; }

	public int StarCryId { get; private set; }

	public int UnitInfoId { get; private set; }

	public event Action<CharacterStarCrystalItemUIController> EventOnClick;

	public void ShowItem(int p1, int p2, int p3, int p4, bool p5)
	{
		CharId = p1;
		IsUnlock = p5;
		StarCryId = p2;
		UnitInfoId = p3;
		if (!p5 || p4 == 0)
		{
			m_panelState.SetToUIStateExtra("Lock");
			ItemStatus = StarCrystalItemStatus.Locked;
			return;
		}
		if (p2 == 0)
		{
			m_panelState.SetToUIStateExtra("Opened");
			ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(p1, p3);
			if (unitLevelConf != null)
			{
				m_slotImage.sprite = AssetUtility.GetSprite(unitLevelConf.OutIcon);
			}
			ItemStatus = StarCrystalItemStatus.Opened;
			return;
		}
		m_panelState.SetToUIStateExtra("Insetted");
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p2);
		if (configDataStarCrystalInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
			m_iconImageDi.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
			m_valueText.text = configDataStarCrystalInfo.Level.ToString();
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf2 = ArtifactUtils.GetUnitLevelConf(p1, p3);
		if (unitLevelConf2 != null)
		{
			m_slotImage.sprite = AssetUtility.GetSprite(unitLevelConf2.OutIcon);
		}
		ItemStatus = StarCrystalItemStatus.Inserted;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
