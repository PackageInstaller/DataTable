using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCDynamicObjInfosSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	[ProtoMember(1, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(2, Name = "objs")]
	public List<WorldObj> objs { get; } = new List<WorldObj>();

	[ProtoMember(3, Name = "extra")]
	public DynamicQueryExtra extra { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		foreach (WorldObj obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		if (extra != null)
		{
			ProtoFactory.Recycle(extra);
			extra = null;
		}
	}
}
