using System.Collections.Generic;

namespace Azur.Gameplay.Core.Net;

public class NetDefine
{
	public static IReadOnlyList<EGameNetEvent> EGameNetStatusList = new List<EGameNetEvent>
	{
		EGameNetEvent.None,
		EGameNetEvent.Connecting,
		EGameNetEvent.Recovery,
		EGameNetEvent.InGame
	};

	public static readonly HashSet<int> NetErrCodeIgnoreSet = new HashSet<int> { 12016, 21160, 12030, 21111 };
}
