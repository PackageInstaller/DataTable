using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PamiMailTab : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mailType;

	[ProtoMember(1, Name = "mail_type")]
	public uint mailType
	{
		get
		{
			return __pbn__mailType.GetValueOrDefault();
		}
		set
		{
			__pbn__mailType = value;
		}
	}

	[ProtoMember(2, Name = "contents")]
	public List<PamiMailLetterContent> contents { get; } = new List<PamiMailLetterContent>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailType(uint mailType)
	{
		if (!ProtoPoolBase.CheckDefault(mailType))
		{
			this.mailType = mailType;
		}
	}

	public bool ShouldSerializeMailType()
	{
		return __pbn__mailType.HasValue;
	}

	public void ResetMailType()
	{
		__pbn__mailType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailType();
		foreach (PamiMailLetterContent content in contents)
		{
			if (content != null)
			{
				ProtoFactory.Recycle(content);
			}
		}
		contents.Clear();
	}
}
