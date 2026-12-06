using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "输入系统/系统配置", fileName = "HIDInputSystemConfig.asset")]
public class HIDInputSystemConfig : ScriptableObject
{
	public bool enableHIDInputSystem;

	public bool enableDebugCursor;

	public bool enableDebugGamepadCursor;

	public JNPNBDMGFKB.JEJPLLIPMBJ defaultPlatform;

	public FCOLKDDJFNI gameInputMode = FCOLKDDJFNI.ColdPlug;

	public bool gamepadLockCursor;

	public void LPGHBBNLIFA()
	{
	}
}
