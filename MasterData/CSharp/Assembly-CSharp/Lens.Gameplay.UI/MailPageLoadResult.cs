using Protocal.Cs;

namespace Lens.Gameplay.UI;

public sealed class MailPageLoadResult
{
	public bool Succeeded;

	public MailListType ListType;

	public MailPageApplyMode ApplyMode;

	public MailOperationCode Code;

	public int OldCount;

	public int NewCount;
}
