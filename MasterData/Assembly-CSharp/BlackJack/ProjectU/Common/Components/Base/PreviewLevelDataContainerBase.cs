namespace BlackJack.ProjectU.Common.Components.Base;

public class PreviewLevelDataContainerBase : IPreviewLevelDataContainerBase
{
	private PreviewLevelDataSectionBase _0024zsb;

	public virtual void _0024TED(PreviewLevelDataSectionBase _1)
	{
		_0024zsb = _1;
	}

	public void _0024dEE(int _1)
	{
		_0024zsb.PassLevelIdSet.Add(_1);
		_0024zsb._0024uGd();
	}

	public bool _0024DEE(int _1)
	{
		return _0024zsb.PassLevelIdSet.Contains(_1);
	}
}
