using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeCarpDragonData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "carp_ids")]
	public uint[] carpIds { get; set; }

	[ProtoMember(2, Name = "dragons")]
	public List<RogueLikeDragonInfo> dragons { get; } = new List<RogueLikeDragonInfo>();

	[ProtoMember(3, Name = "currencys")]
	public List<RogueLikeCurrency> currencys { get; } = new List<RogueLikeCurrency>();

	[ProtoMember(4, Name = "select_cache")]
	public RogueLikeSelectRewardCache selectCache { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		carpIds = null;
		foreach (RogueLikeDragonInfo dragon in dragons)
		{
			if (dragon != null)
			{
				ProtoFactory.Recycle(dragon);
			}
		}
		dragons.Clear();
		foreach (RogueLikeCurrency currency in currencys)
		{
			if (currency != null)
			{
				ProtoFactory.Recycle(currency);
			}
		}
		currencys.Clear();
		if (selectCache != null)
		{
			ProtoFactory.Recycle(selectCache);
			selectCache = null;
		}
	}
}
