using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactSkillIconUIController : UIControllerBase
{
	public Action<ArtifactSkillIconUIController> OnActionClickCb;

	public int CharId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImageGray;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelGroup;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	[AutoBind("./ActiveImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activeImage;

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo ConfUnitLevelInfo { get; private set; }

	public int CurLevel { get; private set; }

	public bool IsUnlock { get; private set; }

	public bool IsSel { get; private set; }

	public void ShowItem(int _1, ConfigDataDivineWeaponEnhanceUnitLevelInfo _1, bool _1, int _1)
	{
		ConfUnitLevelInfo = _1;
		CharId = _1;
		CurLevel = _1;
		IsSel = _1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		IsSel = _1;
		UpdateUIState();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void ShowInternal()
	{
		int curLevel = CurLevel;
		IsUnlock = curLevel >= ConfUnitLevelInfo.Level;
		UpdateUIState();
		m_activeImage.SetActiveSafely(curLevel == ConfUnitLevelInfo.Level);
		m_soulImage.sprite = AssetUtility.GetSprite(ConfUnitLevelInfo.Icon);
		m_soulImageGray.sprite = AssetUtility.GetSprite(ConfUnitLevelInfo.Icon);
		m_valueText.text = UIUtility.GetChineseNumbers(ConfUnitLevelInfo.Level);
	}

	private void UpdateUIState()
	{
		m_stateCtrl.SetToUIStateExtra("Normal", true);
		m_selectedImage.SetActiveSafely(IsSel);
		int curLevel = CurLevel;
		m_activeImage.SetActiveSafely(curLevel == ConfUnitLevelInfo.Level);
	}

	private void OnClickCb()
	{
		if (OnActionClickCb != null)
		{
			OnActionClickCb(this);
		}
	}
}
