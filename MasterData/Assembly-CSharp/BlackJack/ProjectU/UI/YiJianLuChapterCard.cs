using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuChapterCard : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChapterNum;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChapterTitle;

	[AutoBind("./ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnChoose;

	[AutoBind("./NewTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTip;

	public ConfigDataSwordCompetitionChapterInfo Data { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void Inflate(ConfigDataSwordCompetitionChapterInfo p1, Action<UIControllerBase> p2)
	{
		Data = p1;
		bool flag = YiJianLuHelper.IsChapterUnlock(p1);
		m_txtChapterTitle.SetTextSafely(p1.GetLocName());
		m_txtChapterNum.SetTextSafely(p1.GetLocDesc());
		m_stateCtrl.SetToUIStateExtra(flag ? "Unlocked" : "Locked");
		SetButtonClickListener("m_btnChoose", p2);
		m_newTip.SetActiveSafely(YiJianLuHelper.IsNewChapter(p1.ID));
	}
}
