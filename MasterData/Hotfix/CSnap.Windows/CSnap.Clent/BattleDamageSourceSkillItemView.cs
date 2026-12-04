using CSnap.Client;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Clent;

public class BattleDamageSourceSkillItemView : AUIItemView
{
	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public Image imgBDQuality;

	[SerializeField]
	public GameObject goLastAttack;

	[SerializeField]
	public UITextMeshPro txtSkillNum;
}
