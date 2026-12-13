using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ISouShenDataContainerBase
{
	SouShenGuildHallInfo _0024lHE();

	IEnumerable<SouShenCardGroupInfo> _0024LHE();

	int _0024mHE();

	int _0024MHE(int _1);

	SouShenCardGroupInfo _0024nHE(int _1);

	bool _0024NHE(List<int> _1);

	void _0024oHE(List<int> _1);

	List<int> _0024OHE();

	SouShenCardGroupInfo _0024pHE(int _1);

	void _0024PHE(int _1);

	void _0024qHE(int _1, string _1);

	void _0024QHE(bool _1, int _1, int _1, bool _1);

	void _0024rHE(int _1, int _1, int _1, bool _1, bool _1);

	void _0024RHE(int _1, int _1, int _1, int _1);

	void _0024sHE(int _1, SouShenCardGroupExportInfo _1);

	int _0024SHE(int _1, SouShenCardType _1);

	int _0024tHE(int _1, SouShenCardType _1, int _1);

	void _0024THE(int _1, SouShenCardType _1, int _1);

	void _0024uHE(int _1);

	void _0024UHE(SouShenGuildHallMonsterRefinerInfo _1);

	void _0024vHE(DateTime _1);

	void _0024VHE(List<int> _1);

	void _0024wHE(int _1, DateTime _1, List<int> _1);

	void _0024WHE(SouShenMissionNPCInfo _1);

	void _0024xHE(int _1);

	void _0024XHE(SouShenBossChallengeInfo _1);

	void _0024yHE(int _1, int _1);

	void _0024YHE(int _1);

	void _0024zHE(SouShenAchieveType _1);

	bool _0024ZHE(SouShenAchieveType _1);

	void _0024aiE(SouShenAchieveType _1, int _1);

	int _0024AiE(SouShenAchieveType _1);

	void _0024biE(int _1);

	bool _0024BiE(int _1);

	void _0024ciE(int _1);

	void _0024CiE(List<int> _1, DateTime _1);

	bool _0024diE(int _1, out DateTime _1);

	void _0024DiE(int _1);

	void _0024eiE(int _1, DateTime? _1);

	void _0024EiE(SouShenPVPBattleReportInfo _1, int _1);

	SouShenPVPBattleReportInfo _0024fiE(ulong _1);

	SouShenCardPoolInfo _0024FiE(int _1);

	void _0024giE(int _1, bool _1, DateTime _1);

	int _0024GiE(SouShenSelectCardPoolType _1);

	void _0024hiE(SouShenSelectCardPoolType _1, int _1);

	SouShenActiveTaskInfo _0024HiE();

	void _0024iiE();

	void _0024IiE(DateTime _1);

	void _0024jiE(int _1);
}
