namespace behaviac;

public class CMemberArrayItemProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(Agent a, T v, int index);

	public delegate T GetFunctionPointer(Agent a, int index);

	private SetFunctionPointer _sfp;

	private GetFunctionPointer _gfp;

	public CMemberArrayItemProperty(string name, SetFunctionPointer sfp, GetFunctionPointer gfp)
		: base(name)
	{
		_sfp = sfp;
		_gfp = gfp;
	}

	public override T GetValue(Agent self, int index)
	{
		return _gfp(self, index);
	}

	public override void SetValue(Agent self, T value, int index)
	{
		_sfp(self, value, index);
	}
}
