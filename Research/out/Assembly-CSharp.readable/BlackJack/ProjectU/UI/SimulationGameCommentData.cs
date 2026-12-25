using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public struct SimulationGameCommentData(int p1, bool p2, ConfigDataSimulationGameCommentInfo p3)
{
	public int CommentId { get; } = p1;

	public bool IsLiked { get; set; } = p2;

	public ConfigDataSimulationGameCommentInfo Conf { get; } = p3;
}
