using System;
using Azur.Gameplay.ChallengeStart;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeStart : WorldChallengeStart
{
	public Action<int> onDispatchStartAnim;

	public int belongPlayableId { get; private set; }

	public bool customUIModule { get; private set; }

	protected override ELogModule m_LogModule => ELogModule.Playable;

	protected override void OnInit(WorldChallengeStartInitData initData)
	{
		if (initData is PlayableChallengeStartInitData playableChallengeStartInitData)
		{
			belongPlayableId = playableChallengeStartInitData.belongPlayableId;
			customUIModule = playableChallengeStartInitData.customUIModule;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		onDispatchStartAnim = null;
		belongPlayableId = 0;
		customUIModule = false;
	}

	protected override void OnResetData()
	{
		belongPlayableId = 0;
		customUIModule = false;
	}

	protected override void InitUIModule()
	{
		_ = customUIModule;
	}

	protected override void DisposeUIModule()
	{
		_ = customUIModule;
	}

	protected override void DispatchShowStartAnimEvent()
	{
		onDispatchStartAnim?.Invoke((int)startType);
	}
}
