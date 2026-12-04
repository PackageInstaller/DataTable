using System.Collections.Generic;

namespace CustomGamePlay;

public class SoundConfig : IGameCfgScene
{
	public List<SoundConfigData> SoundConfigs;

	public EModuleCfgType ModuleCfgType => EModuleCfgType.Sound;
}
