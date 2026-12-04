using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroModule : Singleton<GetFirstHeroModule>
{
	public GetFirstHeroController mainController { get; private set; }

	private GetFirstHeroModule()
	{
	}

	public async UniTask Play()
	{
		if (mainController != null)
		{
			LogGame.LogError("已进入该场景");
			return;
		}
		mainController = new GetFirstHeroController();
		mainController.Init();
		await mainController.Enter();
		if (mainController != null)
		{
			await mainController.WaitLeave();
			if (mainController != null)
			{
				mainController.Dispose();
				mainController = null;
			}
		}
	}

	public void Shutdown()
	{
		mainController?.Dispose();
		mainController = null;
	}
}
