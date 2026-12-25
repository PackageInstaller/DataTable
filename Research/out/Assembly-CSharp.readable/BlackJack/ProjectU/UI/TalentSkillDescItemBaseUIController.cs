using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TalentSkillDescItemBaseUIController : SKillDescItemBase
{
	private int m_skillId;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_gmButton;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillName;

	[AutoBind("./ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected UnderscoreLinkText m_skillDesc;

	[AutoBind("./LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_talentSkillCdRoot;

	[AutoBind("./LimitTime/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_talentSkillCdText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDesc.OnLinkClick.RemoveAllListeners();
		m_skillDesc.OnLinkClick.AddListener(EventOnClickLinkText);
	}

	public override void Clear()
	{
		base.Clear();
		m_skillDesc.OnLinkClick.RemoveAllListeners();
	}

	public void Close()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	public void UpdatePassiveSkillInfo(int p1, int p2)
	{
		m_skillId = p1;
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
		if (configDataPassiveSkillInfo != null)
		{
			UpdateSkillName(m_skillName, ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey));
			UpdateSkillDesc(m_skillDesc, ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.DescStrKey));
			UpdateSkillIcon(m_icon, configDataPassiveSkillInfo.Icon);
		}
		m_talentSkillCdRoot.SetActiveSafely(p2 > 0);
		if (p2 > 0)
		{
			m_talentSkillCdText.text = p2.ToString();
		}
		gameObject.SetActiveSafely(p2: true);
	}

	public void OnClick(UIControllerBase p1)
	{
		m_skillDesc.SetContentText($"<color=#00ff00ff>[Debug:{m_skillId}]</color>{m_skillDesc.text} ");
	}
}
