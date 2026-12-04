namespace CSnap.Client;

public abstract class ABaseSignal : ISignal
{
	protected string _hash;

	protected bool isDirty;

	public string Hash
	{
		get
		{
			if (string.IsNullOrEmpty(_hash))
			{
				_hash = GetType().ToString();
			}
			return _hash;
		}
	}

	protected abstract void ProcessListeners();
}
