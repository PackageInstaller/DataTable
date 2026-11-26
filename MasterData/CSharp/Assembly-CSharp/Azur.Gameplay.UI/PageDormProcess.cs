using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.UI;

[CSPage("PageDormProcess")]
public class PageDormProcess : Page, IEscSystem, IUISystem
{
	private const string TXT_SPEAKER = "txt_speaker";

	private const string TXT_CONTENT = "txt_content";

	private LTextMeshProUGUIBinderWrap<string> m_txtSpeaker;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private int m_SubtitleId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSpeaker = new LTextMeshProUGUIBinderWrap<string>("txt_speaker", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		OnRefreshSubtitleInfo();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (options is UIDormProcessSubtitleWindowParams uIDormProcessSubtitleWindowParams)
		{
			m_SubtitleId = uIDormProcessSubtitleWindowParams.SubtitleId;
		}
	}

	private void OnRefreshSubtitleInfo()
	{
		if (m_SubtitleId > 0)
		{
			TDHomeDormStoryText data = TDBaseTable<TDHomeDormStoryTextTable, TDHomeDormStoryText, int>.GetData(m_SubtitleId);
			if (!(data == null))
			{
				string value = data.speaker_Name.value;
				value = value.Replace("{playerName}", AzurWorld.DormProcessMgr.PlayerName);
				string value2 = data.dialog_Detail.value;
				OnRefreshSubtitleInfo(value, value2);
			}
		}
	}

	public void OnRefreshSubtitleInfo(string speakerName, string content)
	{
		m_txtSpeaker.Value = speakerName;
		m_txtContent.Value = content;
	}

	public void OnChangeBranchModule(Action callback = null)
	{
		callback?.Invoke();
	}

	public void OnHideDialogWindow()
	{
	}

	public void OnEsc()
	{
	}
}
