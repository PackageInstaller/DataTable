using UnityEngine;

public class JGNHELBPHJF : MCKDKOLAOEB.ANINKHPPHEN
{
	private Vector2 LANDAMEJKOA = Vector2.zero;

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		/*Error: Read out of bounds.*/;
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("System") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		LANDAMEJKOA = GUILayout.BeginScrollView(LANDAMEJKOA, "Box");
		GUILayout.Label(IBBCCIFKNNG("Operating System") + ": " + SystemInfo.operatingSystem);
		GUILayout.Label(string.Format("{0}: {1}MB", IBBCCIFKNNG("System Memory"), SystemInfo.systemMemorySize));
		GUILayout.Label(IBBCCIFKNNG("Processor") + ": " + SystemInfo.processorType);
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Number Of Processor"), SystemInfo.processorCount));
		GUILayout.Label(IBBCCIFKNNG("Graphics Device Name") + ": " + SystemInfo.graphicsDeviceName);
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Graphics Device Type"), SystemInfo.graphicsDeviceType));
		GUILayout.Label(string.Format("{0}: {1}MB", IBBCCIFKNNG("Graphics Memory"), SystemInfo.graphicsMemorySize));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Graphics DeviceID"), SystemInfo.graphicsDeviceID));
		GUILayout.Label(IBBCCIFKNNG("Graphics Device Vendor") + ": " + SystemInfo.graphicsDeviceVendor);
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Graphics Device Vendor ID"), SystemInfo.graphicsDeviceVendorID));
		GUILayout.Label(IBBCCIFKNNG("Device Model") + ": " + SystemInfo.deviceModel);
		GUILayout.Label(IBBCCIFKNNG("Device Name") + ": " + SystemInfo.deviceName);
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Device Type"), SystemInfo.deviceType));
		GUILayout.Label(IBBCCIFKNNG("Device Unique Identifier") + ": " + SystemInfo.deviceUniqueIdentifier);
		GUILayout.EndScrollView();
	}

	public JGNHELBPHJF(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}
}
