using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class BattleRecordAvatarHeadItemView : AUIItemView
{
	[SerializeField]
	public GameObject goMask;

	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public GameObject goDeathTime;

	[SerializeField]
	public GameObject goReport;

	[SerializeField]
	public GameObject goEmpty;
}
