using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerMissionBase
{
	IEnumerable<ILBGamePlayerProcessingMissionBase> _0024MyD();

	IEnumerable<ILBGamePlayerProcessingMissionBase> _0024nyD(MissionType p1);

	IEnumerable<int> _0024NyD();

	ILBGamePlayerProcessingMissionBase _0024oyD(int p1);

	bool _0024tyD(int p1);

	bool _0024TyD(int p1);

	bool _0024OYD(int p1);

	bool _0024pYD(ILBGamePlayerProcessingMissionBase p1);

	int _0024PYD(int p1);

	NoviceStageStatus _0024qYD(int p1, int p2);

	List<ILBGamePlayerProcessingMissionBase> _0024QYD(int p1);

	List<int> _0024rYD(int p1);

	DateTime _0024RYD();

	bool _0024sYD();

	int _0024SYD();

	bool _0024tYD(int p1, int p2, out int p3);

	int _0024TYD();

	int _0024uYD();

	int _0024UYD(int p1);

	DateTime _0024vYD();

	bool _0024VYD(int p1, out ILBGamePlayerProcessingMissionBase p2, out int p3, bool p4 = true, bool p5 = false);

	void _0024OyD(IEnumerable<GlobalMissionInfo> p1);

	DateTime _0024pyD();

	bool _0024PyD();

	bool _0024qyD(int p1, bool p2, out int p3);

	bool _0024QyD(out int p1);

	bool _0024ryD(int p1, out int p2);

	GameFunctionType _0024Czd(MissionType p1);

	bool _0024RyD(int p1, out int p2);

	void _0024syD(int p1);
}
