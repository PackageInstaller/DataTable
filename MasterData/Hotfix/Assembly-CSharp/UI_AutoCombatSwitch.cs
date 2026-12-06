using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using UnityEngine;

public class UI_AutoCombatSwitch : MonoBehaviour
{
	public Animation uiAnim;

	public GameObject autoOn;

	public GameObject autoOff;

	private int canAssist;

	private void Awake()
	{
		Singleton<SignalManager>.Get()?.Subscribe<Signal_Dungeon__AutoCombatSwitch>(Callback_AutoCombatSwitch);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get()?.Unsubscribe<Signal_Dungeon__AutoCombatSwitch>(Callback_AutoCombatSwitch);
	}

	private void Start()
	{
		canAssist = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.canAssist;
		_ = canAssist;
	}

	private void Callback_AutoCombatSwitch(bool enable, bool isInit)
	{
		if (enable && canAssist == 1)
		{
			GLMisc.SetActive(autoOn, in_enable: true);
			GLMisc.SetActive(autoOff, in_enable: false);
			uiAnim.Play("AutoCombatOn");
		}
		else
		{
			uiAnim.Stop();
			GLMisc.SetActive(autoOn, in_enable: false);
			GLMisc.SetActive(autoOff, in_enable: true);
		}
	}
}
