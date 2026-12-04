using System;
using System.Collections.Generic;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Core;

[Serializable]
public class EnvQueryWrapper
{
	[FormerlySerializedAs("QueryBase")]
	[Name("EQS模板（不要修改）", 0)]
	[SerializeField]
	[HideInInspector]
	private EnvQueryBase _queryBase;

	[Name("参数列表", 0)]
	public List<FAIDynamicParam> ParamList;

	private Dictionary<string, FAIDynamicParam> _nameValueDic;

	[Name("EQS缓存预制件名", 0)]
	public string CacheQueryBaseName;

	private IBlackboard _blackboard;

	public EnvQueryBase QueryBase
	{
		get
		{
			return _queryBase;
		}
		set
		{
			_queryBase = value;
		}
	}

	public bool Initialized { get; private set; }

	public EnvQueryWrapper(IBlackboard inBlackboard)
	{
		_blackboard = inBlackboard;
		ParamList = new List<FAIDynamicParam>();
	}

	public bool StartQuery(FTaskContext context)
	{
		if (_queryBase == null)
		{
			return false;
		}
		CacheQueryBaseName = _queryBase.name;
		_nameValueDic = new Dictionary<string, FAIDynamicParam>();
		foreach (FAIDynamicParam param in ParamList)
		{
			_nameValueDic.TryAdd(param.ParamName, param);
		}
		_queryBase.InjectBBParam(_nameValueDic);
		return _queryBase.StartQuery(context);
	}

	public void CloneQuery()
	{
		CacheQueryBaseName = _queryBase.name;
	}
}
