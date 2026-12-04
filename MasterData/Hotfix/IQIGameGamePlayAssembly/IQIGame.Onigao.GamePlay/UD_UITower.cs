using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UITower : UIBaseData
{
	public int tower;

	public int selectLayer;

	public UD_UITower Sync(int tower, int selectLayer = 0)
	{
		this.tower = tower;
		this.selectLayer = selectLayer;
		return this;
	}

	public void Clear()
	{
		tower = 0;
		selectLayer = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_UITower NewFromPool()
	{
		return ClassPool<UD_UITower>.Get();
	}
}
