using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataAchievementProgressUIController : UIControllerBase
{
	private int m_missionId;

	private readonly string m_progresssFormatStr = "<color=#F19149FF>{0}</color>/{1}";

	[AutoBind("./TagDummy/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImg;

	[AutoBind("./TagDummy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagText;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveDesc;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImg;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unlockBtn;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockBtnState;

	public Action<int> ActionOnUnlockBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_unlockBtn.AddClickListener(OnUnlockBtnClick);
	}

	public void UpdateInfo(ConfigDataPeakArenaAchieveInfo p1)
	{
		m_missionId = p1.RelatedMissionId;
		int num = 0;
		int num2 = 0;
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(m_missionId);
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(m_missionId);
		bool flag = GameStaticVar.gamePlayer._0024TyD(m_missionId);
		if (flag)
		{
			num = (num2 = configDataMissionInfo._0024zJb(0));
			Debug.Log($"mission {m_missionId} is completed!");
		}
		else if (iLBGamePlayerProcessingMissionBase != null)
		{
			num = iLBGamePlayerProcessingMissionBase._0024Ije();
			num2 = iLBGamePlayerProcessingMissionBase._0024jje();
		}
		else
		{
			num = configDataMissionInfo.m_currentProgress;
			num2 = configDataMissionInfo.m_maxProgress;
		}
		m_progressText.SetTextSafely(string.Format(m_progresssFormatStr, num, num2));
		m_progressImg.fillAmount = ((num2 == 0) ? 0f : ((float)num / (float)num2));
		m_achieveDesc.SetTextSafely(p1.Descript);
		ConfigDataPeakArenaAchieveTagInfo configDataPeakArenaAchieveTagInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaAchieveTagInfo(p1.TagId);
		m_tagText.SetTextSafely(configDataPeakArenaAchieveTagInfo.TagContent);
		m_tagText.SetOutlinesColor(configDataPeakArenaAchieveTagInfo.OutlineColor);
		if (!string.IsNullOrEmpty(configDataPeakArenaAchieveTagInfo.TagImage))
		{
			m_tagImg.SetSpriteSafely(AssetUtility.GetSprite(configDataPeakArenaAchieveTagInfo.TagImage));
		}
		m_unlockBtnState.SetToUIStateExtra(flag ? "Get" : "Grey");
	}

	private void OnUnlockBtnClick()
	{
		ActionOnUnlockBtnClick?.Invoke(m_missionId);
	}
}
