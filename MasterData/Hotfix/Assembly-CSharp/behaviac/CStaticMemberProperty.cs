namespace behaviac;

public class CStaticMemberProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(T v);

	public delegate T GetFunctionPointer();

	private SetFunctionPointer _sfp;

	private GetFunctionPointer _gfp;

	public CStaticMemberProperty(string name, SetFunctionPointer sfp, GetFunctionPointer gfp)
		: base(name)
	{
		_sfp = sfp;
		_gfp = gfp;
	}

	public override T GetValue(Agent self)
	{
		return _gfp();
	}

	public override void SetValue(Agent self, T value)
	{
		_sfp(value);
	}
}
