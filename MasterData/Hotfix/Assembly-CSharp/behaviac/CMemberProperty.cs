namespace behaviac;

public class CMemberProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(Agent a, T v);

	public delegate T GetFunctionPointer(Agent a);

	private SetFunctionPointer _sfp;

	private GetFunctionPointer _gfp;

	public CMemberProperty(string name, SetFunctionPointer sfp, GetFunctionPointer gfp)
		: base(name)
	{
		_sfp = sfp;
		_gfp = gfp;
	}

	public override T GetValue(Agent self)
	{
		return _gfp(self);
	}

	public override void SetValue(Agent self, T value)
	{
		_sfp(self, value);
	}
}
