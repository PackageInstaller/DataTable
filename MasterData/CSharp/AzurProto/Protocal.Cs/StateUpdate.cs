using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StateUpdate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__aceData4Flag;

	[ProtoMember(1, Name = "move_msg")]
	public MoveMsg moveMsg { get; set; }

	[ProtoMember(2, Name = "attribute_list")]
	public AttributeUpdateList attributeList { get; set; }

	[ProtoMember(3, Name = "fsm_info")]
	public CSFsmInfo fsmInfo { get; set; }

	[ProtoMember(4, Name = "ace_data_4")]
	public AceAntiData4 aceData4 { get; set; }

	[ProtoMember(5, Name = "ace_data_4_flag")]
	public bool aceData4Flag
	{
		get
		{
			return __pbn__aceData4Flag == true;
		}
		set
		{
			__pbn__aceData4Flag = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAceData4Flag(bool aceData4Flag)
	{
		if (!ProtoPoolBase.CheckDefault(aceData4Flag))
		{
			this.aceData4Flag = aceData4Flag;
		}
	}

	public bool ShouldSerializeAceData4Flag()
	{
		return __pbn__aceData4Flag.HasValue;
	}

	public void ResetAceData4Flag()
	{
		__pbn__aceData4Flag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (moveMsg != null)
		{
			ProtoFactory.Recycle(moveMsg);
			moveMsg = null;
		}
		if (attributeList != null)
		{
			ProtoFactory.Recycle(attributeList);
			attributeList = null;
		}
		if (fsmInfo != null)
		{
			ProtoFactory.Recycle(fsmInfo);
			fsmInfo = null;
		}
		if (aceData4 != null)
		{
			ProtoFactory.Recycle(aceData4);
			aceData4 = null;
		}
		ResetAceData4Flag();
	}
}
