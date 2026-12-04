using EPathFollowingResult;
using FPathFollowingResultFlags;

public class FPathFollowingResult
{
	public FPathFollowingResultFlags.Type Flags;

	public EPathFollowingResult.Type Code;

	private static FPathFollowingResultFlags.Type[] CodeLookup = new FPathFollowingResultFlags.Type[5]
	{
		FPathFollowingResultFlags.Type.Success,
		FPathFollowingResultFlags.Type.Blocked,
		FPathFollowingResultFlags.Type.OffPath,
		FPathFollowingResultFlags.Type.UserAbort,
		FPathFollowingResultFlags.Type.None
	};

	public FPathFollowingResult()
	{
		Flags = FPathFollowingResultFlags.Type.None;
		Code = EPathFollowingResult.Type.Invalid;
	}

	public FPathFollowingResult(FPathFollowingResultFlags.Type InFlags)
	{
		Flags = InFlags;
		Code = ((!HasFlag(FPathFollowingResultFlags.Type.Success) || HasFlag(FPathFollowingResultFlags.Type.FirstGameplayFlagShift | FPathFollowingResultFlags.Type.OffPath)) ? ((HasFlag(FPathFollowingResultFlags.Type.Blocked) && !HasFlag(FPathFollowingResultFlags.Type.Success | FPathFollowingResultFlags.Type.OffPath | FPathFollowingResultFlags.Type.UserAbort)) ? EPathFollowingResult.Type.Blocked : ((HasFlag(FPathFollowingResultFlags.Type.OffPath) && !HasFlag(FPathFollowingResultFlags.Type.FirstGameplayFlagShift | FPathFollowingResultFlags.Type.Success)) ? EPathFollowingResult.Type.OffPath : ((HasFlag(FPathFollowingResultFlags.Type.UserAbort) && !HasFlag(FPathFollowingResultFlags.Type.Success | FPathFollowingResultFlags.Type.Blocked | FPathFollowingResultFlags.Type.OffPath)) ? EPathFollowingResult.Type.Aborted : EPathFollowingResult.Type.Invalid))) : EPathFollowingResult.Type.Success);
	}

	public FPathFollowingResult(EPathFollowingResult.Type ResultCode, FPathFollowingResultFlags.Type ExtraFlags)
	{
		Code = ResultCode;
		Flags = CodeLookup[(int)ResultCode] | ExtraFlags;
	}

	public bool HasFlag(FPathFollowingResultFlags.Type Flag)
	{
		return (Flags & Flag) != 0;
	}

	public bool IsSuccess()
	{
		return HasFlag(FPathFollowingResultFlags.Type.Success);
	}

	public bool IsFailure()
	{
		return !HasFlag(FPathFollowingResultFlags.Type.Success);
	}

	public bool IsInterrupted()
	{
		return HasFlag(FPathFollowingResultFlags.Type.UserAbort | FPathFollowingResultFlags.Type.NewRequest);
	}
}
