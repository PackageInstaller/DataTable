using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Core;

[Serializable]
public abstract class EnvQueryGenerator : IInjectBBParam
{
	public abstract List<EnvQueryItem> GenerateItems(int numTests, EnvQuery inQuery);

	public virtual bool FilterItem(Vector3 relativeLocation)
	{
		return true;
	}

	public abstract void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic);
}
