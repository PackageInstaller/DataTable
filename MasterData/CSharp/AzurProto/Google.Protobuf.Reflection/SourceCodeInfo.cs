using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class SourceCodeInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class Location : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private string __pbn__leadingComments;

		private string __pbn__trailingComments;

		[ProtoMember(1, Name = "path", IsPacked = true)]
		public int[] paths { get; set; }

		[ProtoMember(2, Name = "span", IsPacked = true)]
		public int[] spans { get; set; }

		[ProtoMember(3, Name = "leading_comments")]
		[DefaultValue("")]
		public string leadingComments
		{
			get
			{
				return __pbn__leadingComments ?? "";
			}
			set
			{
				__pbn__leadingComments = value;
			}
		}

		[ProtoMember(4, Name = "trailing_comments")]
		[DefaultValue("")]
		public string trailingComments
		{
			get
			{
				return __pbn__trailingComments ?? "";
			}
			set
			{
				__pbn__trailingComments = value;
			}
		}

		[ProtoMember(6, Name = "leading_detached_comments")]
		public List<string> leadingDetachedComments { get; } = new List<string>();

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetLeadingComments(string leadingComments)
		{
			if (!ProtoPoolBase.CheckDefault(leadingComments))
			{
				this.leadingComments = leadingComments;
			}
		}

		public bool ShouldSerializeLeadingComments()
		{
			return __pbn__leadingComments != null;
		}

		public void ResetLeadingComments()
		{
			__pbn__leadingComments = null;
		}

		public void SetTrailingComments(string trailingComments)
		{
			if (!ProtoPoolBase.CheckDefault(trailingComments))
			{
				this.trailingComments = trailingComments;
			}
		}

		public bool ShouldSerializeTrailingComments()
		{
			return __pbn__trailingComments != null;
		}

		public void ResetTrailingComments()
		{
			__pbn__trailingComments = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			paths = null;
			spans = null;
			ResetLeadingComments();
			ResetTrailingComments();
			leadingDetachedComments.Clear();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "location")]
	public List<Location> locations { get; } = new List<Location>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Location location in locations)
		{
			if (location != null)
			{
				ProtoFactory.Recycle(location);
			}
		}
		locations.Clear();
	}
}
