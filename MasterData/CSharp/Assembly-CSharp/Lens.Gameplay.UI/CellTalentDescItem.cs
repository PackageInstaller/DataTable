using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;

namespace Lens.Gameplay.UI;

public class CellTalentDescItem : UIModule
{
	protected const string ICON_TALENT = "icon_talent";

	protected const string TXT_TALENT_NAME = "txt_talentName";

	protected const string TXT_TALENT_DESC = "txt_talentDesc";

	protected const string ICON_TALENT_BG = "icon_talentBg";

	protected const string TXT_TELENT_LV = "txt_telentLv";

	protected const string ICON_TALENT_INFO_BG = "icon_talentInfoBg";

	protected LImageBinderWrap<string> m_iconTalent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTalentName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTalentDesc;

	protected LImageBinderWrap<string> m_iconTalentBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTelentLv;

	protected LImageBinderWrap<string> m_iconTalentInfoBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_iconTalent = new LImageBinderWrap<string>("icon_talent", bind);
		m_txtTalentName = new LTextMeshProUGUIBinderWrap<string>("txt_talentName", bind);
		m_txtTalentDesc = new LTextMeshProUGUIBinderWrap<string>("txt_talentDesc", bind);
		m_iconTalentBg = new LImageBinderWrap<string>("icon_talentBg", bind);
		m_txtTelentLv = new LTextMeshProUGUIBinderWrap<string>("txt_telentLv", bind);
		m_iconTalentInfoBg = new LImageBinderWrap<string>("icon_talentInfoBg", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
	}

	public uint GetTalentIdByLaborId(PetData petData, uint laborId)
	{
		foreach (uint talentId in petData.talentIds)
		{
			if (TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)talentId).laborTypeId == laborId)
			{
				return talentId;
			}
		}
		return 0u;
	}

	public void RefreshUI(TDHomeTalent talentCfg)
	{
		string[] typeIcon = talentCfg.typeIcon;
		if (typeIcon != null && typeIcon.Length > 0)
		{
			m_iconTalent.Value = talentCfg.typeIcon[0];
		}
		m_txtTalentName.Value = talentCfg.talentName.value;
		m_txtTalentDesc.Value = talentCfg.talentDescription.value;
		m_iconTalentBg.Value = HomeConst.HomeTalentIconBg.get_Item(talentCfg.talentLevel - 1);
		m_txtTelentLv.Value = HomeConst.HomeTalentLevelStr.get_Item(talentCfg.talentLevel - 1);
		m_iconTalentInfoBg.Value = HomeConst.HomeTalentInfoBg.get_Item(talentCfg.talentLevel - 1);
	}
}
