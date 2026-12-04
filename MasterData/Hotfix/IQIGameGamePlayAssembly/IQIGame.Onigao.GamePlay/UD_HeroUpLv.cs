using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroUpLv : UIBaseData
{
	private List<int> lastLvAttributeValues;

	public HeroData heroData { get; private set; }

	public bool isUpAwaken { get; private set; }

	public int lastLv { get; private set; }

	public UD_HeroUpLv SyncUpAwakenLevel(HeroData heroData, int lastLv)
	{
		this.heroData = heroData;
		this.lastLv = lastLv;
		isUpAwaken = true;
		return this;
	}

	public UD_HeroUpLv SyncUpLeve(HeroData heroData, int lastLv, List<int> lastAttributes)
	{
		this.heroData = heroData;
		this.lastLv = lastLv;
		isUpAwaken = false;
		lastLvAttributeValues = lastAttributes;
		return this;
	}

	public int GetAttributeValue(int index)
	{
		if (lastLvAttributeValues != null && index < lastLvAttributeValues.Count)
		{
			return lastLvAttributeValues.get_Item(index);
		}
		return 0;
	}

	public void Clear()
	{
		heroData = null;
		lastLv = 0;
		isUpAwaken = false;
		if (lastLvAttributeValues != null)
		{
			ListPool<int>.Put(lastLvAttributeValues);
		}
		lastLvAttributeValues = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_HeroUpLv NewFromPool()
	{
		return ClassPool<UD_HeroUpLv>.Get();
	}
}
