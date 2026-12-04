using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public struct GuideOperationIntroduceParameterData(ulong titleId, ulong tipsId, List<int> iconList) : IParameterData
{
	public ulong titleId = titleId;

	public ulong tipsId = tipsId;

	public List<int> iconList = iconList;
}
