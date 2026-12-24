namespace Animancer
{
	public interface IParametizedState
	{
		void GetParameters(List<StateParameterDetails> parameters);

		void SetParameters(List<StateParameterDetails> parameters);
	}
}
