using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public abstract class EEPEntityGroupableActionData : EEPCommonActionDataBase, IEEPCommonActionDataEntityGroupable, IEEPCommonActionDataSubGroupable
{
	[Tooltip("不选则使用默认，默认继承上层指定实体组，如继承不到默认为第一组")]
	public bool useOverrideEntityGroup;

	public WorldConst.EEEPEntityGroup overrideEntityGroup;

	[Tooltip("如不覆盖写，则继承上层创建此的组内序号限制，用于递归传递或递归分裂；如不覆写且上层不给限制，则应用于此Action让该传入的全体")]
	public bool overrideIndexInGroupConstraint;

	public EEPIndexSourceData indexSourceInGroupData = new EEPIndexSourceData();

	public bool useNonDefaultEntityGroup => useOverrideEntityGroup;

	public WorldConst.EEEPEntityGroup specifiedEntityGroup => overrideEntityGroup;

	public bool overrideIndexConstraint => overrideIndexInGroupConstraint;

	public EEPIndexSourceData indexSourceData => indexSourceInGroupData;
}
