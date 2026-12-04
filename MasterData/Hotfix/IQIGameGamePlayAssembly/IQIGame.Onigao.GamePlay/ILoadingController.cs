using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public interface ILoadingController : IReusableClass
{
	void Start(string customBgPath);

	void UpdateProgress(float ratio);

	void End();
}
