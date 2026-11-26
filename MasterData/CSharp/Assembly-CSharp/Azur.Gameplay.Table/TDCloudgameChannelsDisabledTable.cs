using System.Collections.Generic;
using Lens.Framework.Managers;
using MJUnionSDK;

namespace Azur.Gameplay.Table;

public class TDCloudgameChannelsDisabledTable : TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>
{
	protected override string tableName => "cloudgame_channels_disabled";

	protected override string fingerprint => "b58360c9df9b8b23a29d282bf1f3ca32";

	public static bool Match()
	{
		string channelCode = MJSDKManager.GetChannelCode();
		string subChannelCode = MJSDKManager.GetSubChannelCode();
		foreach (KeyValuePair<int, TDCloudgameChannelsDisabled> item in TDBaseTable<TDCloudgameChannelsDisabledTable, TDCloudgameChannelsDisabled, int>.GetInstance())
		{
			TDCloudgameChannelsDisabled value = item.Value;
			if (value.channelcode == channelCode && value.subchannelcode == subChannelCode && value.GetOstypePlatform() == AppConfigManager.Platform)
			{
				return true;
			}
		}
		return false;
	}

	protected override TDCloudgameChannelsDisabled OnGenData(TDCloudgameChannelsDisabled data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "channelcode", 1 },
			{ "subchannelcode", 2 },
			{ "ostype", 3 }
		};
	}
}
