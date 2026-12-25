using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleFormationSetupBase
{
	bool _0024FYC();

	bool _0024gYC();

	bool _0024GYC(ControllerId p1);

	List<ConfActorPose> _0024hYC();

	List<ConfActorPose> _0024HYC();

	List<ConfActorPose> _0024iYC(ControllerId p1);

	bool _0024jYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4);

	bool _0024JYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4);

	bool _0024lYC(ControllerId p1, int p2, Grid2D p3, out int p4);

	bool _0024LYC(ControllerId p1, int p2, Grid2D p3, out int p4);

	bool _0024mYC(BattleTeamBase p1, int p2, Grid2D p3, out int p4);

	bool _0024MYC(BattleTeamBase p1, int p2, Grid2D p3, out int p4);

	bool _0024nYC(ControllerId p1, int p2, out int p3);

	bool _0024NYC(ControllerId p1, int p2, out int p3);

	bool _0024oYC(ControllerId p1, FaBaoInstanceInfo p2, int p3, out int p4);

	bool _0024OYC(ControllerId p1, FaBaoInstanceInfo p2, int p3, out int p4);

	bool _0024pYC(ControllerId p1, int p2, out int p3);

	bool _0024PYC(ControllerId p1, int p2, out int p3);

	bool _0024qYC(ControllerId p1, int p2, int p3, int p4, int p5, out int p6);

	bool _0024QYC(ControllerId p1, int p2, int p3, int p4, int p5, out int p6);

	bool _0024rYC(ControllerId p1, int p2, int p3, out int p4);

	bool _0024RYC(ControllerId p1, int p2, int p3, out int p4);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024pvC(ControllerId p1);

	bool _0024sYC(ControllerId p1, int p2, int p3, out int p4);

	bool _0024SYC(ControllerId p1, int p2, int p3, out int p4);

	bool _0024BzC(IBattleActorChar p1);

	bool _0024czC(IBattleActorChar p1);

	bool _0024tYC(ControllerId p1, out int p2);

	bool _0024oyC(ControllerId p1, out int p2);

	bool _0024OyC(ControllerId p1, out int p2);

	bool _0024TYC(ControllerId p1, out int p2);

	List<int> _0024uYC(string p1);

	List<int> _0024tyC(ControllerId p1);

	IList<int> _0024TyC(string p1);

	int _0024uyC(string p1);

	int _0024UyC(ControllerId p1);

	FormationPlayerInfo _0024vyC(ControllerId p1);

	PlayerTeamBattleFormationInfo _0024VYC(ControllerId p1);

	IEnumerable<ControllerId> _0024BYC(BattleCamp p1);

	string _0024cYC(ControllerId p1);

	bool _0024CYC(ControllerId p1, Dictionary<int, int> p2, out int p3);

	List<int> _0024dYC(ControllerId p1);

	CharInstanceInfo _0024fYC(BattleActorBase p1);

	bool _0024CzC(ControllerId p1, int p2);

	SBSectHuanShouBattleInstanceInfo _0024dzC(ControllerId p1);

	PlayerTeamBattleFormationInfo.HuanShouItem _0024DzC(ControllerId p1);

	bool _0024ezC(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3);

	bool _0024EzC(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3);

	bool _0024fzC(ControllerId p1, out int p2);

	bool _0024FzC(ControllerId p1, out int p2);

	int _0024ovC(ControllerId p1);

	int _0024OvC(ControllerId p1, FaBaoCustomizeType p2);

	void _0024XYC(List<CharInstanceInfo> p1, int p2);

	List<CharInstanceInfo> _0024yYC();

	CharInstanceInfo _0024YYC(int p1);

	int _0024zYC();

	int _0024ZYC();

	int _0024azC();
}
