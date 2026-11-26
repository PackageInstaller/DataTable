using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetSnackBagNum : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class SnackBagNum : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__bagType;

		private uint? __pbn__num;

		[ProtoMember(1, Name = "bag_type")]
		public uint bagType
		{
			get
			{
				return __pbn__bagType.GetValueOrDefault();
			}
			set
			{
				__pbn__bagType = value;
			}
		}

		[ProtoMember(2, Name = "num")]
		public uint num
		{
			get
			{
				return __pbn__num.GetValueOrDefault();
			}
			set
			{
				__pbn__num = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetBagType(uint bagType)
		{
			if (!ProtoPoolBase.CheckDefault(bagType))
			{
				this.bagType = bagType;
			}
		}

		public bool ShouldSerializeBagType()
		{
			return __pbn__bagType.HasValue;
		}

		public void ResetBagType()
		{
			__pbn__bagType = null;
		}

		public void SetNum(uint num)
		{
			if (!ProtoPoolBase.CheckDefault(num))
			{
				this.num = num;
			}
		}

		public bool ShouldSerializeNum()
		{
			return __pbn__num.HasValue;
		}

		public void ResetNum()
		{
			__pbn__num = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetBagType();
			ResetNum();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info")]
	public List<SnackBagNum> infoes { get; } = new List<SnackBagNum>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SnackBagNum info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
	}
}
