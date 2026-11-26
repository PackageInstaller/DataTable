using Azur.Core.MMap;
using Lens.Framework.Managers;

namespace Azur.Gameplay.Table;

public struct TDCloudgameChannelsDisabled
{
	public int rowOffset;

	public int id => TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance().GetInt(rowOffset, 0);

	public string channelcode => TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString channelcodeVStr => TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance().GetVString(rowOffset, 1);

	public string subchannelcode => TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString subchannelcodeVStr => TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance().GetVString(rowOffset, 2);

	public int ostype => TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance().GetInt(rowOffset, 3);

	public EAppPlatform GetOstypePlatform()
	{
		return (EAppPlatform)(1 << ostype);
	}

	public static bool operator ==(TDCloudgameChannelsDisabled left, TDCloudgameChannelsDisabled right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCloudgameChannelsDisabled left, TDCloudgameChannelsDisabled right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCloudgameChannelsDisabled? left, TDCloudgameChannelsDisabled? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDCloudgameChannelsDisabled? left, TDCloudgameChannelsDisabled? right)
	{
		return !(left == right);
	}
}
