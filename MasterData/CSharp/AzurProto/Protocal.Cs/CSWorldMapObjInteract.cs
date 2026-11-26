using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapObjInteract : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class WorldMapObjInteract : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__interactType;

		private uint? __pbn__interactId;

		private int? __pbn__toolType;

		private uint? __pbn__toolCfgId;

		private uint? __pbn__elementId;

		private uint? __pbn__dropType;

		[ProtoMember(1, Name = "obj")]
		public WorldObj obj { get; set; }

		[ProtoMember(2, Name = "pos")]
		public Position pos { get; set; }

		[ProtoMember(3, Name = "interact_type")]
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

		[ProtoMember(4, Name = "interact_id")]
		public uint interactId
		{
			get
			{
				return __pbn__interactId.GetValueOrDefault();
			}
			set
			{
				__pbn__interactId = value;
			}
		}

		[ProtoMember(5, Name = "tool_type")]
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

		[ProtoMember(6, Name = "role_attack")]
		public DestructibleAttack roleAttack { get; set; }

		[ProtoMember(7, Name = "tool_cfg_id")]
		public uint toolCfgId
		{
			get
			{
				return __pbn__toolCfgId.GetValueOrDefault();
			}
			set
			{
				__pbn__toolCfgId = value;
			}
		}

		[ProtoMember(8, Name = "ext_context")]
		public ExtWorldContext extContext { get; set; }

		[ProtoMember(9, Name = "element_id")]
		public uint elementId
		{
			get
			{
				return __pbn__elementId.GetValueOrDefault();
			}
			set
			{
				__pbn__elementId = value;
			}
		}

		[ProtoMember(10, Name = "drop_type")]
		public uint dropType
		{
			get
			{
				return __pbn__dropType.GetValueOrDefault();
			}
			set
			{
				__pbn__dropType = value;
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

		public void SetInteractId(uint interactId)
		{
			if (!ProtoPoolBase.CheckDefault(interactId))
			{
				this.interactId = interactId;
			}
		}

		public bool ShouldSerializeInteractId()
		{
			return __pbn__interactId.HasValue;
		}

		public void ResetInteractId()
		{
			__pbn__interactId = null;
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

		public void SetToolCfgId(uint toolCfgId)
		{
			if (!ProtoPoolBase.CheckDefault(toolCfgId))
			{
				this.toolCfgId = toolCfgId;
			}
		}

		public bool ShouldSerializeToolCfgId()
		{
			return __pbn__toolCfgId.HasValue;
		}

		public void ResetToolCfgId()
		{
			__pbn__toolCfgId = null;
		}

		public void SetElementId(uint elementId)
		{
			if (!ProtoPoolBase.CheckDefault(elementId))
			{
				this.elementId = elementId;
			}
		}

		public bool ShouldSerializeElementId()
		{
			return __pbn__elementId.HasValue;
		}

		public void ResetElementId()
		{
			__pbn__elementId = null;
		}

		public void SetDropType(uint dropType)
		{
			if (!ProtoPoolBase.CheckDefault(dropType))
			{
				this.dropType = dropType;
			}
		}

		public bool ShouldSerializeDropType()
		{
			return __pbn__dropType.HasValue;
		}

		public void ResetDropType()
		{
			__pbn__dropType = null;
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
			ResetInteractType();
			ResetInteractId();
			ResetToolType();
			if (roleAttack != null)
			{
				ProtoFactory.Recycle(roleAttack);
				roleAttack = null;
			}
			ResetToolCfgId();
			if (extContext != null)
			{
				ProtoFactory.Recycle(extContext);
				extContext = null;
			}
			ResetElementId();
			ResetDropType();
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
