using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class ClientInfoComponent : BaseComponent
{
	public List<FBulletClientInfo> BulletClientInfos = new List<FBulletClientInfo>();

	public override void OnReset()
	{
		BulletClientInfos.Clear();
	}
}
