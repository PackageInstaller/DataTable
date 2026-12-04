using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_HeroInfo : UIBaseData
{
	public HeroData heroData { get; private set; }

	public bool isShowList { get; private set; }

	public int indexTab { get; private set; }

	public int heroTypeTab { get; private set; }

	public UD_HeroInfo Sync(HeroData heroData, bool isShowList, int heroTypeTab = 0, int indexTab = 0)
	{
		this.heroData = heroData;
		this.isShowList = isShowList;
		this.heroTypeTab = heroTypeTab;
		this.indexTab = indexTab;
		return this;
	}

	public void UpdateHeroData(HeroData heroData)
	{
		this.heroData = heroData;
	}

	public void UpdateIndexTab(int indexTab)
	{
		this.indexTab = indexTab;
	}

	public void Clear()
	{
		heroData = null;
		isShowList = false;
		indexTab = 0;
		heroTypeTab = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_HeroInfo NewFromPool()
	{
		return ClassPool.Get<UD_HeroInfo>();
	}
}
