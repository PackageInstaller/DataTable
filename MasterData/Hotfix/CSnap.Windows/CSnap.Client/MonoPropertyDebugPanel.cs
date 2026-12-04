using TMPro;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPropertyDebugPanel : UIMonoBase
{
	public Image imgLight;

	public Button btnAddProperty;

	public TMP_InputField inputPropertyId;

	public Button btnRemoveProperty;

	public Button btnCloseDebugPanel;

	public Button btnOpenDebugPanel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgLight = GetUIObjectByIndex<Image>(0);
		btnAddProperty = GetUIObjectByIndex<Button>(1);
		inputPropertyId = GetUIObjectByIndex<TMP_InputField>(2);
		btnRemoveProperty = GetUIObjectByIndex<Button>(3);
		btnCloseDebugPanel = GetUIObjectByIndex<Button>(4);
		btnOpenDebugPanel = GetUIObjectByIndex<Button>(5);
	}
}
