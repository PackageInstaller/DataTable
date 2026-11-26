using System;
using System.Text.RegularExpressions;
using AK.Wwise;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellStoryReview : UIModule
{
	private const string BG_VOICE = "bg_voice";

	private const string CONTENT_ROOT = "content_root";

	private const string TITLE_ROOT = "title_root";

	private const string VOICE = "voice";

	private const string TXT_NAME = "txt_name";

	private const string TXT_MESSAGE = "txt_message";

	private const string ANIM_SOUND = "anim_sound";

	private RectTransform m_bgVoice;

	private RectTransform m_contentRoot;

	private RectTransform m_titleRoot;

	private LButton m_voice;

	private LTextMeshProUGUI m_txtName;

	private LTextMeshProUGUI m_txtMessage;

	private Animation m_animSound;

	private int m_Index;

	private Action<int> m_VoiceClickCb;

	private StoryLogBlock m_Data;

	private static readonly Regex richRegex = new Regex("<\\s*/?\\s*([a-zA-Z][a-zA-Z0-9]*)\\b[^>]*?>", RegexOptions.Compiled);

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgVoice = bind.GetComponent<RectTransform>("bg_voice");
		m_contentRoot = bind.GetComponent<RectTransform>("content_root");
		m_titleRoot = bind.GetComponent<RectTransform>("title_root");
		m_voice = bind.GetComponent<LButton>("voice");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_txtMessage = bind.GetComponent<LTextMeshProUGUI>("txt_message");
		m_animSound = bind.GetComponent<Animation>("anim_sound");
	}

	public override void Created()
	{
		m_voice?.onClick.AddListener(OnClickVoice);
	}

	public override void OnClose()
	{
		m_voice?.onClick.RemoveListener(OnClickVoice);
	}

	public void Refresh(int index, StoryLogBlock data, Action<int> voiceClick)
	{
		m_Index = index;
		m_VoiceClickCb = voiceClick;
		m_Data = data;
		m_txtName.text = (m_Data.isOption ? $"<color=#FFF4C3>{m_Data.speaker}</color>" : $"<color=#C4E8FF>{m_Data.speaker}</color>");
		m_titleRoot.gameObject.SetActive(!string.IsNullOrEmpty(m_Data.speaker));
		bool flag = !string.IsNullOrEmpty(m_Data.voiceEvent) && AudioManager.GetEventInfoIndex(m_Data.voiceEvent) != -1;
		m_voice?.gameObject.SetActive(flag);
		string input = (flag ? ("         " + m_Data.content) : m_Data.content);
		m_txtMessage.text = TransformRubyString(input);
		CloseVoiceBg();
	}

	public string TransformRubyString(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		return richRegex.Replace(input, (Match m) =>
		{
			string value = m.Value;
			return (!(m.Groups.get_Item(1).Value.ToLower() == "ruby")) ? string.Empty : value;
		});
	}

	private void OnClickVoice()
	{
		m_VoiceClickCb?.Invoke(m_Index);
		m_animSound.Play("anim_review_cell_play");
		m_bgVoice.gameObject.SetActive(value: true);
	}

	public void OnVoiceOver()
	{
		CloseVoiceBg();
	}

	public void CloseVoiceBg()
	{
		m_bgVoice.gameObject.SetActive(value: false);
		m_animSound.Play("anim_review_cell_init");
	}
}
