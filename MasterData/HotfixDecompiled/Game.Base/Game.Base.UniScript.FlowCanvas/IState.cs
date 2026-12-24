namespace Game.Base.UniScript.FlowCanvas
{
	public interface IState
	{
		string name { get; }

		string tag { get; }

		FP elapsedTime { get; }

		FSM FSM { get; }

		FSMConnection[] GetTransitions();

		bool CheckTransitions();

		void Finish(bool success);
	}
}
