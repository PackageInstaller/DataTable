using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouStoryLineReviewItemController : UIControllerBase
{
	public Action<LineSectionInfo> ActionOnGotoBtnClick;

	private LineSectionInfo m_sectionInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockState;

	[AutoBind("./TopicText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gotoBtn.AddClickListener(OnGotoBtnClick);
	}

	public void FillInfo(LineSectionInfo _1)
	{
		m_sectionInfo = _1;
		if (_1.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
		{
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.SectionId);
			if (configDataUnrealSeaDialogSectionInfo != null)
			{
				m_titleText.SetTextSafely(configDataUnrealSeaDialogSectionInfo.Name);
			}
		}
		else if (_1.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.SectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				m_titleText.SetTextSafely(configDataUnrealSeaBattleSectionInfo.Name);
			}
		}
		bool flag = GameStaticVar.gamePlayer._0024GuD(_1.SectionType, _1.SectionId);
		m_unlockState.SetToUIStateExtra(flag ? "Common" : "Locking");
	}

	private void OnGotoBtnClick()
	{
		if (GameStaticVar.gamePlayer._0024GuD(m_sectionInfo.SectionType, m_sectionInfo.SectionId) && ActionOnGotoBtnClick != null)
		{
			ActionOnGotoBtnClick(m_sectionInfo);
		}
	}
}
