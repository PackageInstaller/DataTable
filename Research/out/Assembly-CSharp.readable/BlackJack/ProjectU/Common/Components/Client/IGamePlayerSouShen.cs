using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSouShen : IGamePlayerSouShenBase
{
	SouShenCharacterMonsterRefinerCard _0024kcD(int p1);

	SouShenCharacterCard _0024KcD(int p1);

	SouShenMonsterCard _0024lcD(int p1);

	SouShenSpellCard _0024LcD(int p1);

	int _0024mcD(int p1);

	IStaticActor _0024jcD(int p1);

	IStaticActor _0024JcD(int p1);

	IStaticActor _0024ocD(int p1);

	IStaticActor _0024OcD(int p1);

	IStaticActor _0024pcD(int p1);

	bool _0024McD(int p1, out SouShenCharacterMonsterRefinerCard p2, out List<SouShenCharacterCard> p3, out List<SouShenMonsterCard> p4, out List<SouShenSpellCard> p5);

	SouShenCharacterCard _0024ncD(int p1, int p2);

	IStaticActor _0024NcD(int p1, int p2);

	SouShenCharacterMonsterRefinerCard _0024PcD(int p1);

	SouShenMonsterCard _0024qcD(int p1, int p2);

	SouShenSpellCard _0024QcD(int p1, int p2);

	IEnumerable<SouShenCharacterMonsterRefinerCard> _0024rcD();

	IEnumerable<int> _0024RcD();

	IEnumerable<SouShenCharacterCard> _0024scD();

	IEnumerable<int> _0024ScD();

	IEnumerable<SouShenMonsterCard> _0024tcD();

	IEnumerable<int> _0024TcD();

	IEnumerable<SouShenSpellCard> _0024ucD();

	IEnumerable<int> _0024UcD();

	void _0024vcD(SouShenCardGroupInfo p1);

	void _0024VcD(int p1, int p2, List<int> p3, List<int> p4);

	void _0024wcD(bool p1, int p2, int p3, bool p4);

	void _0024WcD(int p1, string p2);

	void _0024xcD(int p1, List<int> p2);

	void _0024ycD(List<int> p1);

	void _0024YcD(int p1, int p2, int p3, bool p4, bool p5);

	void _0024zcD(int p1);

	void _0024ZcD(int p1, List<int> p2);

	void _0024aCD(List<int> p1, List<BagItem> p2);

	void _0024ACD(int p1, SouShenCardGroupExportInfo p2);

	void _0024bCD(List<int> p1, DateTime p2);

	IEnumerable<SouShenMissionNPCInfo> _0024BCD();

	void _0024cCD(int p1);

	IEnumerable<SouShenBossChallengeInfo> _0024CCD();

	void _0024ECD(bool p1, int p2, int p3, int p4);

	void _0024fCD(BattleRecord p1, SouShenBattleResultInfo p2);

	IEnumerable<SouShenCardGroupInfo> _0024dCD();

	void _0024DCD(int p1);

	int _0024eCD();

	void _0024EcD(SouShenAchieveType p1);

	void _0024fcD(int p1);

	bool _0024FcD(int p1);

	bool _0024gcD(int p1);

	bool _0024GcD(int p1, SouShenExploreEventUnlockCondition p2);

	bool _0024hcD(int p1, out DateTime p2);

	void _0024HcD(int p1, List<BagItem> p2);

	bool _0024icD(int p1, out SouShenExploreClientData p2);

	void _0024FCD(List<BagItem> p1);

	void _0024gCD(SouShenPVPBattleReportInfo p1);

	IEnumerable<SouShenPVPBattleReportInfo> _0024GCD();

	void _0024hCD(SouShenCardPoolInfo p1, int p2, List<int> p3, List<int> p4, int p5);

	void _0024HCD(int p1);

	void _0024iCD(int p1);

	IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024ICD();

	bool _0024jCD();

	int _0024JCD();

	int _0024kCD();
}
