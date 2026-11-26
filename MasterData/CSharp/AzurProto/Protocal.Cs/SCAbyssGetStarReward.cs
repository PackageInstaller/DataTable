using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssGetStarReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private AbyssModeType? __pbn__mode;

	[ProtoMember(1, Name = "mode")]
	[DefaultValue(AbyssModeType.AbyssModeNull)]
	public AbyssModeType mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	[ProtoMember(2, Name = "reward_info")]
	public AbyssStarRewardInfo rewardInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(AbyssModeType mode)
	{
		if (!ProtoPoolBase.CheckDefault(in mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		if (rewardInfo != null)
		{
			ProtoFactory.Recycle(rewardInfo);
			rewardInfo = null;
		}
	}
}
