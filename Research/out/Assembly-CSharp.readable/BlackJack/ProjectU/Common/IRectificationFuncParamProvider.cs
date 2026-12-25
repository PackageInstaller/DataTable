using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IRectificationFuncParamProvider
{
	IEnumerable<RectificationParam> GetRectificationParams();
}
