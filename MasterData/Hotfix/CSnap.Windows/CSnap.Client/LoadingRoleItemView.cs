using CSnap.UIFramework;

namespace CSnap.Client;

public class LoadingRoleItemView : AUIItemView
{
	private MonoLoadingRoleCardItem _monoData;

	public MonoLoadingRoleCardItem MonoData
	{
		get
		{
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoLoadingRoleCardItem>();
			}
			return _monoData;
		}
	}
}
