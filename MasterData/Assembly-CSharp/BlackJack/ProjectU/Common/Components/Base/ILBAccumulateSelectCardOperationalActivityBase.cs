using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ILBAccumulateSelectCardOperationalActivityBase : ILBOperationalActivityBase
{
	bool _0024BIe();

	bool _0024cIe(int _1, AccumulateSelectCardReceiveRewardType _1, out int _1);

	List<AccumulateSelectCardPhaseInfo> _0024CIe();

	AccumulateSelectCardPhaseInfo _0024dIe(int _1);

	AccumulateSelectCardMilestoneInfo _0024DIe(int _1);

	int _0024eIe();

	DateTime _0024EIe(int _1);
}
