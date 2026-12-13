using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponSkillDescUIController : SKillDescItemBase
{
	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainStateCtrl;

	[AutoBindWithParent("../", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./TopActorInfo/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./PropertyGroup/ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected UnderscoreLinkText m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnClickQuitButton);
		m_descText.OnLinkClick.RemoveAllListeners();
		m_descText.OnLinkClick.AddListener(EventOnClickLinkText);
	}

	public void UpdateDivineWeaponSkillInfo(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataDivineWeaponEnhanceUnitLevelInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataDivineWeaponEnhanceUnitLevelInfo())
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo value = item.Value;
			if (value.UnitId == _1 && value.Level == _1)
			{
				UpdateSkillName(m_nameText, ConfigDataUtils._0024kGb(value.NameStrKey));
				UpdateSkillDesc(m_descText, ConfigDataUtils._0024kGb(value.DescStrKey));
				break;
			}
		}
		m_mainStateCtrl.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateSouShenMonsterEffect(ConfigDataSouShenMonsterCardInfo _1)
	{
		m_nameText.text = _1.CardEffectName;
		m_descText.text = _1.CardEffectDesc;
		m_mainStateCtrl.SetActiveSafely(_1: true);
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void Close()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	private void OnClickQuitButton(UIControllerBase _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_mainStateCtrl.SetActiveSafely(_1: false);
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_descText.OnLinkClick.RemoveAllListeners();
	}
}
