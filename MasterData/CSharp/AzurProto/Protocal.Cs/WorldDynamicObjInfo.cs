using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldDynamicObjInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class RefreshObjItem : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__objId;

		private uint? __pbn__spawnerId;

		private uint? __pbn__expandId;

		[ProtoMember(1, Name = "obj_id")]
		public uint objId
		{
			get
			{
				return __pbn__objId.GetValueOrDefault();
			}
			set
			{
				__pbn__objId = value;
			}
		}

		[ProtoMember(2, Name = "spawner_id")]
		public uint spawnerId
		{
			get
			{
				return __pbn__spawnerId.GetValueOrDefault();
			}
			set
			{
				__pbn__spawnerId = value;
			}
		}

		[ProtoMember(3, Name = "expand_id")]
		public uint expandId
		{
			get
			{
				return __pbn__expandId.GetValueOrDefault();
			}
			set
			{
				__pbn__expandId = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetObjId(uint objId)
		{
			if (!ProtoPoolBase.CheckDefault(objId))
			{
				this.objId = objId;
			}
		}

		public bool ShouldSerializeObjId()
		{
			return __pbn__objId.HasValue;
		}

		public void ResetObjId()
		{
			__pbn__objId = null;
		}

		public void SetSpawnerId(uint spawnerId)
		{
			if (!ProtoPoolBase.CheckDefault(spawnerId))
			{
				this.spawnerId = spawnerId;
			}
		}

		public bool ShouldSerializeSpawnerId()
		{
			return __pbn__spawnerId.HasValue;
		}

		public void ResetSpawnerId()
		{
			__pbn__spawnerId = null;
		}

		public void SetExpandId(uint expandId)
		{
			if (!ProtoPoolBase.CheckDefault(expandId))
			{
				this.expandId = expandId;
			}
		}

		public bool ShouldSerializeExpandId()
		{
			return __pbn__expandId.HasValue;
		}

		public void ResetExpandId()
		{
			__pbn__expandId = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetObjId();
			ResetSpawnerId();
			ResetExpandId();
		}
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__groupId;

	private uint? __pbn__refreshTime;

	[ProtoMember(1, Name = "group_id")]
	public uint groupId
	{
		get
		{
			return __pbn__groupId.GetValueOrDefault();
		}
		set
		{
			__pbn__groupId = value;
		}
	}

	[ProtoMember(2, Name = "objs")]
	public List<RefreshObjItem> objs { get; } = new List<RefreshObjItem>();

	[ProtoMember(3, Name = "refresh_time")]
	public uint refreshTime
	{
		get
		{
			return __pbn__refreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGroupId(uint groupId)
	{
		if (!ProtoPoolBase.CheckDefault(groupId))
		{
			this.groupId = groupId;
		}
	}

	public bool ShouldSerializeGroupId()
	{
		return __pbn__groupId.HasValue;
	}

	public void ResetGroupId()
	{
		__pbn__groupId = null;
	}

	public void SetRefreshTime(uint refreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(refreshTime))
		{
			this.refreshTime = refreshTime;
		}
	}

	public bool ShouldSerializeRefreshTime()
	{
		return __pbn__refreshTime.HasValue;
	}

	public void ResetRefreshTime()
	{
		__pbn__refreshTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGroupId();
		foreach (RefreshObjItem obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		ResetRefreshTime();
	}
}
