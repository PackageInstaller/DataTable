namespace behaviac;

public class CMemberArrayItemProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(Agent _1, T _1, int _1);

	public delegate T GetFunctionPointer(Agent _1, int _1);

	private SetFunctionPointer _0024Mb;

	private GetFunctionPointer _0024nb;

	public CMemberArrayItemProperty(string _1, SetFunctionPointer _1, GetFunctionPointer _1)
		: base(_1)
	{
		_0024Mb = _1;
		_0024nb = _1;
	}

	public override T _0024vyc(Agent _1, int _1)
	{
		return _0024nb(_1, _1);
	}

	public override void _0024uyc(Agent _1, T _1, int _1)
	{
		_0024Mb(_1, _1, _1);
	}
}
