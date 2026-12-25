namespace BlackJack.ProjectU.Common.Components.Base;

public class PreviewLevelDataContainerBase : IPreviewLevelDataContainerBase
{
	private PreviewLevelDataSectionBase _0024VSb;

	public virtual void _0024VFD(PreviewLevelDataSectionBase p1)
	{
		_0024VSb = p1;
	}

	public void _0024TFE(int p1)
	{
		_0024VSb.PassLevelIdSet.Add(p1);
		_0024VSb._0024wHd();
	}

	public bool _0024uFE(int p1)
	{
		return _0024VSb.PassLevelIdSet.Contains(p1);
	}
}
