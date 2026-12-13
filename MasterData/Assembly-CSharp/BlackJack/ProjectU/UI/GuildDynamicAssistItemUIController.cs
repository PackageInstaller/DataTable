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

	public override void UpdateInfo(GuildMomentInfo _1, bool _1)
	{
		base.UpdateInfo(_1, _1);
		if (!(_1 is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission))
		{
			return;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(momentOfCooperateDelegateMission.DelegateMissionId);
		if (configDataDelegateMissionInfo == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		m_missonTxt.text = ConfigDataUtils._0024MGb(configDataDelegateMissionInfo.NameStrKey);
		int assistActorid = GuildUIUtil.GetAssistActorid(momentOfCooperateDelegateMission.DelegateMissionId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(assistActorid);
		bool flag = projectUPlayerContext.GamePlayer._0024ojD() == _1.UserId;
		bool flag2 = momentOfCooperateDelegateMission.AssistUser == projectUPlayerContext.GamePlayer._0024ojD();
		bool flag3 = momentOfCooperateDelegateMission._0024GIb();
		bool flag4 = _1 | flag2 | flag | flag3;
		m_greyComponent.SetGrayState(flag4);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag4)
		{
			text = (flag2 ? "Grey" : "Invalid");
		}
		else
		{
			text = "Normal";
		}
		stateCtrl.SetToUIStateExtra(text);
		string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicDelegate_3);
		Text hintTxt = m_hintTxt;
		string text3;
		if (flag4)
		{
			if (flag2)
			{
				text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicDelegate_2);
			}
			else
			{
				text3 = (flag ? text2 : ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicSpeed_4));
			}
		}
		else
		{
			text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildDynamicDelegate_1);
		}
		hintTxt.text = text3;
		ButtonEx clickBtn = GetClickBtn();
		if (clickBtn != null)
		{
			clickBtn.interactable = !flag4;
		}
		if (configDataCharacterInfo != null)
		{
			m_needHeroNameTxt.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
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
