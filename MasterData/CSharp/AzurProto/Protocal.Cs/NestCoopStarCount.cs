using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopStarCount : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class Info : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__star;

		private uint? __pbn__count;

		[ProtoMember(1, Name = "star")]
		public uint star
		{
			get
			{
				return __pbn__star.GetValueOrDefault();
			}
			set
			{
				__pbn__star = value;
			}
		}

		[ProtoMember(2, Name = "count")]
		public uint count
		{
			get
			{
				return __pbn__count.GetValueOrDefault();
			}
			set
			{
				__pbn__count = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetStar(uint star)
		{
			if (!ProtoPoolBase.CheckDefault(star))
			{
				this.star = star;
			}
		}

		public bool ShouldSerializeStar()
		{
			return __pbn__star.HasValue;
		}

		public void ResetStar()
		{
			__pbn__star = null;
		}

		public void SetCount(uint count)
		{
			if (!ProtoPoolBase.CheckDefault(count))
			{
				this.count = count;
			}
		}

		public bool ShouldSerializeCount()
		{
			return __pbn__count.HasValue;
		}

		public void ResetCount()
		{
			__pbn__count = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetStar();
			ResetCount();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<Info> infos { get; } = new List<Info>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Info info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
