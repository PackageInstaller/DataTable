using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class EvalLuaReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private EvalLuaType? __pbn__evId;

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

	[ProtoMember(2, Name = "param1")]
	public int[] param1s { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEvId();
		param1s = null;
	}
}
