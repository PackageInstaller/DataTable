using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayDialogue : DramaBase
{
	private int m_dialogueId;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "dialogueId")
		{
			p2 = m_dialogueId;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "dialogueId")
		{
			m_dialogueId = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Timeline_Dialog_Resume, OnResumeDialogue);
		Debug.Log($"[Dialogue] Play. ID: {m_dialogueId}");
		Singleton<EventManager>.Instance._0024BOb(EventID.Timeline_Dialog_Open, m_dialogueId);
		base.OnStart();
	}

	protected override void OnEnd()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Timeline_Dialog_Resume, OnResumeDialogue);
		base.OnEnd();
	}

	private void OnResumeDialogue()
	{
		mbCheckEnd = true;
	}
}
