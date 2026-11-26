using Azur.Gameplay.CommonSettle;

namespace Lens.Gameplay.Modules.Azur;

public interface IPlayableSuccessSettlePageHandler : IPlayableSettlePageHandler
{
	void ShowSuccessSettlePage(int playableId, PlayableSuccessSettlePageOptions options);
}
