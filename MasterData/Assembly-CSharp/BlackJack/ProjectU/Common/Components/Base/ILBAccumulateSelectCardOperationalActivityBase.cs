using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ILBAccumulateSelectCardOperationalActivityBase : ILBOperationalActivityBase
{
	bool _0024Pce();

	bool _0024qce(int _1, AccumulateSelectCardReceiveRewardType _1, out int _1);

	List<AccumulateSelectCardPhaseInfo> _0024Qce();

	AccumulateSelectCardPhaseInfo _0024rce(int _1);

	AccumulateSelectCardMilestoneInfo _0024Rce(int _1);

	int _0024sce();

	DateTime _0024Sce(int _1);
}
