using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class BattleSceneGlobal
{
	private static Dictionary<string, BattleSceneConfig> _config = new Dictionary<string, BattleSceneConfig>();

	public static BattleSceneConfig GetSceneConfig(string sceneName)
	{
		if (_config.Count <= 0)
		{
			Initialize();
		}
		if (_config.TryGetValue(sceneName, out var value))
		{
			return value;
		}
		return null;
	}

	public static void Clear()
	{
		_config.Clear();
	}

	public static List<BattleSceneConfig> LoadAll()
	{
		ResLoader resLoader = ResLoader.Create();
		TextAsset textAsset = resLoader.LoadABAsset<TextAsset>("Res/12_ModuleCfg/Battle/BattleSceneConfig.bytes");
		byte[] array = ((!(textAsset != null)) ? Array.Empty<byte>() : textAsset.bytes);
		if (array.Length != 0)
		{
			ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(array.Length);
			byteBuf.Replace(array);
			List<BattleSceneConfig> result = byteBuf.DeSerializeList<BattleSceneConfig>();
			ThreadLocalTemporalByteBufPool.Free(byteBuf);
			resLoader?.Put2Pool();
			return result;
		}
		resLoader?.Put2Pool();
		return new List<BattleSceneConfig>();
	}

	public static void Initialize()
	{
		List<BattleSceneConfig> list = LoadAll();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				_config.TryAdd(list.get_Item(i).sceneName, list.get_Item(i));
			}
		}
	}
}
