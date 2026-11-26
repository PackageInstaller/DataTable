using Azur.Gameplay.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceCommon : AliveVoiceBase
{
	public override void CheckExecute(AliveVoiceManager.VoiceType voiceType, VarList args)
	{
		AliveVoiceManager.PlayVoice(voiceType, EntityManager.ControllingHeroEntity);
	}
}
