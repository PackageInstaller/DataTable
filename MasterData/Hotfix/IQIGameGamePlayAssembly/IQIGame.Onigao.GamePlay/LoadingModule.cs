using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LoadingModule : Singleton<LoadingModule>
{
	public enum LoadingType
	{
		None,
		CommonUI,
		MainCity,
		Level,
		Battle,
		Story,
		Login,
		Home,
		Puzzle,
		BattleInside
	}

	public ILoadingController current;

	private int _loadingVersion;

	private LoadingModule()
	{
	}

	public void PreShowLoading(GameplayAreaType targetGameplayArea, string customBgPath)
	{
		StartLoading(targetGameplayArea switch
		{
			GameplayAreaType.MainCity => LoadingType.MainCity, 
			GameplayAreaType.Level => LoadingType.Level, 
			GameplayAreaType.Home => LoadingType.Home, 
			_ => LoadingType.None, 
		}, customBgPath);
	}

	public void StartLoading(LoadingType type, string customBgPath)
	{
		if (current == null)
		{
			_loadingVersion++;
			if (_loadingVersion == 0)
			{
				_loadingVersion++;
			}
			switch (type)
			{
			case LoadingType.CommonUI:
			case LoadingType.MainCity:
			case LoadingType.Login:
			case LoadingType.Home:
				current = ClassPool.Get<CommonLoadingUIController>();
				break;
			case LoadingType.Level:
				current = ClassPool.Get<CommonLoadingUIController>();
				break;
			case LoadingType.Battle:
				current = ClassPool.Get<BattleLoading>();
				break;
			case LoadingType.Story:
				current = ClassPool.Get<StoryLoading>();
				break;
			case LoadingType.Puzzle:
				current = ClassPool.Get<PuzzleLoading>();
				break;
			case LoadingType.BattleInside:
				current = ClassPool.Get<BattleInsideLoading>();
				break;
			}
			ManagerCenter.Render.SetDynamicFrameRateEnabled(enabled: false);
			current?.Start(customBgPath);
		}
	}

	public int TryStartLoading(LoadingType type, string customBgPath)
	{
		if (current != null)
		{
			return 0;
		}
		int num = _loadingVersion + 1;
		if (num == 0)
		{
			num++;
		}
		try
		{
			StartLoading(type, customBgPath);
			return num;
		}
		catch
		{
			EndLoading(num);
			throw;
		}
	}

	public void EndLoading(int version)
	{
		if (version != 0 && version == _loadingVersion)
		{
			EndLoading();
		}
	}

	public void EndLoading()
	{
		if (current != null)
		{
			ILoadingController data = current;
			current = null;
			ManagerCenter.Render.SetDynamicFrameRateEnabled(enabled: true);
			ClassPool.PutAutoType(data);
		}
	}
}
