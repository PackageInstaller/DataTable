using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillMovePoint : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__index;

	[ProtoMember(1, Name = "index")]
	[DefaultValue("")]
	public string index
	{
		get
		{
			return __pbn__index ?? "";
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(2, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(3, Name = "dir")]
	public Position dir { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIndex(string index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index != null;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIndex();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		if (dir != null)
		{
			ProtoFactory.Recycle(dir);
			dir = null;
		}
	}
}
