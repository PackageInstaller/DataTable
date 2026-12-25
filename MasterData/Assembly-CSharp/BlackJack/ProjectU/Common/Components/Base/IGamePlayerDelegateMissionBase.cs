using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerDelegateMissionBase
{
	int _0024xQD();

	int _0024WQD();

	int _0024urD();

	IEnumerable<ILBProcessingDelegateMissionBase> _0024yQD();

	ILBProcessingDelegateMissionBase _0024YQD(int p1);

	PendingDelegateMissionInfo _0024zQD(int p1);

	bool _0024ErD(int p1, bool p2, List<int> p3, out bool p4, out int p5);

	bool _0024IrD(int p1, out int p2);

	bool _0024frD(int p1, out int p2);

	List<int> _0024FrD(int p1);

	bool _0024grD(int p1, out int p2);

	bool _0024GrD(int p1, out int p2);

	bool _0024erD(int p1);

	bool _0024CrD(int p1);

	void _0024drD(int p1);

	bool _0024hrD(List<DelegateAcceptCondInfo> p1, List<int> p2);

	List<WaitCooperateDelegateMissionInfo> _0024HrD();

	IEnumerable<PendingDelegateMissionInfo> _0024UrD();

	WaitCooperateDelegateMissionInfo _0024irD(int p1);

	bool _0024jrD(int p1, out int p2);

	void _0024JrD(int p1);

	bool _0024krD(string p1, int p2, out int p3);

	bool _0024KrD(int p1, out int p2);

	void _0024lrD(int p1, ulong p2);

	bool _0024LrD(int p1, out int p2);

	void _0024mrD(int p1, ulong p2);

	bool _0024MrD(int p1, out int p2);

	bool _0024nrD(int p1);

	int _0024NrD();

	int _0024orD();

	bool _0024srD(int p1, int p2, out int p3);

	int _0024SrD(ConfigDataDelegateMissionInfo p1, List<int> p2);

	bool _0024BrD(int p1);

	List<int> _0024crD(int p1);
}
