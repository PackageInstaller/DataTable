using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SoulData : IReusableClass
{
	private SkinData _cacheDefaultSkin;

	private CfgSoul _cfgSoul;

	public int cid { get; private set; }

	public int skinCid { get; private set; }

	public int homeSkinCid { get; private set; }

	public int favorLv { get; private set; }

	public int favor { get; private set; }

	public int favorMaxLv { get; private set; }

	public bool smsCare { get; private set; }

	public Dictionary<int, SoulMemoryChapterData> memoryChapters { get; private set; } = new Dictionary<int, SoulMemoryChapterData>();

	public HashSet<int> unlockPlotGroup { get; private set; } = new HashSet<int>();

	public HashSet<int> plotChapterCompleted { get; private set; } = new HashSet<int>();

	public CfgSoul cfgSoul
	{
		get
		{
			if (_cfgSoul == null)
			{
				_cfgSoul = TableCenter.soul.Get(cid);
			}
			return _cfgSoul;
		}
	}

	private SkinData cacheDefaultSkin
	{
		get
		{
			if (_cacheDefaultSkin == null)
			{
				_cacheDefaultSkin = ClassPool<SkinData>.Get();
				_cacheDefaultSkin.Update(cfgSoul.DefaultSkin);
			}
			return _cacheDefaultSkin;
		}
	}

	public uint MaxStore => 100u;

	public void Update(SoulPOD pod)
	{
		Update(pod.cid, pod.skinCid, pod.homeSkinCid, pod.favor, pod.favorLv, pod.favorMaxLv);
		smsCare = pod.smsCare;
		foreach (KeyValuePair<int, SoulMemoryChapterData> memoryChapter in memoryChapters)
		{
			ClassPool<SoulMemoryChapterData>.Put(memoryChapter.Value);
		}
		memoryChapters.Clear();
		if (pod.unsafe_memory != null)
		{
			foreach (KeyValuePair<int, bool> item in pod.unsafe_memory)
			{
				SoulMemoryChapterData soulMemoryChapterData = ClassPool<SoulMemoryChapterData>.Get();
				soulMemoryChapterData.Update(item.Key, item.Value);
				memoryChapters.set_Item(item.Key, soulMemoryChapterData);
			}
		}
		unlockPlotGroup.Clear();
		unlockPlotGroup.AddRange(pod.unlockPlotGroup);
		plotChapterCompleted.Clear();
		plotChapterCompleted.AddRange(pod.completedPlotChapter);
	}

	private void Update(int cid, int skinCid = 0, int homeSkinCid = 0, int favor = 0, int favorLv = 0, int favorMaxLv = 0)
	{
		this.cid = cid;
		this.skinCid = ((skinCid == 0) ? cfgSoul.DefaultSkin : skinCid);
		this.homeSkinCid = ((homeSkinCid == 0) ? this.skinCid : homeSkinCid);
		if (favor != 0)
		{
			this.favor = favor;
		}
		if (favorLv != 0)
		{
			this.favorLv = favorLv;
		}
		if (favorMaxLv != 0)
		{
			this.favorMaxLv = favorMaxLv;
		}
	}

	public void UpdateFavor(int favor, int favorLevel, int favorMaxLv)
	{
		this.favor = favor;
		favorLv = favorLevel;
		this.favorMaxLv = favorMaxLv;
	}

	public void UpdateSkin(int skinCid)
	{
		this.skinCid = skinCid;
	}

	public void AddSoulPlot(int plotId)
	{
		plotChapterCompleted.Add(plotId);
	}

	public SkinData GetUsingSkin()
	{
		return GetSkin(skinCid);
	}

	public SkinData GetUsingHomeSkin()
	{
		return GetSkin(homeSkinCid);
	}

	private SkinData GetSkin(int skinCid)
	{
		if (skinCid == cacheDefaultSkin.cid)
		{
			return cacheDefaultSkin;
		}
		if (GameDataCenter.PlayerData.skin.skins.TryGetValue(skinCid, out var value))
		{
			return value;
		}
		return null;
	}

	public void GetSkis(List<SkinData> result, SkinFuncModuleType type)
	{
		result.Add(cacheDefaultSkin);
		if (GameDataCenter.PlayerData.skin.soulSkinMap.TryGetValue(cid, out var value))
		{
			foreach (SkinData item in value)
			{
				if (SkinUtil.MatchModule(item.cid, type))
				{
					result.Add(item);
				}
			}
		}
		List<HeroData> list = ListPool<HeroData>.Get();
		Singleton<HeroModule>.Instance.GetOwnHeros(HeroClassType.None, list);
		for (int i = 0; i < list.Count; i++)
		{
			HeroData rHero = list.get_Item(i);
			if (rHero.cfgData.SoulId == cid && SkinUtil.MatchModule(rHero.cfgData.DefaultSkin, type) && result.Find((SkinData x) => x.cid == rHero.cfgData.DefaultSkin) == null)
			{
				result.Add(rHero.cacheDefaultSkin);
			}
		}
		ListPool<HeroData>.Put(list);
	}

	public void OnReset()
	{
		cid = 0;
		skinCid = 0;
		homeSkinCid = 0;
		smsCare = false;
		if (_cacheDefaultSkin != null)
		{
			ClassPool<SkinData>.Put(_cacheDefaultSkin);
			_cacheDefaultSkin = null;
		}
		_cfgSoul = null;
		favorLv = 0;
		favor = 0;
		favorMaxLv = 0;
		foreach (KeyValuePair<int, SoulMemoryChapterData> memoryChapter in memoryChapters)
		{
			ClassPool<SoulMemoryChapterData>.Put(memoryChapter.Value);
		}
		memoryChapters.Clear();
		unlockPlotGroup.Clear();
		plotChapterCompleted.Clear();
	}
}
