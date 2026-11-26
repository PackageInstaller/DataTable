namespace Lens.Gameplay.Modules.BigWorld;

public class GenericData : AliveData, IGetFsmPath
{
	public string fsmPath;

	public string GetFsmPath()
	{
		return fsmPath;
	}

	public override void OnReset()
	{
		fsmPath = null;
		base.OnReset();
	}
}
