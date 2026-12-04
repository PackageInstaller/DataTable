namespace CSnap.Client;

public interface IWeaponAnimData
{
	bool GetIsFireState();

	bool GetIsOverheatState();

	int GetCurKillStreak();
}
