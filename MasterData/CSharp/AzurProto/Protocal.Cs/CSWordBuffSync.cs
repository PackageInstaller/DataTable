using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWordBuffSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__foreceRefresh;

	[ProtoMember(1, Name = "update_buffs")]
	public List<WordBuffInfo> updateBuffs { get; } = new List<WordBuffInfo>();

	[ProtoMember(2, Name = "del_buffs")]
	public uint[] delBuffs { get; set; }

	[ProtoMember(3, Name = "forece_refresh")]
	public bool foreceRefresh
	{
		get
		{
			return __pbn__foreceRefresh == true;
		}
		set
		{
			__pbn__foreceRefresh = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetForeceRefresh(bool foreceRefresh)
	{
		if (!ProtoPoolBase.CheckDefault(foreceRefresh))
		{
			this.foreceRefresh = foreceRefresh;
		}
	}

	public bool ShouldSerializeForeceRefresh()
	{
		return __pbn__foreceRefresh.HasValue;
	}

	public void ResetForeceRefresh()
	{
		__pbn__foreceRefresh = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WordBuffInfo updateBuff in updateBuffs)
		{
			if (updateBuff != null)
			{
				ProtoFactory.Recycle(updateBuff);
			}
		}
		updateBuffs.Clear();
		delBuffs = null;
		ResetForeceRefresh();
	}
}
