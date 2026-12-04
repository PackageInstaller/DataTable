using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class BattleLoading : ILoadingController, IReusableClass
{
	public uint MaxStore => 1u;

	public void Start(string customBgPath)
	{
	}

	public void UpdateProgress(float ratio)
	{
	}

	public void End()
	{
	}

	public void OnReset()
	{
		End();
	}
}
