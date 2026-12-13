namespace BlackJack.ProjectU.Common.Components.Base;

public class PreviewLevelDataContainerBase : IPreviewLevelDataContainerBase
{
	private PreviewLevelDataSectionBase _0024CPb;

	public virtual void _0024wZd(PreviewLevelDataSectionBase _1)
	{
		_0024CPb = _1;
	}

	public void _0024UXe(int _1)
	{
		_0024CPb.PassLevelIdSet.Add(_1);
		_0024CPb._0024scd();
	}

	public bool _0024vXe(int _1)
	{
		return _0024CPb.PassLevelIdSet.Contains(_1);
	}
}
