using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class StoryActionGlobal
{
	private static Dictionary<int, StoryActionConfig> _actionDict = new Dictionary<int, StoryActionConfig>();

	public static Dictionary<int, StoryActionConfig> actionDict => _actionDict;

	public static StoryActionConfig Get(int actionID)
	{
		if (_actionDict.TryGetValue(actionID, out var value))
		{
			return value;
		}
		StoryContext context = Singleton<StoryManager>.Instance.context;
		LogGame.LogError(string.Format("未获取到剧情行为{0}，{1}", actionID, (context != null) ? $"当前正在播放剧情{context.storyName}-下标[{context.curIndex}]" : "null"));
		return null;
	}

	public static void Clear()
	{
		_actionDict.Clear();
	}

	public static async UniTask Load()
	{
		if (_actionDict.Count > 0)
		{
			return;
		}
		ResLoader rLoader = ResLoader.Create();
		TextAsset textAsset = await rLoader.LoadABAssetAwait<TextAsset>("Res/12_ModuleCfg/StoryAction/StoryAction.bytes");
		byte[] array = ((!(textAsset != null)) ? Array.Empty<byte>() : textAsset.bytes);
		if (array.Length != 0)
		{
			ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(array.Length);
			byteBuf.Replace(array);
			List<StoryActionConfig> list = byteBuf.DeSerializeList<StoryActionConfig>();
			ThreadLocalTemporalByteBufPool.Free(byteBuf);
			_actionDict.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				_actionDict.TryAdd(list.get_Item(i).id, list.get_Item(i));
			}
		}
		rLoader?.Put2Pool();
	}
}
