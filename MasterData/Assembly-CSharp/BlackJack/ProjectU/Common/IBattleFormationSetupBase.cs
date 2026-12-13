using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleFormationSetupBase
{
	bool _0024fXC();

	bool _0024FXC();

	bool _0024gXC(ControllerId _1);

	List<ConfActorPose> _0024GXC();

	List<ConfActorPose> _0024hXC();

	List<ConfActorPose> _0024HXC(ControllerId _1);

	bool _0024IXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1);

	bool _0024jXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1);

	bool _0024KXC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024lXC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024LXC(BattleTeamBase _1, int _1, Grid2D _1, out int _1);

	bool _0024mXC(BattleTeamBase _1, int _1, Grid2D _1, out int _1);

	bool _0024MXC(ControllerId _1, int _1, out int _1);

	bool _0024nXC(ControllerId _1, int _1, out int _1);

	bool _0024NXC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1);

	bool _0024oXC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1);

	bool _0024OXC(ControllerId _1, int _1, out int _1);

	bool _0024pXC(ControllerId _1, int _1, out int _1);

	bool _0024PXC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1);

	bool _0024qXC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1);

	bool _0024QXC(ControllerId _1, int _1, int _1, out int _1);

	bool _0024rXC(ControllerId _1, int _1, int _1, out int _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024OuC(ControllerId _1);

	bool _0024RXC(ControllerId _1, int _1, int _1, out int _1);

	bool _0024sXC(ControllerId _1, int _1, int _1, out int _1);

	bool _0024byC(IBattleActorChar _1);

	bool _0024ByC(IBattleActorChar _1);

	bool _0024SXC(ControllerId _1, out int _1);

	bool _0024NxC(ControllerId _1, out int _1);

	bool _0024oxC(ControllerId _1, out int _1);

	bool _0024tXC(ControllerId _1, out int _1);

	List<int> _0024TXC(string _1);

	List<int> _0024SxC(ControllerId _1);

	IList<int> _0024txC(string _1);

	int _0024TxC(string _1);

	int _0024uxC(ControllerId _1);

	FormationPlayerInfo _0024UxC(ControllerId _1);

	PlayerTeamBattleFormationInfo _0024vXC(ControllerId _1);

	IEnumerable<ControllerId> _0024bXC(BattleCamp _1);

	string _0024BXC(ControllerId _1);

	bool _0024cXC(ControllerId _1, Dictionary<int, int> _1, out int _1);

	List<int> _0024CXC(ControllerId _1);

	CharInstanceInfo _0024EXC(BattleActorBase _1);

	bool _0024cyC(ControllerId _1, int _1);

	SBSectHuanShouBattleInstanceInfo _0024CyC(ControllerId _1);

	PlayerTeamBattleFormationInfo.HuanShouItem _0024dyC(ControllerId _1);

	bool _0024DyC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1);

	bool _0024eyC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1);

	bool _0024EyC(ControllerId _1, out int _1);

	bool _0024fyC(ControllerId _1, out int _1);

	int _0024NuC(ControllerId _1);

	int _0024ouC(ControllerId _1, FaBaoCustomizeType _1);

	void _0024xXC(List<CharInstanceInfo> _1, int _1);

	List<CharInstanceInfo> _0024XXC();

	CharInstanceInfo _0024yXC(int _1);

	int _0024YXC();

	int _0024zXC();

	int _0024ZXC();
}
