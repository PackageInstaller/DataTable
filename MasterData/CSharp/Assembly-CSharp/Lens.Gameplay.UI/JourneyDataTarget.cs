using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class JourneyDataTarget
{
	public int journeyTargetId { get; private set; }

	public int journeyId { get; private set; }

	public int journeyTargetMaxNum { get; private set; }

	public int journeyTargetJumpId { get; private set; }

	public int journeyTargetProgressNum { get; private set; }

	public bool isTrace { get; private set; }

	public JourneyTargetState serverJourneyTargetState { get; private set; }

	public bool isNecessary { get; private set; }

	public bool isRecommand { get; private set; }

	public JourneyDataTarget(int _journeyTargetId, int _journeyId, int _journeyTargetMaxNum, int _journeyTargetJumpId, bool _isNecessary, bool _isRecommand)
	{
		journeyTargetId = _journeyTargetId;
		journeyId = _journeyId;
		journeyTargetMaxNum = _journeyTargetMaxNum;
		journeyTargetJumpId = _journeyTargetJumpId;
		serverJourneyTargetState = JourneyTargetState.NONE;
		isNecessary = _isNecessary;
		isRecommand = _isRecommand;
		isTrace = false;
	}

	public void UpdateData(int _journeyTargetProgressNum, JourneyTargetState _journeyTargetState)
	{
		journeyTargetProgressNum = _journeyTargetProgressNum;
		if (_journeyTargetState == JourneyTargetState.CANREWARD || _journeyTargetState == JourneyTargetState.COMPLETE)
		{
			journeyTargetProgressNum = journeyTargetMaxNum;
		}
		serverJourneyTargetState = _journeyTargetState;
	}

	public bool RefreshTraceState(int curTraceTargetId)
	{
		bool result = false;
		if (serverJourneyTargetState == JourneyTargetState.PROGRESS)
		{
			if (curTraceTargetId == journeyTargetId)
			{
				isTrace = true;
			}
			else
			{
				isTrace = false;
			}
		}
		else if (isTrace)
		{
			if (curTraceTargetId != journeyTargetId)
			{
				isTrace = false;
				return result;
			}
			if (serverJourneyTargetState == JourneyTargetState.COMPLETE)
			{
				isTrace = false;
				return true;
			}
			if (!AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward() && serverJourneyTargetState == JourneyTargetState.CANREWARD)
			{
				isTrace = false;
				result = true;
			}
		}
		return result;
	}

	public void Dispose()
	{
		journeyTargetId = 0;
		journeyTargetProgressNum = 0;
		journeyTargetMaxNum = 0;
		isTrace = false;
	}
}
