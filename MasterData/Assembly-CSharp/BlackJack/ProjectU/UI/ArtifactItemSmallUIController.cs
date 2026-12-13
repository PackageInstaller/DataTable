using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactItemSmallUIController : ArtifactItemBaseUIController
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redCmp;

	protected override RedPointComponent RedPointComp => m_redCmp;

	public override void ShowOpeningState(Action<ConfigDataDivineWeaponEnhanceUnitInfo> _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		SetNor();
		m_panelState.SetToUIStateExtra((DivineWeaponEnhanceUnitInfo.Level == DivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count) ? "OpeningFinal" : "OpeningNormal", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1(_1);
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void OnShowItem()
	{
		base.OnShowItem();
		if (DivineWeaponEnhanceUnitInfo != null)
		{
			int num = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
			if (EnhanceUnitLevelInfoConf != null)
			{
				m_image.sprite = AssetUtility.GetSprite(EnhanceUnitLevelInfoConf.Icon);
				m_text.text = DivineWeaponEnhanceUnitInfo.Level + "/" + DivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count;
			}
			else
			{
				Debug.LogError("in OnShowItem, EnhanceUnitInfo id is  " + DivineWeaponEnhanceUnitInfo.UnitId + "   level is " + num);
			}
		}
	}

	protected override void SetNor()
	{
		UIUtility.SetImageDefault(m_image.gameObject);
	}
}
