using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayDialogue : DramaBase
{
	private int m_dialogueId;

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "dialogueId")
		{
			_1 = m_dialogueId;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "dialogueId")
		{
			m_dialogueId = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.Timeline_Dialog_Resume, OnResumeDialogue);
		Debug.Log($"[Dialogue] Play. ID: {m_dialogueId}");
		Singleton<EventManager>.Instance._0024sNb(EventID.Timeline_Dialog_Open, m_dialogueId);
		base.OnStart();
	}

	protected override void OnEnd()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Timeline_Dialog_Resume, OnResumeDialogue);
		base.OnEnd();
	}

	private void OnResumeDialogue()
	{
		mbCheckEnd = true;
	}
}
