using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapLoadedRuntime
{
	public int MapId;

	public ConfigDataTaiWuLinkageMapClientInfo MapConfig;

	public RectTransform MountRoot;

	public GameObject LoadedRoot;

	public RectTransform LoadedRect;

	public TaiWuMapRuntimeEditor MapEditor;

	public RectTransform GeneratedRoot;

	public RectTransform DebugRoot;
}
