#define LOG_PUBLISH
using CSnap.Client;
using CSnap.Core;
using ProtoObject;

namespace Model;

public class UserBuff : IRecycle
{
	public int id;

	public int buffType;

	public ulong buffGuid;

	public long endTime;

	public int count;

	public UserBuff()
	{
	}

	public UserBuff(UserBuff buff)
	{
		id = buff.id;
		buffType = buff.buffType;
		buffGuid = buff.buffGuid;
		endTime = buff.endTime;
		count = buff.count;
	}

	public void Init(Buff buff)
	{
		id = buff.Id;
		buffType = buff.BuffType;
		buffGuid = buff.BuffGuid;
		endTime = buff.EndTime;
		count = buff.Count;
	}

	public void Init(ItemInfo itemInfo)
	{
		if (itemInfo == null || itemInfo.itemBase == null)
		{
			CSnapLogInstance.Error($"[ModelPlayer] ItemInfoError {((itemInfo == null) ? null : ((object)itemInfo.id))}");
			return;
		}
		id = itemInfo.itemBase.Id;
		buffType = itemInfo.itemBase.Type;
		buffGuid = 0uL;
		endTime = itemInfo.expireTime;
		count = (int)itemInfo.count;
	}

	public UserBuff Clone()
	{
		return new UserBuff(this);
	}

	public void OnDestroy()
	{
	}

	public void OnGet()
	{
		id = 0;
		buffType = 0;
		buffGuid = 0uL;
		endTime = 0L;
		count = 0;
	}

	public void OnRelease()
	{
	}
}
