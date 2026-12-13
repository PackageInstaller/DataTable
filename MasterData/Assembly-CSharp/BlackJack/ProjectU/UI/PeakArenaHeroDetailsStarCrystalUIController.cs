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

	public void RefreshView(int _1, int _1, int _1, bool _1)
	{
		CharId = _1;
		UnitId = _1;
		StarCrystalId = _1;
		IsUnlock = _1;
		if (!_1)
		{
			m_rootStateCtrl.SetToUIStateExtra("Lock", true);
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(_1: false);
			return;
		}
		if (_1 <= 0)
		{
			m_rootStateCtrl.SetToUIStateExtra("Empty", true);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(_1, _1);
			if (unitLevelConf != null)
			{
				m_slotDiImg.sprite = AssetUtility.GetSprite(unitLevelConf.OutIcon);
			}
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(_1: false);
			return;
		}
		m_rootStateCtrl.SetToUIStateExtra("Normal", true);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf2 = ArtifactUtils.GetUnitLevelConf(_1, _1);
		if (unitLevelConf2 != null)
		{
			m_slotDiImg.sprite = AssetUtility.GetSprite(unitLevelConf2.OutIcon);
		}
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(_1);
		if (configDataStarCrystalInfo != null)
		{
			m_iconImg.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
			m_slotImg.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
			m_levelTxt.text = configDataStarCrystalInfo.Level.ToString();
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(_1: true);
		}
		else
		{
			m_iconImg.sprite = null;
			m_slotImg.sprite = null;
			m_levelTxt.transform.parent.gameObject.SetActiveSafely(_1: false);
		}
	}

	private void OnIconBtnClick(UIControllerBase _1)
	{
		if (EventOnIconClick != null)
		{
			EventOnIconClick(this);
		}
	}
}
