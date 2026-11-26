using Azur.Gameplay.CommonSettle;

namespace Lens.Gameplay.Modules.Azur;

public interface IPlayableFailSettlePageHandler : IPlayableSettlePageHandler
{
	void ShowFailSettlePage(int playableId, PlayableFailSettlePageOptions options);
}
