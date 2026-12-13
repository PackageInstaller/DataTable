using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompActorContainer : IBattleCompBase, IBattleActorContainer, IBattleEventProcessor
{
	BattleTeamBase _0024DQC(int _1, BattleTeamType _1, bool _1 = false);

	BattleTeamPlayer _0024XqC(BattleTeamType _1, ControllerId _1);

	BattleActorPlayer _0024yqC(BattleActorSourceType _1, BattleTeamPlayer _1, CharInstanceInfo _1, BattleActorPose _1, int _1 = 0, int? _1 = null, int? _1 = 0);

	BattleTeamNpcDefault _0024eQC(BattleTeamType _1, TeamAIType _1, int _1);

	BattleActorBase _0024YqC(BattleActorSourceType _1, BattleTeamType _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, Grid2D _1, int _1 = 0);

	BattleActorBase _0024zqC(BattleActorSourceType _1, BattleTeamType _1, int _1, CharInstanceInfo _1, int _1, Grid2D _1, int _1 = 0, Dictionary<PropertiesId, Fix64> _1 = null);

	void _0024AQC(BattleActorBase _1);

	BattleActorFacilitie _0024zPC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = 0, int _1 = 0, BattleActorChar _1 = null, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null);

	BattleActorGroundBuf _0024ZPC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1, BattleActorBase _1 = null);

	bool _0024aqC(BattleDir _1, Grid2D _1, int _1);

	bool _0024AqC(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1);

	BattleActorWeatherBuf _0024fqC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1);

	BattleActorEnclosureBuf _0024YPC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1);

	BattleActorFaBao _0024ZqC(BattleActorSourceType _1, BattleTeamPlayer _1, FaBaoInstanceInfo _1, int _1, int _1 = 0);

	BattleActorBase _0024aQC(BattleActorSourceType _1, int _1, BattleTeamBase _1, Grid2D _1);

	void _0024bQC(BattleActorBase _1);

	void _0024BQC();

	void _0024EQC(int _1);

	void _0024fQC(int _1);

	void _0024cQC(BattleActorChar _1, BattleActorPose _1);

	void _0024CQC(BattleActorBase _1, BattleActorBase _1);

	int _0024TqC(BattleTeamType _1, bool _1 = false, bool _1 = false);

	int _0024uqC(BattleTeamType _1, List<int> _1, bool _1 = false, bool _1 = false);

	int _0024UqC(BattleCamp _1, bool _1 = false);

	int _0024vqC(int _1);

	void _0024VqC(BattleTeamPlayer _1, string _1);

	bool _0024wqC(ControllerId _1);

	void _0024OqC(bool _1 = false, Action<BattleActorChar> _1 = null);

	void _0024pqC(BattleActorBase _1);

	void _0024PqC(BattleActorBase _1);

	List<BattleActorBase> _0024qqC();

	void _0024QqC(int _1);

	void _0024rqC(int _1);

	BattleActorBase _0024bqC(int _1, int _1, BattleTeamBase _1, Grid2D _1);

	BattleActorBase _0024cqC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1);

	BattleActorBase _0024CqC(BattleSouShenCard _1);

	BattleActorBase _0024dqC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1);

	BattleActorBase _0024DqC(BattleSouShenCard _1);

	IEnumerable<BattleActorSouShenCharacterBase> _0024eqC(ControllerId _1, SouShenCardType _1);

	BattleActorBase _0024EqC(ControllerId _1);
}
