using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivitySync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "activitys")]
	public List<Activity> activitys { get; } = new List<Activity>();

	[ProtoMember(2, Name = "confs")]
	public List<ActivityConf> confs { get; } = new List<ActivityConf>();

	[ProtoMember(3, Name = "del_activitys")]
	public uint[] delActivitys { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Activity activity in activitys)
		{
			if (activity != null)
			{
				ProtoFactory.Recycle(activity);
			}
		}
		activitys.Clear();
		foreach (ActivityConf conf in confs)
		{
			if (conf != null)
			{
				ProtoFactory.Recycle(conf);
			}
		}
		confs.Clear();
		delActivitys = null;
	}
}
