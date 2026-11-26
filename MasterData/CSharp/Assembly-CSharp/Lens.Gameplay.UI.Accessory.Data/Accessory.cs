using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Accessory.Data;

public class Accessory : IStoreData<Ornament>
{
	public int guid;

	public int lv;

	public ulong wearHero;

	public bool isLock;

	public int group;

	public bool delete;

	public int score;

	public List<AccessorySubAtt> infos = new List<AccessorySubAtt>();

	public List<Decomposes> decomposes = new List<Decomposes>();

	public void Populate(Ornament data)
	{
		if ((int)data.guid > 0)
		{
			guid = (int)data.guid;
		}
		if (data.ShouldSerializeLv())
		{
			lv = (int)data.lv;
		}
		if (data.ShouldSerializeWearHero())
		{
			wearHero = data.wearHero;
		}
		if (data.ShouldSerializeLock())
		{
			isLock = data.@lock;
		}
		if (data.ShouldSerializeGroup())
		{
			group = (int)data.group;
		}
		if (data.ShouldSerializeDel())
		{
			delete = data.del;
		}
		score = (int)data.score;
		if (data.infos != null)
		{
			infos.Clear();
			foreach (OrnamentSecondAttr info in data.infos)
			{
				infos.Add(new AccessorySubAtt
				{
					type = (int)info.type,
					key = info.key,
					val = info.val,
					sort = (int)info.sort
				});
			}
			infos.Sort((AccessorySubAtt a, AccessorySubAtt b) => a.sort.CompareTo(b.sort));
		}
		if (data.decomposes == null)
		{
			return;
		}
		decomposes.Clear();
		foreach (RewardItemInfo decompose in data.decomposes)
		{
			decomposes.Add(new Decomposes
			{
				itemType = (int)decompose.itemType,
				itemId = (int)decompose.itemId,
				itemNum = (int)decompose.itemNum
			});
		}
	}
}
