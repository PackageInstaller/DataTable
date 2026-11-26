using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignChallengeTagsNtf : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class CTagInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private int? __pbn__tagType;

		private long? __pbn__tagProgress;

		[ProtoMember(1, Name = "tag_type")]
		public int tagType
		{
			get
			{
				return __pbn__tagType.GetValueOrDefault();
			}
			set
			{
				__pbn__tagType = value;
			}
		}

		[ProtoMember(2, Name = "tag_progress")]
		public long tagProgress
		{
			get
			{
				return __pbn__tagProgress.GetValueOrDefault();
			}
			set
			{
				__pbn__tagProgress = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetTagType(int tagType)
		{
			if (!ProtoPoolBase.CheckDefault(tagType))
			{
				this.tagType = tagType;
			}
		}

		public bool ShouldSerializeTagType()
		{
			return __pbn__tagType.HasValue;
		}

		public void ResetTagType()
		{
			__pbn__tagType = null;
		}

		public void SetTagProgress(long tagProgress)
		{
			if (!ProtoPoolBase.CheckDefault(tagProgress))
			{
				this.tagProgress = tagProgress;
			}
		}

		public bool ShouldSerializeTagProgress()
		{
			return __pbn__tagProgress.HasValue;
		}

		public void ResetTagProgress()
		{
			__pbn__tagProgress = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetTagType();
			ResetTagProgress();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "tags_list")]
	public List<CTagInfo> tagsLists { get; } = new List<CTagInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CTagInfo tagsList in tagsLists)
		{
			if (tagsList != null)
			{
				ProtoFactory.Recycle(tagsList);
			}
		}
		tagsLists.Clear();
	}
}
