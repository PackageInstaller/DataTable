using System;
using UnityEngine;

namespace Darkov.Runtime;

[Serializable]
public class DarkovInteractiveObjectRuntimeData
{
	public uint instanceId;

	public uint templateId;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 scale = Vector3.one;

	private string _paramOverrides;

	private string _cachedParam;

	public string Param
	{
		get
		{
			if (_cachedParam != null)
			{
				return _cachedParam;
			}
			if (!string.IsNullOrEmpty(_paramOverrides))
			{
				_cachedParam = _paramOverrides;
				return _cachedParam;
			}
			CMPEJBMILLI dataById = LKPKEOCIFAI.JGHEOKGBLBC.GetDataById(templateId);
			_cachedParam = ((dataById != null) ? dataById.BLBAOLKJKLI : string.Empty);
			return _cachedParam;
		}
	}

	public override string ToString()
	{
		return $"InteractiveObject InstanceId={instanceId}, TemplateId={templateId}, " + $"Pos={position}, Rot={rotation.eulerAngles}, Scale={scale}, Params={Param}, _paramOverrides={_paramOverrides}";
	}

	internal void GGKJKFHHIEJ(string HABODKHJOLD)
	{
		_paramOverrides = HABODKHJOLD;
		_cachedParam = null;
	}
}
