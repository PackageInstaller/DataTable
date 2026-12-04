using System.Collections.Generic;

namespace CSnap.Core;

public interface IInjectBBParam
{
	void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic);
}
