namespace VGame.Battle.Model
{
	public class VKeyDef
	{
		public const int PVP_CHANGE_TACTIC_START = 100;

		public const int PVP_CHANGE_TACTIC_END = 101;

		public const int PVP_CHANGE_TEAM_UNIT = 102;

		public const int PVP_SET_TACTIC_TO_STAGE = 103;

		public const int PVP_SET_TACTIC_TO_BACK = 104;

		public const int PVP_CALL_ROUND_PAUSE = 105;

		public const int PVP_CHANGE_TACTIC_TIMEOUT = 106;

		public const int PVP_SET_TACTIC_ORDER = 107;

		public const int PVE_APPLY_ENEMY_TEAM_CHANGE = 1003;

		public const int PVP_LOAD_PROGRESS = 401;

		public const int PVP_ROUND_BEGIN = 402;

		public const int PVP_ROUND_END = 403;

		public const int PVP_BATTLE_END = 404;

		public const int PVP_AUTH = 405;

		public const int PVP_OP_END = 406;

		public const int PVP_CONTROL_START = 407;

		public const int PVE_ROUND_END_ERR_HASH = 441;

		public const int PVP_CLIENT_BUFFERING_REPORT = 492;

		public const int PVP_PING = 499;

		public const int PVP_SYNC_HASH = 502;

		public const int LogicDigestVersion = 1111752963;

		public const int PVP_SYNC_ERROR = 507;

		public const int GM_SET_NUMERIC_VALUE = 1001;

		public const int GM_BATTLE_END = 1002;

		public static bool IsTacticChange(int vkey)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((vkey > 107) ? 1 : 0) == 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((vkey >= 100) ? 1 : 0);
			}
		}

		public static bool IS_PVP_LOGIC_VKEY(int vkey)
		{
			return ((BattleLockstepCommandCatalog.KindOf((vkey)) == (BattleLockstepCommandKind)3) ? 1 : 0) == 0;
		}
	}
}
