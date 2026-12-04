using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSelectServerPanelController : UIMonoBase
{
	public Transform content;

	public Button btnreturn;

	public Button btnconfirm;

	public Transform contentserver;

	public override void RegisterUI()
	{
		content = GetUIObjectByIndex<Transform>(0);
		btnreturn = GetUIObjectByIndex<Button>(1);
		btnconfirm = GetUIObjectByIndex<Button>(2);
		contentserver = GetUIObjectByIndex<Transform>(3);
	}
}
