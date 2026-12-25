using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleStageRemindUIController : UIControllerBase
{
	private float m_imageFillTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Root/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./Root/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Root/TextGroup/InfoText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoTxt1;

	[AutoBind("./Root/TextGroup/InfoText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoTxt2;

	[AutoBind("./Root/GoButton/ShinnyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_radialImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void Update()
	{
		if (m_stateCtrl.CheckCurrentUIState("Show"))
		{
			m_imageFillTime += Time.deltaTime;
			m_imageFillTime %= 2f;
			m_radialImage.fillAmount = m_imageFillTime / 2f;
		}
	}

	public UIProcess CreateUIProcess(string p1 = "Close")
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_imageFillTime = 0f;
		m_radialImage.fillAmount = 0f;
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleScoreRankName) + "·";
		m_infoTxt1.SetActiveSafely(p2: false);
		m_infoTxt2.SetActiveSafely(p2: false);
		if (GuildBattleMainUIUtil.isDeploy())
		{
			text += ConfigDataUtils._0024thb(StringTableId.StringTableId_DefendSettingStage);
			m_infoTxt2.SetActiveSafely(p2: true);
		}
		else if (GuildBattleMainUIUtil.isBattle())
		{
			m_infoTxt1.SetActiveSafely(p2: true);
			switch (stage)
			{
			case GuildBattleStage.Battle_1:
				text = text + ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleStage) + UIUtility.GetSingleChineseNumber(1);
				break;
			case GuildBattleStage.Battle_2:
				text = text + ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleStage) + UIUtility.GetSingleChineseNumber(2);
				break;
			case GuildBattleStage.Battle_3:
				text = text + ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleStage) + UIUtility.GetSingleChineseNumber(3);
				break;
			case GuildBattleStage.Battle_4:
				text = text + ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleStage) + UIUtility.GetSingleChineseNumber(4);
				break;
			}
		}
		m_titleTxt.text = text;
	}
}
