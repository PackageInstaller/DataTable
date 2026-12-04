using System;
using System.Collections.Generic;

namespace CustomGamePlay;

[Serializable]
public class CompositeOrganSingleConfig : ISingleSceneExportConfig
{
	public string EventName;

	public int InstanceId;

	public bool IsDynamic;

	public ECompositeOrganType CompositeOrganType = ECompositeOrganType.SimpleContainer;

	public List<CompositeOrganChildConfig> ChildConfigCollectorList;
}
