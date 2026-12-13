using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BlackJack.ProjectU.Scene;

public class ActorMorphEventQueueHandler
{
	private ActorMorphAnimator m_anim;

	private ActorMorphMouthController m_mouth;

	private List<string> m_eventList = new List<string>();

	private float m_curTime;

	private bool m_isDelaying;

	private int m_index;

	private const string m_startTalkEventStr = "StartTalk";

	private const string m_stopTalkEventStr = "StopTalk";

	private static readonly Regex m_fadeAnimNameRegex = new Regex("^(\\w+)\\s*(?:\\(\\s*((?:-?\\d*)(?:.\\d+)?)\\s*\\))?$");

	public void Init(ActorMorphAnimator _1, ActorMorphMouthController _1)
	{
		m_anim = _1;
		m_mouth = _1;
	}

	public void Set(string _1)
	{
		m_index = 0;
		m_eventList.AddRange(_1.Split(','));
	}

	public void Handle()
	{
		HandleNextEvent(_1: false);
	}

	public void HandleToEndImmediately()
	{
		HandleNextEvent(_1: true);
	}

	private void HandleNextEvent(bool _1)
	{
		m_isDelaying = false;
		while (m_index < m_eventList.Count)
		{
			string text = m_eventList.GetValueSafely(m_index).Trim();
			m_index++;
			HandleEvent(text, _1);
			if (m_isDelaying)
			{
				break;
			}
		}
		if (m_index >= m_eventList.Count)
		{
			m_eventList.Clear();
		}
	}

	private void HandleEvent(string _1, bool _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		if (_1 == "StartTalk")
		{
			if (m_mouth != null)
			{
				m_mouth.StartTalk();
			}
			return;
		}
		if (_1 == "StopTalk")
		{
			if (m_mouth != null)
			{
				m_mouth.StopTalk();
			}
			return;
		}
		if (float.TryParse(_1, out var result))
		{
			if (!_1)
			{
				m_curTime = result;
				m_isDelaying = true;
			}
			return;
		}
		Match match = m_fadeAnimNameRegex.Match(_1);
		if (match.Success)
		{
			if (!float.TryParse(match.Groups.get_Item(2).Value, out result))
			{
				result = 0.2f;
			}
			if (m_anim != null)
			{
				m_anim.Play(match.Groups.get_Item(1).Value, result);
			}
		}
	}

	public void Tick(float _1)
	{
		if (m_isDelaying)
		{
			m_curTime -= _1;
			if (m_curTime < 0f)
			{
				m_isDelaying = false;
				HandleNextEvent(_1: false);
			}
		}
	}
}
