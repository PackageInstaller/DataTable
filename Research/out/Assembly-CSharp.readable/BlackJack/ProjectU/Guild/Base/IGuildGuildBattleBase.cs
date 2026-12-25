namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildGuildBattleBase
{
	bool CanGuildBattleApply(string p1, bool p2, out int p3);

	bool CanGuildBattleSetAutoApply(string p1, bool p2, out int p3);

	bool _0024pcC(string p1, out int p2);

	bool _0024PcC(string p1, string p2, out int p3);

	bool _0024qcC(string p1, out int p2);

	bool _0024QcC(string p1, ulong p2, int p3, out int p4);
}
