using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class EvalLuaRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private EvalLuaType? __pbn__evId;

	private int? __pbn__param;

	[ProtoMember(1)]
	[DefaultValue(EvalLuaType.ELTSceneInit)]
	public EvalLuaType evId
	{
		get
		{
			return __pbn__evId ?? EvalLuaType.ELTSceneInit;
		}
		set
		{
			__pbn__evId = value;
		}
	}

	[ProtoMember(2, Name = "param")]
	public int param
	{
		get
		{
			return __pbn__param.GetValueOrDefault();
		}
		set
		{
			__pbn__param = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEvId(EvalLuaType evId)
	{
		if (!ProtoPoolBase.CheckDefault(in evId))
		{
			this.evId = evId;
		}
	}

	public bool ShouldSerializeEvId()
	{
		return __pbn__evId.HasValue;
	}

	public void ResetEvId()
	{
		__pbn__evId = null;
	}

	public void SetParam(int param)
	{
		if (!ProtoPoolBase.CheckDefault(param))
		{
			this.param = param;
		}
	}

	public bool ShouldSerializeParam()
	{
		return __pbn__param.HasValue;
	}

	public void ResetParam()
	{
		__pbn__param = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEvId();
		ResetParam();
	}
}
