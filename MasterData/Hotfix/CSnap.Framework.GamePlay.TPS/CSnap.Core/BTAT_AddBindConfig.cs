using System.Collections.Generic;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("绑定关系配置", 0)]
[Category("行为树/设置参数和状态")]
public class BTAT_AddBindConfig : BT_ActionTask
{
	public LevelUnitBindEditDropData BindData;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (BindData == null)
		{
			EndAction(success: false);
			return;
		}
		if (!LevelUtils.HasLogicLevelUnitBindInfo(Context.AttachedEntityWorld, BindData.InstanceId, BindData.Group, Context.OwnerEntity.ID))
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			list.Add(BindData.InstanceId);
			list.Add(BindData.Group);
			list.Add(BindData.Index);
			LevelUtils.RegisterLogicLevelUnitBindInfo(Context.AttachedEntityWorld, list, Context.OwnerEntity.ID);
			CollectionPool<List<int>, int>.Release(list);
		}
		EndAction(success: true);
	}
}
