namespace behaviac;

public class CStaticMemberArrayItemProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(T v, int index);

	public delegate T GetFunctionPointer(int index);

	private SetFunctionPointer _sfp;

	private GetFunctionPointer _gfp;

	public CStaticMemberArrayItemProperty(string name, SetFunctionPointer sfp, GetFunctionPointer gfp)
		: base(name)
	{
		_sfp = sfp;
		_gfp = gfp;
	}

	public override T GetValue(Agent self, int index)
	{
		return _gfp(index);
	}

	public override void SetValue(Agent self, T value, int index)
	{
		_sfp(value, index);
	}
}
