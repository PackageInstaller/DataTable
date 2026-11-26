using System;

namespace Azur.Gameplay.WorldPlayable;

public struct WumiOneTouchDrawModuleInitData
{
	public WumiOneTouchDrawInitData controllerInitData;

	public bool autoSetPlayableState;

	public Action onSuccess;

	public Action onCancel;
}
