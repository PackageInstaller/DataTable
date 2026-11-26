using Azur.Gameplay.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IAliveVoice
{
	void Init();

	void Update();

	void CheckExecute(AliveVoiceManager.VoiceType voiceType, VarList args);

	bool CanReset();

	void Reset();

	void Dispose();

	int EsencialParam();
}
