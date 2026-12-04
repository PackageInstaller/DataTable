using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleSkillTipsPa15PanelController : UIMonoBase
{
	public RawImage rawimgRole;

	public GameObject goFxB;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgRole = GetUIObjectByIndex<RawImage>(0);
		goFxB = GetUIObjectByIndex<Transform>(1).gameObject;
	}
}
