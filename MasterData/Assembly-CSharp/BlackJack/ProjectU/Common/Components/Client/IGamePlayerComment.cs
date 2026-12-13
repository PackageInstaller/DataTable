using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerComment : IGamePlayerCommentBase
{
	List<CharCommentEntry> _0024DQd(int _1, CommentType _1);

	void _0024eQd(int _1, CommentType _1, List<CharCommentEntry> _1);
}
