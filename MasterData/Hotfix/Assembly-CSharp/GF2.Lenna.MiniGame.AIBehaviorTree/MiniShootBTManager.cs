using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

public class MiniShootBTManager
{
	private Dictionary<string, MiniShootAssetTrack> assetsTrack;

	public void OnPreLoad()
	{
		assetsTrack = new Dictionary<string, MiniShootAssetTrack>(50);
		LoadAsset<BehaviorSourceAsset>(Singleton<JIHMNDGPNMF>.Instance.LKKENKKIIDK("MiniMonsterMove"));
	}

	public void Release()
	{
		if (assetsTrack == null)
		{
			return;
		}
		foreach (KeyValuePair<string, MiniShootAssetTrack> item in assetsTrack)
		{
			item.Value.UnloadAsset();
		}
		assetsTrack.Clear();
	}

	public T LoadAsset<T>(string path) where T : Object
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (assetsTrack.TryGetValue(path, out var value))
		{
			value.TryGetValue(out var outValue);
			return outValue as T;
		}
		MiniShootAssetTrack miniShootAssetTrack = new MiniShootAssetTrack(path);
		assetsTrack.Add(path, miniShootAssetTrack);
		return miniShootAssetTrack.LoadAsset() as T;
	}

	public MiniShootBTManager()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
