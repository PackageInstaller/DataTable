using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ILBAccumulateSelectCardOperationalActivityBase : ILBOperationalActivityBase
{
	bool _0024QJe();

	bool _0024rJe(int p1, AccumulateSelectCardReceiveRewardType p2, out int p3);

	List<AccumulateSelectCardPhaseInfo> _0024RJe();

	AccumulateSelectCardPhaseInfo _0024sJe(int p1);

	AccumulateSelectCardMilestoneInfo _0024SJe(int p1);

	int _0024tJe();

	DateTime _0024TJe(int p1);
}
