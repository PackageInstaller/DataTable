using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponSkinsHUD : BeanBase
{
	public readonly int Id;

	public readonly string KillFeedback;

	public readonly List<string> FeedbackVoice;

	public readonly string PvpKillNotice;

	public readonly string PveKillNotice;

	public const int __ID__ = -1390883008;

	public WeaponSkinsHUD(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		KillFeedback = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		FeedbackVoice = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			FeedbackVoice.Add(item);
		}
		PvpKillNotice = _buf.ReadString();
		PveKillNotice = _buf.ReadString();
	}

	public static WeaponSkinsHUD DeserializeWeaponSkinsHUD(ByteBuf _buf)
	{
		return new WeaponSkinsHUD(_buf);
	}

	public override int GetTypeId()
	{
		return -1390883008;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",KillFeedback:" + KillFeedback + ",FeedbackVoice:" + StringUtil.CollectionToString(FeedbackVoice) + ",PvpKillNotice:" + PvpKillNotice + ",PveKillNotice:" + PveKillNotice + ",}";
	}
}
