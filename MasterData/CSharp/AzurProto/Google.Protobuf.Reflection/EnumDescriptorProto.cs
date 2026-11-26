using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class EnumDescriptorProto : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class EnumReservedRange : ProtoPoolBase, IExtensible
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

	[ProtoMember(2, Name = "value")]
	public List<EnumValueDescriptorProto> values { get; } = new List<EnumValueDescriptorProto>();

	[ProtoMember(3, Name = "options")]
	public EnumOptions options { get; set; }

	[ProtoMember(4, Name = "reserved_range")]
	public List<EnumReservedRange> reservedRanges { get; } = new List<EnumReservedRange>();

	[ProtoMember(5, Name = "reserved_name")]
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
		foreach (EnumValueDescriptorProto value in values)
		{
			if (value != null)
			{
				ProtoFactory.Recycle(value);
			}
		}
		values.Clear();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
		foreach (EnumReservedRange reservedRange in reservedRanges)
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
