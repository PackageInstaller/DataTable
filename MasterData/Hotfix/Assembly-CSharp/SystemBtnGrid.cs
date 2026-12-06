using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class SystemBtnGrid : MonoBehaviour
{
	private SystemOpenControl[] SysCtrls;

	private void Awake()
	{
		SysCtrls = GetComponentsInChildren<SystemOpenControl>(includeInactive: true);
	}

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__NewSystemOpened>(Refresh);
		Singleton<SignalManager>.Get().Subscribe<Signal_SystemBtnGrid_Reposition>(Reposition);
		Init();
	}

	private void Init()
	{
		for (int i = 0; i < SysCtrls.Length; i++)
		{
			SystemOpenControl systemOpenControl = SysCtrls[i];
			bool in_enable = Singleton<SystemOpenManager>.Get().IsSystemOpen(systemOpenControl.SystemOpen);
			GLMisc.SetActive(systemOpenControl.gameObject, in_enable);
		}
		gameObject.SafeAddComponent<UIGrid>().Reposition();
	}

	private void Refresh(int sysId)
	{
		for (int i = 0; i < SysCtrls.Length; i++)
		{
			SystemOpenControl systemOpenControl = SysCtrls[i];
			if (systemOpenControl.SystemOpen == (EnumSystemOpen)sysId)
			{
				GLMisc.SetActive(systemOpenControl.gameObject, in_enable: true);
				gameObject.SafeAddComponent<UIGrid>().Reposition();
				break;
			}
		}
	}

	public void Reposition()
	{
		gameObject.SafeAddComponent<UIGrid>().Reposition();
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__NewSystemOpened>(Refresh);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SystemBtnGrid_Reposition>(Reposition);
	}
}
