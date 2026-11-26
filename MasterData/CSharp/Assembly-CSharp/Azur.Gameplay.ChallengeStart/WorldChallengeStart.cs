using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ChallengeStart;

public abstract class WorldChallengeStart : IClass
{
	protected bool isInitialized;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public ChallengeConst.EChallengeStartPageType startType { get; protected set; }

	public bool hasInitialized
	{
		get
		{
			if (startType == ChallengeConst.EChallengeStartPageType.StartThreeTwoOne)
			{
				return isInitialized;
			}
			return true;
		}
	}

	protected virtual ELogModule m_LogModule => ELogModule.World;

	public virtual void OnReset()
	{
		ResetData();
	}

	public void Init(WorldChallengeStartInitData initData)
	{
		if (initData != null)
		{
			isInitialized = true;
			startType = initData.startType;
			OnInit(initData);
			InitUIModule();
		}
	}

	protected virtual void OnInit(WorldChallengeStartInitData initData)
	{
	}

	public void Show()
	{
		if (!isInitialized)
		{
			MJLog.LogError("挑战开始动画未初始化，无法显示", m_LogModule);
			return;
		}
		DispatchShowStartAnimEvent();
		OnShow();
	}

	protected virtual void OnShow()
	{
	}

	private void ResetData()
	{
		isInitialized = false;
		startType = ChallengeConst.EChallengeStartPageType.StartThreeTwoOne;
		DisposeUIModule();
		OnResetData();
	}

	protected virtual void OnResetData()
	{
	}

	protected abstract void DispatchShowStartAnimEvent();

	protected abstract void InitUIModule();

	protected abstract void DisposeUIModule();
}
