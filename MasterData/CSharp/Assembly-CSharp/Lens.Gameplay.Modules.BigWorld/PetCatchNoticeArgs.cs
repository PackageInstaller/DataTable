using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchNoticeArgs : BaseEventArgs
{
	public const string noticeEnterCatch = "noticeEnterCatch";

	public const string noticeExitCatch = "noticeExitCatch";

	public const string noticeCatchPress = "noticeCatchPress";

	public const string noticeSelectStart = "noticeSelectStart";

	public const string noticeSelectEnd = "noticeSelectEnd";

	public const string noticeCatchStart = "noticeCatchStart";

	public const string noticeCatchEnterMsgReceive = "noticeCatchEnterMsgReceive";

	public const string noticeCatchMonsterCount = "noticeCatchMonsterCount";

	public const string noticeSendStartCatch = "noticeSendStartCatch";

	public const string noticeMultipleEnterCatchStep = "noticeMultipleEnterCatchStep";

	public const string noticeMultipleExitCatchStep = "noticeMultipleExitCatchStep";

	public const string noticeMultipleEnterCatch = "noticeMultipleEnterCatch";

	public const string noticeMultipleExitCatch = "noticeMultipleExitCatch";

	public const string noticeMultipleCountdown = "noticeMultipleCountdown";

	public const string noticeMultipleCatchStart = "noticeMultipleCatchStart";

	public const string noticeMultipleRobotSendStartCatch = "noticeMultipleRobotSendStartCatch";

	public const string noticeMultipleHideUi = "noticeMultipleHideUi";

	public const string noticeMultipleShowUi = "noticeMultipleShowUi";

	public int catchCount;

	public List<CatchPetInfo> petInfos;

	public ulong GUID;

	public bool catchIsSucc;

	public string noticeType;

	public float selectChangeDuration;

	public int ballType;
}
