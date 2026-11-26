using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WolrdMapElement : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class ElementInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		[ProtoMember(1, Name = "all")]
		public uint[] alls { get; set; }

		[ProtoMember(2, Name = "add")]
		public uint[] adds { get; set; }

		[ProtoMember(3, Name = "del")]
		public uint[] dels { get; set; }

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			alls = null;
			adds = null;
			dels = null;
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "monster_ele")]
	public ElementInfo monsterEle { get; set; }

	[ProtoMember(2, Name = "hero_ele")]
	public ElementInfo heroEle { get; set; }

	[ProtoMember(3, Name = "pet_ele")]
	public ElementInfo petEle { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (monsterEle != null)
		{
			ProtoFactory.Recycle(monsterEle);
			monsterEle = null;
		}
		if (heroEle != null)
		{
			ProtoFactory.Recycle(heroEle);
			heroEle = null;
		}
		if (petEle != null)
		{
			ProtoFactory.Recycle(petEle);
			petEle = null;
		}
	}
}
