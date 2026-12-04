using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public interface IBattleGuide
{
	int curIndex { get; set; }

	void OnUpdate(float deltaTime);

	UniTask StartGuide();

	void OnCommandStart(IBaseBattleCommandView cmd);

	void Cancel();
}
