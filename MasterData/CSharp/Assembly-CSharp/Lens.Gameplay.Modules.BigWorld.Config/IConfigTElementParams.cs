using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public interface IConfigTElementParams : IAzurConfig
{
	EEntityTypeFilter affectedEntityType { get; }

	long affectedEntityTypeData { get; }

	VString elementNameVS { get; }

	string elementName { get; }

	VString describeVS { get; }

	VString groupGuidVS { get; }

	VString elementIndexVS { get; }

	ConfigArray<ConfigElementEffect> baseEffectParams { get; }

	ConfigArray<int> functionParams { get; }

	ConfigArray<int> baseIntParams { get; }

	ConfigArray<MyVector3> customVector3s { get; }

	ConfigArray<int> cancelWithTags { get; }

	ConfigArray<int> types { get; }

	ConfigFormulaParams formulaParams { get; }

	ECombineType combineType { get; }

	EElementClearType clearType { get; }

	EElementInheritType inheritType { get; }

	EElementType elementType { get; }

	EExecuteTargetType executeTargetType { get; }

	TElementParams.EKiBoApplyType kiBoApplyType { get; }

	int maxCount { get; }

	int areaType { get; }

	int combineNumber { get; }

	int stateType { get; }

	int mutuallyExclusiveId { get; }

	int elementConfigId { get; }

	bool isLasting { get; }

	bool snapshot { get; }

	bool autoGenerateTags { get; }

	bool exitBattleClear { get; }
}
