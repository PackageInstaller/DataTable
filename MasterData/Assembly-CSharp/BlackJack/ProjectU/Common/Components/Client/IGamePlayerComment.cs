using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerComment : IGamePlayerCommentBase
{
	List<CharCommentEntry> _0024Hvd(int _1, CommentType _1);

	void _0024ivd(int _1, CommentType _1, List<CharCommentEntry> _1);
}
