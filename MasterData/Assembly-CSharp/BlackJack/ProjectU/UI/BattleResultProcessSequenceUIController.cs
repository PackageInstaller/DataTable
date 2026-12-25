namespace BlackJack.ProjectU.UI;

public class BattleResultProcessSequenceUIController : BattleResultProcessUIController
{
	private BattleResultProcessSequence m_sequence = new BattleResultProcessSequence();

	public override bool canStart => m_sequence.canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sequence.actionOnEnd = OnSequenceEnd;
	}

	protected virtual void OnSequenceEnd(IBattleResultProcess p1)
	{
		End();
	}

	protected override void OnStartProcess()
	{
		StartSequence();
	}

	protected void StartSequence()
	{
		m_sequence.StartProcess();
	}

	protected override void OnSkipProcess()
	{
		m_sequence.SkipProcess();
	}

	public void AddProcess(IBattleResultProcess p1)
	{
		m_sequence.AddProcess(p1);
	}
}
