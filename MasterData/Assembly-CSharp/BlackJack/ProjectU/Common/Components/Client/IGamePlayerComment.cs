using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerComment : IGamePlayerCommentBase
{
	List<CharCommentEntry> _0024Jwd(int p1, CommentType p2);

	void _0024kwd(int p1, CommentType p2, List<CharCommentEntry> p3);
}
