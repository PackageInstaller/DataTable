using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleFormationSetupBase
{
	bool _0024CtC();

	bool _0024dtC();

	bool _0024DtC(ControllerId _1);

	List<ConfActorPose> _0024etC();

	List<ConfActorPose> _0024EtC();

	List<ConfActorPose> _0024ftC(ControllerId _1);

	bool _0024gtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1);

	bool _0024GtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1);

	bool _0024itC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024ItC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024jtC(BattleTeamBase _1, int _1, Grid2D _1, out int _1);

	bool _0024JtC(BattleTeamBase _1, int _1, Grid2D _1, out int _1);

	bool _0024ktC(ControllerId _1, int _1, out int _1);

	bool _0024KtC(ControllerId _1, int _1, out int _1);

	bool _0024ltC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1);

	bool _0024LtC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1);

	bool _0024mtC(ControllerId _1, int _1, out int _1);

	bool _0024MtC(ControllerId _1, int _1, out int _1);

	bool _0024ntC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1);

	bool _0024NtC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1);

	bool _0024otC(ControllerId _1, int _1, int _1, out int _1);

	bool _0024OtC(ControllerId _1, int _1, int _1, out int _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024rPC(ControllerId _1);

	bool _0024ptC(ControllerId _1, int _1, int _1, out int _1);

	bool _0024PtC(ControllerId _1, int _1, int _1, out int _1);

	bool _0024YtC(IBattleActorChar _1);

	bool _0024ztC(IBattleActorChar _1);

	bool _0024qtC(ControllerId _1, out int _1);

	bool _0024lSC(ControllerId _1, out int _1);

	bool _0024LSC(ControllerId _1, out int _1);

	bool _0024QtC(ControllerId _1, out int _1);

	List<int> _0024rtC(string _1);

	List<int> _0024qSC(ControllerId _1);

	IList<int> _0024QSC(string _1);

	int _0024rSC(string _1);

	int _0024RSC(ControllerId _1);

	FormationPlayerInfo _0024sSC(ControllerId _1);

	PlayerTeamBattleFormationInfo _0024StC(ControllerId _1);

	IEnumerable<ControllerId> _0024YSC(BattleCamp _1);

	string _0024zSC(ControllerId _1);

	bool _0024ZSC(ControllerId _1, Dictionary<int, int> _1, out int _1);

	List<int> _0024atC(ControllerId _1);

	CharInstanceInfo _0024ctC(BattleActorBase _1);

	bool _0024ZtC(ControllerId _1, int _1);

	SBSectHuanShouBattleInstanceInfo _0024aTC(ControllerId _1);

	PlayerTeamBattleFormationInfo.HuanShouItem _0024ATC(ControllerId _1);

	bool _0024bTC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1);

	bool _0024BTC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1);

	bool _0024cTC(ControllerId _1, out int _1);

	bool _0024CTC(ControllerId _1, out int _1);

	int _0024qPC(ControllerId _1);

	int _0024QPC(ControllerId _1, FaBaoCustomizeType _1);

	void _0024UtC(List<CharInstanceInfo> _1, int _1);

	List<CharInstanceInfo> _0024vtC();

	CharInstanceInfo _0024VtC(int _1);

	int _0024wtC();

	int _0024WtC();

	int _0024xtC();
}
