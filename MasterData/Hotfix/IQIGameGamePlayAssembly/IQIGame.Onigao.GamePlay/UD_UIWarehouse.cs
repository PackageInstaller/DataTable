using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIWarehouse : UIBaseData
{
	public int index;

	public UD_UIWarehouse Sync(int index)
	{
		this.index = index;
		return this;
	}

	public void Clear()
	{
		index = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_UIWarehouse NewFromPool()
	{
		return ClassPool<UD_UIWarehouse>.Get();
	}
}
