using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompActorContainer : IBattleCompBase, IBattleActorContainer, IBattleEventProcessor
{
	BattleTeamBase _0024gvC(int _1, BattleTeamType _1, bool _1 = false);

	BattleTeamPlayer _0024avC(BattleTeamType _1, ControllerId _1);

	BattleActorPlayer _0024AvC(BattleActorSourceType _1, BattleTeamPlayer _1, CharInstanceInfo _1, BattleActorPose _1, int _1 = 0, int? _1 = null, int? _1 = 0);

	BattleTeamNpcDefault _0024GvC(BattleTeamType _1, TeamAIType _1, int _1);

	BattleActorBase _0024bvC(BattleActorSourceType _1, BattleTeamType _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, Grid2D _1, int _1 = 0);

	BattleActorBase _0024BvC(BattleActorSourceType _1, BattleTeamType _1, int _1, CharInstanceInfo _1, int _1, Grid2D _1, int _1 = 0, Dictionary<PropertiesId, Fix64> _1 = null);

	void _0024dvC(BattleActorBase _1);

	BattleActorFacilitie _0024BUC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, BattleDir _1, int _1 = 0, int _1 = 0, BattleActorChar _1 = null, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null);

	BattleActorGroundBuf _0024cUC(BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1, BattleActorBase _1 = null);

	bool _0024CUC(BattleDir _1, Grid2D _1, int _1);

	bool _0024dUC(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1);

	BattleActorWeatherBuf _0024HUC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1);

	BattleActorEnclosureBuf _0024bUC(BattleActorBase _1, BattleActorSourceType _1, int _1, int _1, int _1, Grid2D _1, int _1 = 0, int _1 = -1);

	BattleActorFaBao _0024cvC(BattleActorSourceType _1, BattleTeamPlayer _1, FaBaoInstanceInfo _1, int _1, int _1 = 0);

	BattleActorBase _0024CvC(BattleActorSourceType _1, int _1, BattleTeamBase _1, Grid2D _1);

	void _0024DvC(BattleActorBase _1);

	void _0024evC();

	void _0024hvC(int _1);

	void _0024HvC(int _1);

	void _0024EvC(BattleActorChar _1, BattleActorPose _1);

	void _0024fvC(BattleActorBase _1, BattleActorBase _1);

	int _0024wUC(BattleTeamType _1, bool _1 = false, bool _1 = false);

	int _0024WUC(BattleTeamType _1, List<int> _1, bool _1 = false, bool _1 = false);

	int _0024xUC(BattleCamp _1, bool _1 = false);

	int _0024XUC(int _1);

	void _0024yUC(BattleTeamPlayer _1, string _1);

	bool _0024YUC(ControllerId _1);

	void _0024rUC(bool _1 = false, Action<BattleActorChar> _1 = null);

	void _0024RUC(BattleActorBase _1);

	void _0024sUC(BattleActorBase _1);

	List<BattleActorBase> _0024SUC();

	void _0024tUC(int _1);

	void _0024TUC(int _1);

	BattleActorBase _0024DUC(int _1, int _1, BattleTeamBase _1, Grid2D _1);

	BattleActorBase _0024EUC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1);

	BattleActorBase _0024fUC(BattleSouShenCard _1);

	BattleActorBase _0024FUC(BattleSouShenCard _1, BattleTeamBase _1, Grid2D _1);

	BattleActorBase _0024gUC(BattleSouShenCard _1);

	IEnumerable<BattleActorSouShenCharacterBase> _0024GUC(ControllerId _1, SouShenCardType _1);

	BattleActorBase _0024hUC(ControllerId _1);
}
