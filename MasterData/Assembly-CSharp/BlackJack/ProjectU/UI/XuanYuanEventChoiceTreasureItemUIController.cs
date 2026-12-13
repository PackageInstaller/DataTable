using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceTreasureItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./SelectGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_itemQualityCtrl;

	[AutoBind("./ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./ItemGroup/ItemText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemName;

	[AutoBind("./DetailScrollView/DetailTitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailName;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/SkillGroup/SkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIcon;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/SkillGroup/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillDetailBtn;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/SkillGroup/SKillText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillName;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/SkillGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillValue;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/SkillValueGroup/SKillValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDesc;

	[AutoBind("./DetailScrollView/Viewport/DetailGroup/PropValueGroup/SKillValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffDesc;

	public int m_replaceSkillId { get; private set; }

	public int m_skillId { get; private set; }

	public int m_treasureId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateTreasure(int _1, int _1)
	{
		m_treasureId = _1;
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(m_treasureId);
		m_itemName.text = _1.ToString();
		if (configDataClimbTowerTreasureCardInfo == null)
		{
			return;
		}
		if (null != m_itemQualityCtrl)
		{
			string text;
			if (configDataClimbTowerTreasureCardInfo.Rarity == 2)
			{
				text = "JI";
			}
			else
			{
				text = ((configDataClimbTowerTreasureCardInfo.Rarity == 3) ? "JUE" : "ZHUO");
			}
			m_itemQualityCtrl.SetToUIStateExtra(text, false, false);
		}
		m_itemName.text = ConfigDataUtils._0024MGb(configDataClimbTowerTreasureCardInfo.NameStrKey);
		m_itemIcon.sprite = AssetUtility.GetSprite(configDataClimbTowerTreasureCardInfo.Icon);
		m_detailName.text = ConfigDataUtils._0024MGb(configDataClimbTowerTreasureCardInfo.ItemDescriptTitleStrKey);
		string input = ConfigDataUtils._0024MGb(configDataClimbTowerTreasureCardInfo.ItemDescriptDetailStrKey);
		string pattern = "[+-]?\\d+%?";
		string text2 = Regex.Replace(input, pattern, "<color=#1F8128FF>$0</color>");
		Text skillDesc = m_skillDesc;
		string text3 = (m_buffDesc.text = text2);
		skillDesc.text = text3;
		m_skillValue.SetActiveSafely(_1: false);
		m_skillGroup.SetActiveSafely(configDataClimbTowerTreasureCardInfo.TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Buff);
		m_skillDetailBtn.enabled = configDataClimbTowerTreasureCardInfo.TreasureCardType != ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Buff;
		m_skillId = 0;
		m_replaceSkillId = 0;
		if (configDataClimbTowerTreasureCardInfo.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddPassiveSkill || configDataClimbTowerTreasureCardInfo.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddSkill)
		{
			m_skillId = configDataClimbTowerTreasureCardInfo.P1;
		}
		else if (configDataClimbTowerTreasureCardInfo.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplacePassiveSkill || configDataClimbTowerTreasureCardInfo.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplaceSkill)
		{
			m_skillId = configDataClimbTowerTreasureCardInfo.P2;
			m_replaceSkillId = configDataClimbTowerTreasureCardInfo.P1;
		}
		else if (configDataClimbTowerTreasureCardInfo.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_StarUp)
		{
			IStaticActor staticActor = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024EoD(_1) : null)?.GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0));
			if (staticActor != null)
			{
				int num = staticActor._0024BFC();
				RepeatedField<int> starSkillIdList = staticActor._0024Old().StarSkillIdList;
				if (starSkillIdList != null && num < starSkillIdList.Count)
				{
					m_skillId = starSkillIdList.get_Item(num);
				}
				else if (starSkillIdList.Count > 0)
				{
					m_skillId = starSkillIdList.get_Item(starSkillIdList.Count - 1);
				}
			}
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
		if (configDataSkillInfo != null)
		{
			m_skillIcon.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			m_skillName.text = ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey);
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_skillId);
			if (configDataPassiveSkillInfo != null)
			{
				m_skillIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
				m_skillName.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey);
			}
		}
		m_skillDesc.transform.parent.SetActiveSafely(m_skillId != 0);
		m_buffDesc.transform.parent.SetActiveSafely(m_skillId == 0);
	}
}
