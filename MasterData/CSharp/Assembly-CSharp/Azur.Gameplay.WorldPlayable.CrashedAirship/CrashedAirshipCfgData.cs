using System;

namespace Azur.Gameplay.WorldPlayable.CrashedAirship;

public class CrashedAirshipCfgData
{
	public string tagStart;

	public string tagClue;

	public string archiveName;

	public int clueCount;

	public int interactId;

	public string btnName;

	public float interactDuration;

	public int screenUiTipId;

	public Action onInit;

	public Action onStart;

	public Action<int> onInvestigate;

	public Action onStop;

	public Action onFinish;
}
