using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNDBackpackPanelController : UIMonoBase
{
	public Transform transBG;

	public Transform transContent;

	public Transform contentItemListPerson;

	public Transform contentItemListTeam;

	public Transform transItem;

	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transBG = GetUIObjectByIndex<Transform>(0);
		transContent = GetUIObjectByIndex<Transform>(1);
		contentItemListPerson = GetUIObjectByIndex<Transform>(2);
		contentItemListTeam = GetUIObjectByIndex<Transform>(3);
		transItem = GetUIObjectByIndex<Transform>(4);
		imgIcon = GetUIObjectByIndex<Image>(5);
	}
}
