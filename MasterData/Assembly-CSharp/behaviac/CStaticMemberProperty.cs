namespace behaviac;

public class CStaticMemberProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(T _1);

	public delegate T GetFunctionPointer();

	private SetFunctionPointer _0024Jb;

	private GetFunctionPointer _0024kb;

	public CStaticMemberProperty(string _1, SetFunctionPointer _1, GetFunctionPointer _1)
		: base(_1)
	{
		_0024Jb = _1;
		_0024kb = _1;
	}

	public override T _0024Uyc(Agent _1)
	{
		return _0024kb();
	}

	public override void _0024Qyc(Agent _1, T _1)
	{
		_0024Jb(_1);
	}
}
