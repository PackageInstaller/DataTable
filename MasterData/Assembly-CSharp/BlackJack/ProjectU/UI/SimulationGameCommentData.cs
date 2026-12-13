using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public struct SimulationGameCommentData(int _1, bool _1, ConfigDataSimulationGameCommentInfo _1)
{
	public int CommentId { get; } = _1;

	public bool IsLiked { get; set; } = _1;

	public ConfigDataSimulationGameCommentInfo Conf { get; } = _1;
}
