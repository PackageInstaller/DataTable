using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public interface IBaseBattleCommandView : IReusableClassWithFree, IReusableClass
{
	int executorID { get; set; }

	bool finalBlow { get; set; }

	bool localCommand { get; }

	UniTask<bool> PlayUpdate(bool bExecuteNow);

	UniTask<bool> PlayUpdateByWait();
}
