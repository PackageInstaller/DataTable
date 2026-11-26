using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface IDPSRecordManager
{
	IReadOnlyList<string> operators { get; }

	IReadOnlyList<string> functions { get; }

	int PLAYER_OTHER_DAMAGE { get; }

	int ENEMY_OTHER_DAMAGE { get; }

	bool DpsConsole(ICombatNumericalUnit executorData);

	bool DpsRecord(ICombatNumericalUnit executorData);

	bool GetIsRecording();

	void Record(int entityId, float damage, int skillGroupId);

	void RecordNew(int entityId, IDPSRecordContext context);
}
