namespace BlackJack.ProjectU.Common.Components.Base;

public class CharSimpleInfoDataContainerBase : ICharSimpleInfoDataContainerBase
{
	private CharSimpleInfoDataSectionBase _0024osb;

	public void _0024uSc(CharSimpleInfoDataSectionBase _1)
	{
		_0024osb = _1;
	}

	public void _0024TZe(int _1)
	{
		_0024osb._0024svc(_1);
	}
}
