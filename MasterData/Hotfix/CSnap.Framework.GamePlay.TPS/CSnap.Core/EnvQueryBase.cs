using System;
using System.Collections.Generic;
using CSnap.Server;
using UnityEngine;

namespace CSnap.Core;

[Serializable]
public abstract class EnvQueryBase : ScriptableObject, IInjectBBParam
{
	public FTaskContext NodeContext;

	[SerializeReference]
	[EnvPolymorphic]
	public EnvQueryGenerator Generator;

	[SerializeReference]
	[EnvPolymorphic]
	public List<EnvQueryTest> EnvQueryTests = new List<EnvQueryTest>();

	public EEnvQueryPostModifyMethod ExcludePostModifyMethods;

	public WaypointPostModifier PostModifier;

	public List<Vector3> LastQueryResults = new List<Vector3>();

	public EnvQueryItem BestResult { get; protected set; }

	public virtual bool StartQuery(FTaskContext context)
	{
		NodeContext = context;
		return false;
	}

	public abstract EnvQueryBase Clone(string name = "");

	public virtual void UpdateQuery()
	{
	}

	public abstract void Clear();

	public abstract void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic);
}
