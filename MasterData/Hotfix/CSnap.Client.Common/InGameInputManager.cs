using cfg.common;

public class InGameInputManager
{
	protected static InGameInputConfigData _inGameInputConfigData;

	public static void Reset()
	{
		_inGameInputConfigData.Reset();
	}

	public static void InitInputData(InputConfig config)
	{
		_inGameInputConfigData.AutoRunEnable = config.AutoRunEnable;
	}

	public static InGameInputConfigData GetInputData()
	{
		return _inGameInputConfigData;
	}
}
