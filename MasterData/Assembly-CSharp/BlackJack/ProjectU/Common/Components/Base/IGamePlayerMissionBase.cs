using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerMissionBase
{
	IEnumerable<ILBGamePlayerProcessingMissionBase> _0024KxD();

	IEnumerable<ILBGamePlayerProcessingMissionBase> _0024lxD(MissionType _1);

	IEnumerable<int> _0024LxD();

	ILBGamePlayerProcessingMissionBase _0024mxD(int _1);

	bool _0024rxD(int _1);

	bool _0024RxD(int _1);

	bool _0024MXD(int _1);

	bool _0024nXD(ILBGamePlayerProcessingMissionBase _1);

	int _0024NXD(int _1);

	NoviceStageStatus _0024oXD(int _1, int _1);

	List<ILBGamePlayerProcessingMissionBase> _0024OXD(int _1);

	List<int> _0024pXD(int _1);

	DateTime _0024PXD();

	bool _0024qXD();

	int _0024QXD();

	bool _0024rXD(int _1, int _1, out int _1);

	int _0024RXD();

	int _0024sXD();

	int _0024SXD(int _1);

	DateTime _0024tXD();

	bool _0024TXD(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1 = true, bool _1 = false);

	void _0024MxD(IEnumerable<GlobalMissionInfo> _1);

	DateTime _0024nxD();

	bool _0024NxD();

	bool _0024oxD(int _1, bool _1, out int _1);

	bool _0024OxD(out int _1);

	bool _0024pxD(int _1, out int _1);

	GameFunctionType _0024Ayd(MissionType _1);

	bool _0024PxD(int _1, out int _1);

	void _0024qxD(int _1);
}
