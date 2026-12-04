using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public interface IGameplayArea
{
	GameplayAreaType areaType { get; }

	UniTask OnEnter(object userData);

	void OnLeave();
}
