using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class DescriptorProto : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class ExtensionRange : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private int? __pbn__start;

		private int? __pbn__end;

		[ProtoMember(1, Name = "start")]
		public int start
		{
			get
			{
				return __pbn__start.GetValueOrDefault();
			}
			set
			{
				__pbn__start = value;
			}
		}

		[ProtoMember(2, Name = "end")]
		public int end
		{
			get
			{
				return __pbn__end.GetValueOrDefault();
			}
			set
			{
				__pbn__end = value;
			}
		}

		[ProtoMember(3, Name = "options")]
		public ExtensionRangeOptions options { get; set; }

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetStart(int start)
		{
			if (!ProtoPoolBase.CheckDefault(start))
			{
				this.start = start;
			}
		}

		public bool ShouldSerializeStart()
		{
			return __pbn__start.HasValue;
		}

		public void ResetStart()
		{
			__pbn__start = null;
		}

		public void SetEnd(int end)
		{
			if (!ProtoPoolBase.CheckDefault(end))
			{
				this.end = end;
			}
		}

		public bool ShouldSerializeEnd()
		{
			return __pbn__end.HasValue;
		}

		public void ResetEnd()
		{
			__pbn__end = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetStart();
			ResetEnd();
			if (options != null)
			{
				ProtoFactory.Recycle(options);
				options = null;
			}
		}
	}

	[ProtoContract]
	public class ReservedRange : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private int? __pbn__start;

		private int? __pbn__end;

		[ProtoMember(1, Name = "start")]
		public int start
		{
			get
			{
				return __pbn__start.GetValueOrDefault();
			}
			set
			{
				__pbn__start = value;
			}
		}

		[ProtoMember(2, Name = "end")]
		public int end
		{
			get
			{
				return __pbn__end.GetValueOrDefault();
			}
			set
			{
				__pbn__end = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetStart(int start)
		{
			if (!ProtoPoolBase.CheckDefault(start))
			{
				this.start = start;
			}
		}

		public bool ShouldSerializeStart()
		{
			return __pbn__start.HasValue;
		}

		public void ResetStart()
		{
			__pbn__start = null;
		}

		public void SetEnd(int end)
		{
			if (!ProtoPoolBase.CheckDefault(end))
			{
				this.end = end;
			}
		}

		public bool ShouldSerializeEnd()
		{
			return __pbn__end.HasValue;
		}

		public void ResetEnd()
		{
			__pbn__end = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetStart();
			ResetEnd();
		}
	}

	private IExtension __pbn__extensionData;

	private string __pbn__name;

	[ProtoMember(1, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(2, Name = "field")]
	public List<FieldDescriptorProto> fields { get; } = new List<FieldDescriptorProto>();

	[ProtoMember(6, Name = "extension")]
	public List<FieldDescriptorProto> extensions { get; } = new List<FieldDescriptorProto>();

	[ProtoMember(3, Name = "nested_type")]
	public List<DescriptorProto> nestedTypes { get; } = new List<DescriptorProto>();

	[ProtoMember(4, Name = "enum_type")]
	public List<EnumDescriptorProto> enumTypes { get; } = new List<EnumDescriptorProto>();

	[ProtoMember(5, Name = "extension_range")]
	public List<ExtensionRange> extensionRanges { get; } = new List<ExtensionRange>();

	[ProtoMember(8, Name = "oneof_decl")]
	public List<OneofDescriptorProto> oneofDecls { get; } = new List<OneofDescriptorProto>();

	[ProtoMember(7, Name = "options")]
	public MessageOptions options { get; set; }

	[ProtoMember(9, Name = "reserved_range")]
	public List<ReservedRange> reservedRanges { get; } = new List<ReservedRange>();

	[ProtoMember(10, Name = "reserved_name")]
	public List<string> reservedNames { get; } = new List<string>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		foreach (FieldDescriptorProto field in fields)
		{
			if (field != null)
			{
				ProtoFactory.Recycle(field);
			}
		}
		fields.Clear();
		foreach (FieldDescriptorProto extension in extensions)
		{
			if (extension != null)
			{
				ProtoFactory.Recycle(extension);
			}
		}
		extensions.Clear();
		foreach (DescriptorProto nestedType in nestedTypes)
		{
			if (nestedType != null)
			{
				ProtoFactory.Recycle(nestedType);
			}
		}
		nestedTypes.Clear();
		foreach (EnumDescriptorProto enumType in enumTypes)
		{
			if (enumType != null)
			{
				ProtoFactory.Recycle(enumType);
			}
		}
		enumTypes.Clear();
		foreach (ExtensionRange extensionRange in extensionRanges)
		{
			if (extensionRange != null)
			{
				ProtoFactory.Recycle(extensionRange);
			}
		}
		extensionRanges.Clear();
		foreach (OneofDescriptorProto oneofDecl in oneofDecls)
		{
			if (oneofDecl != null)
			{
				ProtoFactory.Recycle(oneofDecl);
			}
		}
		oneofDecls.Clear();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
		foreach (ReservedRange reservedRange in reservedRanges)
		{
			if (reservedRange != null)
			{
				ProtoFactory.Recycle(reservedRange);
			}
		}
		reservedRanges.Clear();
		reservedNames.Clear();
	}
}
