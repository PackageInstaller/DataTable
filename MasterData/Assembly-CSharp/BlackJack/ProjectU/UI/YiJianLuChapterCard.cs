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

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void Inflate(ConfigDataSwordCompetitionChapterInfo _1, Action<UIControllerBase> _1)
	{
		Data = _1;
		bool flag = YiJianLuHelper.IsChapterUnlock(_1);
		m_txtChapterTitle.SetTextSafely(_1.GetLocName());
		m_txtChapterNum.SetTextSafely(_1.GetLocDesc());
		m_stateCtrl.SetToUIStateExtra(flag ? "Unlocked" : "Locked");
		SetButtonClickListener("m_btnChoose", _1);
		m_newTip.SetActiveSafely(YiJianLuHelper.IsNewChapter(_1.ID));
	}
}
