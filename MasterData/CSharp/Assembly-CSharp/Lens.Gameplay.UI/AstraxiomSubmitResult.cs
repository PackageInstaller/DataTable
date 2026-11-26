namespace Lens.Gameplay.UI;

public readonly struct AstraxiomSubmitResult
{
	public bool IsSuccess { get; }

	public int ErrorCode { get; }

	public int RequestedCount { get; }

	public AstraxiomProgressSnapshot Before { get; }

	public AstraxiomProgressSnapshot After { get; }

	private AstraxiomSubmitResult(bool isSuccess, int errorCode, int requestedCount, AstraxiomProgressSnapshot before, AstraxiomProgressSnapshot after)
	{
		IsSuccess = isSuccess;
		ErrorCode = errorCode;
		RequestedCount = requestedCount;
		Before = before;
		After = after;
	}

	public static AstraxiomSubmitResult Success(int requestedCount, AstraxiomProgressSnapshot before, AstraxiomProgressSnapshot after)
	{
		return new AstraxiomSubmitResult(isSuccess: true, 0, requestedCount, before, after);
	}

	public static AstraxiomSubmitResult Failure(int errorCode, int requestedCount, AstraxiomProgressSnapshot snapshot)
	{
		return new AstraxiomSubmitResult(isSuccess: false, errorCode, requestedCount, snapshot, snapshot);
	}
}
