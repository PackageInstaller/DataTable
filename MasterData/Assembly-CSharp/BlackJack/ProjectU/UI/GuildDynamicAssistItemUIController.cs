using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicAssistItemUIController : GuildDynamicItemBaseUIController
{
	public Text m_missonTxt;

	public Image m_needHeroImage;

	public Text m_needHeroNameTxt;

	public UIGraphicGrayComponent m_greyComponent;

	public CommonUIStateController m_stateCtrl;

	public Text m_hintTxt;

	protected override void Init()
	{
		base.Init();
		m_missonTxt = transform.Find("Info/DetailGroup/NameGroup/Text").GetComponent<Text>();
		m_needHeroImage = transform.Find("Info/DetailGroup/HeroGroup/CharImage").GetComponent<Image>();
		m_needHeroNameTxt = transform.Find("Info/DetailGroup/HeroGroup/Text").GetComponent<Text>();
		m_hintTxt = transform.Find("Info/DetailGroup/ImageGroup1/TextAssist").GetComponent<Text>();
		m_greyComponent = transform.GetComponent<UIGraphicGrayComponent>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
	}

	public override void UpdateInfo(GuildMomentInfo p1, bool p2)
	{
		base.UpdateInfo(p1, p2);
		if (!(p1 is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission))
		{
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(momentOfCooperateDelegateMission.DelegateMissionId);
		if (configDataDelegateMissionInfo == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		m_missonTxt.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
		int assistActorid = GuildUIUtil.GetAssistActorid(momentOfCooperateDelegateMission.DelegateMissionId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(assistActorid);
		bool flag = projectUPlayerContext.GamePlayer._0024qkD() == p1.UserId;
		bool flag2 = momentOfCooperateDelegateMission.AssistUser == projectUPlayerContext.GamePlayer._0024qkD();
		bool flag3 = momentOfCooperateDelegateMission._0024Mjb();
		bool flag4 = p2 | flag2 | flag | flag3;
		m_greyComponent.SetGrayState(flag4);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p3;
		if (flag4)
		{
			p3 = (flag2 ? "Grey" : "Invalid");
		}
		else
		{
			p3 = "Normal";
		}
		stateCtrl.SetToUIStateExtra(p3);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicDelegate_3);
		Text hintTxt = m_hintTxt;
		string text2;
		if (flag4)
		{
			if (flag2)
			{
				text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicDelegate_2);
			}
			else
			{
				text2 = (flag ? text : ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicSpeed_4));
			}
		}
		else
		{
			text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildDynamicDelegate_1);
		}
		hintTxt.text = text2;
		ButtonEx clickBtn = GetClickBtn();
		if (clickBtn != null)
		{
			clickBtn.interactable = !flag4;
		}
		if (configDataCharacterInfo != null)
		{
			m_needHeroNameTxt.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
			m_needHeroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		}
		else
		{
			DelegateAcceptCondInfo valueSafely = configDataDelegateMissionInfo.AssistCondList.GetValueSafely(0);
			m_needHeroNameTxt.text = ((valueSafely != null) ? DelegateUIUtility.GetConditionTargetStr(valueSafely) : string.Empty);
			m_needHeroImage.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon01/Head01_ABS/ShanHeZhi_XieLi_HeadIcon.png@ShanHeZhi_XieLi_HeadIcon");
		}
	}
}
