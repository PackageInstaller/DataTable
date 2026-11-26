using System;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeResult : IClass
{
	protected bool isInitialized;

	public Action<bool> onDispatchResultAnim;

	public int belongPlayableId { get; private set; }

	public bool customUIModule { get; private set; }

	protected ELogModule m_LogModule => ELogModule.Playable;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected void OnInit(PlayableChallengeResultInitData initData)
	{
		belongPlayableId = initData.belongPlayableId;
		customUIModule = initData.customUIModule;
	}

	public void Init(PlayableChallengeResultInitData initData)
	{
		if (initData != null)
		{
			isInitialized = true;
			OnInit(initData);
			InitUIModule();
		}
	}

	public void OnReset()
	{
		onDispatchResultAnim = null;
		belongPlayableId = 0;
		customUIModule = false;
	}

	public void Show(bool result)
	{
		if (!isInitialized)
		{
			MJLog.LogError("挑战结算未初始化，无法显示", m_LogModule);
		}
		else
		{
			DispatchShowStartAnimEvent(result);
		}
	}

	protected void OnResetData()
	{
		belongPlayableId = 0;
		customUIModule = false;
	}

	protected void InitUIModule()
	{
		_ = customUIModule;
	}

	protected void DisposeUIModule()
	{
		_ = customUIModule;
	}

	protected void DispatchShowStartAnimEvent(bool result)
	{
		onDispatchResultAnim?.Invoke(result);
	}
}
