using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("分解Transform", 0)]
[Category("行为树/实用节点")]
public class BTAT_ExtractTransform : BT_ActionTask
{
	[Name("需要分解Transform", 0)]
	public BBParameter<Transform> ExtractTransform;

	[Name("保存世界坐标", 0)]
	public BBParameter<Vector3> SaveWorldPosition;

	[Name("保存局部坐标", 0)]
	public BBParameter<Vector3> SaveRelativePosition;

	[Name("保存旋转", 0)]
	public BBParameter<Vector3> SaveEuler;

	[Name("保存缩放", 0)]
	public BBParameter<Vector3> SaveScale;

	protected override void OnExecute()
	{
		if (ExtractTransform.value == null)
		{
			EndAction(success: false);
			return;
		}
		Transform value = ExtractTransform.value;
		SaveWorldPosition.value = value.position;
		SaveRelativePosition.value = value.localPosition;
		SaveEuler.value = value.rotation.eulerAngles;
		SaveScale.value = value.localScale;
		EndAction(success: true);
	}
}
