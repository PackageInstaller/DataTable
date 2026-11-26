using Azur.Gameplay.UI;

namespace Azur.Gameplay.CommonCounter;

public class PlayableCommonCounterUIOptions : UIModuleOptions
{
	public EPlayableCommonCounterMode counterMode;

	public int currentValue;

	public int targetValue;

	public int comboValue;

	public int bestComboValue;

	public int bestHistoryValue;

	public float comboInterval;

	public string tipKey;

	public bool isNewCounter;

	public bool updateOnly;

	public bool setVisible;

	public bool visible;

	public bool comboEnd;

	public override void OnReset()
	{
		base.OnReset();
		counterMode = EPlayableCommonCounterMode.None;
		currentValue = 0;
		targetValue = 0;
		comboValue = 0;
		bestComboValue = 0;
		bestHistoryValue = 0;
		comboInterval = 0f;
		tipKey = null;
		isNewCounter = false;
		updateOnly = false;
		setVisible = false;
		visible = false;
		comboEnd = false;
	}
}
