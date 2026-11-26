using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceDefine
{
	public static readonly Dictionary<int, IAliveVoice> voiceControlDic = new Dictionary<int, IAliveVoice>
	{
		[203] = new AliveVoiceGreetingTime(),
		[204] = new AliveVoiceGreetingTime(),
		[205] = new AliveVoiceGreetingTime(),
		[209] = new AliveVoiceCommon(),
		[213] = new AliveVoiceCommon(),
		[215] = new AliveVoiceCommon(),
		[219] = new AliveVoiceStrongEnemy(),
		[218] = new AliveVoiceStrongEnemy(),
		[220] = new AliveVoiceFoundbyEnemy(),
		[235] = new AliveVoiceCommon(),
		[239] = new AliveVoiceCommon(),
		[506] = new AliveVoicePetCommon(),
		[507] = new AliveVoicePetCommon(),
		[208] = new AliveVoiceCommon(),
		[210] = new AliveVoiceCommon(),
		[211] = new AliveVoiceCommon(),
		[212] = new AliveVoiceCommon(),
		[214] = new AliveVoiceCommon(),
		[216] = new AliveVoiceCommon(),
		[217] = new AliveVoiceCommon(),
		[229] = new AliveVoiceBackgroundCharactor(),
		[230] = new AliveVoiceCommon(),
		[242] = new AliveVoiceCommon(),
		[237] = new AliveVoiceCommon(),
		[238] = new AliveVoiceCommon()
	};
}
