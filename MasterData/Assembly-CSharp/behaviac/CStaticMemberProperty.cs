namespace behaviac;

public class CStaticMemberProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(T p1);

	public delegate T GetFunctionPointer();

	private SetFunctionPointer _0024Jb;

	private GetFunctionPointer _0024kb;

	public CStaticMemberProperty(string p1, SetFunctionPointer p2, GetFunctionPointer p3)
		: base(p1)
	{
		_0024Jb = p2;
		_0024kb = p3;
	}

	public override T _0024Pzc(Agent p1)
	{
		return _0024kb();
	}

	public override void _0024Lzc(Agent p1, T p2)
	{
		_0024Jb(p2);
	}
}
