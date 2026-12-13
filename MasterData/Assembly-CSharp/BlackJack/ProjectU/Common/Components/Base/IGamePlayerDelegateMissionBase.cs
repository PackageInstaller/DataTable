using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerDelegateMissionBase
{
	int _0024vPD();

	int _0024UPD();

	int _0024sqD();

	IEnumerable<ILBProcessingDelegateMissionBase> _0024wPD();

	ILBProcessingDelegateMissionBase _0024WPD(int _1);

	PendingDelegateMissionInfo _0024xPD(int _1);

	bool _0024CqD(int _1, bool _1, List<int> _1, out bool _1, out int _1);

	bool _0024GqD(int _1, out int _1);

	bool _0024dqD(int _1, out int _1);

	List<int> _0024DqD(int _1);

	bool _0024eqD(int _1, out int _1);

	bool _0024EqD(int _1, out int _1);

	bool _0024cqD(int _1);

	bool _0024AqD(int _1);

	void _0024bqD(int _1);

	bool _0024fqD(List<DelegateAcceptCondInfo> _1, List<int> _1);

	List<WaitCooperateDelegateMissionInfo> _0024FqD();

	IEnumerable<PendingDelegateMissionInfo> _0024SqD();

	WaitCooperateDelegateMissionInfo _0024gqD(int _1);

	bool _0024hqD(int _1, out int _1);

	void _0024HqD(int _1);

	bool _0024iqD(string _1, int _1, out int _1);

	bool _0024IqD(int _1, out int _1);

	void _0024jqD(int _1, ulong _1);

	bool _0024JqD(int _1, out int _1);

	void _0024kqD(int _1, ulong _1);

	bool _0024KqD(int _1, out int _1);

	bool _0024lqD(int _1);

	int _0024LqD();

	int _0024mqD();

	bool _0024qqD(int _1, int _1, out int _1);

	int _0024QqD(ConfigDataDelegateMissionInfo _1, List<int> _1);

	bool _0024ZPD(int _1);

	List<int> _0024aqD(int _1);
}
