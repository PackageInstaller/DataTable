namespace IQIGame.Onigao.Game;

public interface IUICreateConfig : IBaseUIConfig
{
	string prefabName { get; }

	string parentPath { get; }

	string prefabPath { get; }

	bool permanent { get; }

	bool isFullScreen { get; }

	UIBlurType blurType { get; }

	int blurDownSampling { get; }

	bool allowMultiple { get; }

	int businessType { get; }

	IUICreateConfig Init();
}
