using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public abstract class EEPSubGroupingActionData : EEPCommonActionDataBase, IEEPCommonActionDataEntityGroupable, IEEPCommonActionDataSubGroupable
{
	[Tooltip("不选则使用默认，默认继承上层指定实体组，如继承不到默认为第一组")]
	public bool useOverrideEntityGroup;

	public WorldConst.EEEPEntityGroup overrideEntityGroup;

	[Tooltip("如不覆盖写，则继承上层创建此的组内序号限制，用于递归传递或递归分裂")]
	public bool overrideIndexInGroupConstraint = true;

	public EEPIndexSourceData indexSourceInGroupData = new EEPIndexSourceData(EEEPIndexSourceType.EntityGroup);

	public EEEPSubGroupingMethod subGroupingMethod;

	[Min(1f)]
	public int paramX = 2;

	public bool subGroupsUseDifferentActions;

	public EEPSubActionData subGroupAction = new EEPSubActionData();

	public List<EEPSubActionData> subGroupActions = new List<EEPSubActionData>();

	[Tooltip("默认为按顺序对应，如小组数多于行为序列数则循环")]
	public bool nonDefaultSubGroupActionMapping;

	public List<EEPSubGroupIndexList> subGroupActionMappingList = new List<EEPSubGroupIndexList>();

	public bool useNonDefaultEntityGroup => useOverrideEntityGroup;

	public WorldConst.EEEPEntityGroup specifiedEntityGroup => overrideEntityGroup;

	public bool overrideIndexConstraint => overrideIndexInGroupConstraint;

	public EEPIndexSourceData indexSourceData => indexSourceInGroupData;
}
