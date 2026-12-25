using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompActorContainer : IBattleCompBase, IBattleActorContainer, IBattleEventProcessor
{
	BattleTeamBase _0024GwC(int p1, BattleTeamType p2, bool p3 = false);

	BattleTeamPlayer _0024AwC(BattleTeamType p1, ControllerId p2);

	BattleActorPlayer _0024bwC(BattleActorSourceType p1, BattleTeamPlayer p2, CharInstanceInfo p3, BattleActorPose p4, int p5 = 0, int? p6 = null, int? p7 = 0);

	BattleTeamNpcDefault _0024hwC(BattleTeamType p1, TeamAIType p2, int p3);

	BattleActorBase _0024BwC(BattleActorSourceType p1, BattleTeamType p2, int p3, int p4, int p5, int p6, Dictionary<PropertiesId, Fix64> p7, Grid2D p8, int p9 = 0);

	BattleActorBase _0024cwC(BattleActorSourceType p1, BattleTeamType p2, int p3, CharInstanceInfo p4, int p5, Grid2D p6, int p7 = 0, Dictionary<PropertiesId, Fix64> p8 = null);

	void _0024DwC(BattleActorBase p1);

	BattleActorFacilitie _0024cVC(BattleActorSourceType p1, int p2, int p3, int p4, Grid2D p5, BattleDir p6, int p7 = 0, int p8 = 0, BattleActorChar p9 = null, bool p10 = false, Dictionary<PropertiesId, Fix64> p11 = null);

	BattleActorGroundBuf _0024CVC(BattleActorSourceType p1, int p2, int p3, int p4, Grid2D p5, int p6 = 0, int p7 = -1, BattleActorBase p8 = null);

	bool _0024dVC(BattleDir p1, Grid2D p2, int p3);

	bool _0024DVC(BattleDir p1, Grid2D p2, int p3, BattleActorBase p4, BattleActorGroundBuf p5);

	BattleActorWeatherBuf _0024iVC(BattleActorBase p1, BattleActorSourceType p2, int p3, int p4, int p5, Grid2D p6, int p7 = 0, int p8 = -1);

	BattleActorEnclosureBuf _0024BVC(BattleActorBase p1, BattleActorSourceType p2, int p3, int p4, int p5, Grid2D p6, int p7 = 0, int p8 = -1);

	BattleActorFaBao _0024CwC(BattleActorSourceType p1, BattleTeamPlayer p2, FaBaoInstanceInfo p3, int p4, int p5 = 0);

	BattleActorBase _0024dwC(BattleActorSourceType p1, int p2, BattleTeamBase p3, Grid2D p4);

	void _0024ewC(BattleActorBase p1);

	void _0024EwC();

	void _0024HwC(int p1);

	void _0024iwC(int p1);

	void _0024fwC(BattleActorChar p1, BattleActorPose p2);

	void _0024FwC(BattleActorBase p1, BattleActorBase p2);

	int _0024WVC(BattleTeamType p1, bool p2 = false, bool p3 = false);

	int _0024xVC(BattleTeamType p1, List<int> p2, bool p3 = false, bool p4 = false);

	int _0024XVC(BattleCamp p1, bool p2 = false);

	int _0024yVC(int p1);

	void _0024YVC(BattleTeamPlayer p1, string p2);

	bool _0024zVC(ControllerId p1);

	void _0024RVC(bool p1 = false, Action<BattleActorChar> p2 = null);

	void _0024sVC(BattleActorBase p1);

	void _0024SVC(BattleActorBase p1);

	List<BattleActorBase> _0024tVC();

	void _0024TVC(int p1);

	void _0024uVC(int p1);

	BattleActorBase _0024eVC(int p1, int p2, BattleTeamBase p3, Grid2D p4);

	BattleActorBase _0024fVC(BattleSouShenCard p1, BattleTeamBase p2, Grid2D p3);

	BattleActorBase _0024FVC(BattleSouShenCard p1);

	BattleActorBase _0024gVC(BattleSouShenCard p1, BattleTeamBase p2, Grid2D p3);

	BattleActorBase _0024GVC(BattleSouShenCard p1);

	IEnumerable<BattleActorSouShenCharacterBase> _0024hVC(ControllerId p1, SouShenCardType p2);

	BattleActorBase _0024HVC(ControllerId p1);
}
