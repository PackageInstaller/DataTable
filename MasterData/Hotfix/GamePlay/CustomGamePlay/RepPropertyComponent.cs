using CSnap.Core;

namespace CustomGamePlay;

[DontSerialize]
[Game]
public class RepPropertyComponent : BaseComponent
{
	public VersionList<FRepPropertyInfo> RepPropertyInfoList = new VersionList<FRepPropertyInfo>();

	public override void OnReset()
	{
		RepPropertyInfoList.Clear();
	}
}
