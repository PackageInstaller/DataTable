using UnityEngine;

namespace CSnap.Client;

public class MonoMonsterLineBuffPanelController : UIMonoBase
{
	public Transform transEnemyRoot;

	public UITextMeshPro txtCurNumEnemy;

	public UITextMeshPro txtTotalNumEnemy;

	public Transform transSelfRoot;

	public UITextMeshPro txtCurNumSelf;

	public UITextMeshPro txtTotalNumSelf;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transEnemyRoot = GetUIObjectByIndex<Transform>(0);
		txtCurNumEnemy = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTotalNumEnemy = GetUIObjectByIndex<UITextMeshPro>(2);
		transSelfRoot = GetUIObjectByIndex<Transform>(3);
		txtCurNumSelf = GetUIObjectByIndex<UITextMeshPro>(4);
		txtTotalNumSelf = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
