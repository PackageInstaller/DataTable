namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public interface IBlackboard
	{
		string identifier { get; }

		IBlackboard parent { get; }

		Dictionary<string, Variable> variables { get; set; }

		string independantVariablesFieldName { get; }

		event Action<Variable> onVariableAdded;

		event Action<Variable> onVariableRemoved;

		void TryInvokeOnVariableAdded(Variable variable);

		void TryInvokeOnVariableRemoved(Variable variable);
	}
}
