using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_AbyssBattleArrayInfo : UIBase
{
	public UIGrid grid_arrayInfo;

	public Transform trans_arrayItem;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssBattleArrayInfo_RefreshPanel>(RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssBattleArrayInfo_RefreshPanel>(RefreshPanel);
	}

	public void RefreshPanel(List<ProtoData_NewAbyss_StageRecord> dungeonInfos)
	{
		GLMisc.HideAllChild(grid_arrayInfo.transform);
		if (dungeonInfos == null)
		{
			return;
		}
		for (int i = 0; i < dungeonInfos.Count; i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(grid_arrayInfo.transform, "arrayItem_" + i, trans_arrayItem);
			if (childWithClone != null)
			{
				childWithClone.GetComponent<AbyssBattleArrayItem>()?.RefreshData(dungeonInfos.get_Item(i));
			}
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
