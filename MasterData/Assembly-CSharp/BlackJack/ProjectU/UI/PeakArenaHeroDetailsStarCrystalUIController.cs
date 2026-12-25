using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaHeroDetailsStarCrystalUIController : UIControllerBase
{
	public Action<PeakArenaHeroDetailsStarCrystalUIController> EventOnIconClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconBtn;

	[AutoBind("./SlotDi", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotDiImg;

	[AutoBind("./SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotImg;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImg;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	public bool IsUnlock { get; private set; }

	public int CharId { get; private set; }

	public int StarCrystalId { get; private set; }

	public int UnitId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_iconBtn", OnIconBtnClick);
	}

	public void RefreshView(int p1, int p2, int p3, bool p4)
	{
		CharId = p1;
		UnitId = p2;
		StarCrystalId = p3;
		IsUnlock = p4;
		if (!p4)
		{
			m_rootStateCtrl.SetToUIStateExtra("Lock", p2: true);
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(p2: false);
			return;
		}
		if (p3 <= 0)
		{
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(p1, p2);
			if (unitLevelConf != null)
			{
				m_slotDiImg.sprite = AssetUtility.GetSprite(unitLevelConf.OutIcon);
			}
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf2 = ArtifactUtils.GetUnitLevelConf(p1, p2);
		if (unitLevelConf2 != null)
		{
			m_slotDiImg.sprite = AssetUtility.GetSprite(unitLevelConf2.OutIcon);
		}
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p3);
		if (configDataStarCrystalInfo != null)
		{
			m_iconImg.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
			m_slotImg.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
			m_levelTxt.text = configDataStarCrystalInfo.Level.ToString();
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(p2: true);
		}
		else
		{
			m_iconImg.sprite = null;
			m_slotImg.sprite = null;
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(p2: false);
		}
	}

	private void OnIconBtnClick(UIControllerBase p1)
	{
		if (EventOnIconClick != null)
		{
			EventOnIconClick(this);
		}
	}
}
