using Lens.Framework;

namespace Azur.Gameplay.CommonCounter;

public class PlayableCommonCounterInitData : IClass
{
	public EPlayableCommonCounterMode mode;

	public int currentValue;

	public int targetValue;

	public int comboValue;

	public int bestComboValue;

	public int bestHistoryValue;

	public int belongPlayableId;

	public float comboInterval;

	public string tipLangKey;

	public bool isNewCounter;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		mode = EPlayableCommonCounterMode.None;
		currentValue = 0;
		targetValue = 0;
		comboValue = 0;
		bestComboValue = 0;
		bestHistoryValue = 0;
		belongPlayableId = 0;
		comboInterval = 0f;
		tipLangKey = null;
	}
}
