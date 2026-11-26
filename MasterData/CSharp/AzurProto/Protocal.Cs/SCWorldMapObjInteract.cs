using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldMapObjInteract : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class WorldMapObjInteract : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__interactType;

		private int? __pbn__toolType;

		[ProtoMember(1, Name = "obj")]
		public WorldObj obj { get; set; }

		[ProtoMember(2, Name = "pos")]
		public Position pos { get; set; }

		[ProtoMember(3, Name = "rewards")]
		public Rewards rewards { get; set; }

		[ProtoMember(4, Name = "drop_ids")]
		public uint[] dropIds { get; set; }

		[ProtoMember(5, Name = "interact_type")]
		public uint interactType
		{
			get
			{
				return __pbn__interactType.GetValueOrDefault();
			}
			set
			{
				__pbn__interactType = value;
			}
		}

		[ProtoMember(6, Name = "tool_type")]
		public int toolType
		{
			get
			{
				return __pbn__toolType.GetValueOrDefault();
			}
			set
			{
				__pbn__toolType = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetInteractType(uint interactType)
		{
			if (!ProtoPoolBase.CheckDefault(interactType))
			{
				this.interactType = interactType;
			}
		}

		public bool ShouldSerializeInteractType()
		{
			return __pbn__interactType.HasValue;
		}

		public void ResetInteractType()
		{
			__pbn__interactType = null;
		}

		public void SetToolType(int toolType)
		{
			if (!ProtoPoolBase.CheckDefault(toolType))
			{
				this.toolType = toolType;
			}
		}

		public bool ShouldSerializeToolType()
		{
			return __pbn__toolType.HasValue;
		}

		public void ResetToolType()
		{
			__pbn__toolType = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
				obj = null;
			}
			if (pos != null)
			{
				ProtoFactory.Recycle(pos);
				pos = null;
			}
			if (rewards != null)
			{
				ProtoFactory.Recycle(rewards);
				rewards = null;
			}
			dropIds = null;
			ResetInteractType();
			ResetToolType();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "objs")]
	public List<WorldMapObjInteract> objs { get; } = new List<WorldMapObjInteract>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WorldMapObjInteract obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
	}
}
