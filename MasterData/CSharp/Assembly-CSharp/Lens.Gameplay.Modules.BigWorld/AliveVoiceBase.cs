using Azur.Gameplay.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class AliveVoiceBase : IAliveVoice
{
	public bool CanReset()
	{
		return true;
	}

	public abstract void CheckExecute(AliveVoiceManager.VoiceType voiceType, VarList args);

	public virtual void Dispose()
	{
	}

	public virtual void Init()
	{
	}

	public virtual void Reset()
	{
	}

	public virtual void Update()
	{
	}

	public virtual int EsencialParam()
	{
		return 0;
	}
}
