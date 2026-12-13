using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerMissionBase
{
	IEnumerable<ILBGamePlayerProcessingMissionBase> _0024tRD();

	IEnumerable<ILBGamePlayerProcessingMissionBase> _0024TRD(MissionType _1);

	IEnumerable<int> _0024uRD();

	ILBGamePlayerProcessingMissionBase _0024URD(int _1);

	bool _0024ZRD(int _1);

	bool _0024asD(int _1);

	bool _0024vsD(int _1);

	bool _0024VsD(ILBGamePlayerProcessingMissionBase _1);

	int _0024wsD(int _1);

	NoviceStageStatus _0024WsD(int _1, int _1);

	List<ILBGamePlayerProcessingMissionBase> _0024xsD(int _1);

	List<int> _0024XsD(int _1);

	DateTime _0024ysD();

	bool _0024YsD();

	int _0024zsD();

	bool _0024ZsD(int _1, int _1, out int _1);

	int _0024aSD();

	int _0024ASD();

	int _0024bSD(int _1);

	DateTime _0024BSD();

	bool _0024cSD(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1 = true, bool _1 = false);

	void _0024vRD(IEnumerable<GlobalMissionInfo> _1);

	DateTime _0024VRD();

	bool _0024wRD();

	bool _0024WRD(int _1, bool _1, out int _1);

	bool _0024xRD(out int _1);

	bool _0024XRD(int _1, out int _1);

	GameFunctionType _0024Qtd(MissionType _1);

	bool _0024yRD(int _1, out int _1);

	void _0024YRD(int _1);
}
