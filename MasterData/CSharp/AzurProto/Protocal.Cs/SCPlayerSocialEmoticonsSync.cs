using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerSocialEmoticonsSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curEmoticonsId;

	[ProtoMember(1, Name = "infos")]
	public List<SocialEmoticons> infos { get; } = new List<SocialEmoticons>();

	[ProtoMember(2, Name = "social_wheel")]
	public List<SocialWheel> socialWheels { get; } = new List<SocialWheel>();

	[ProtoMember(3, Name = "cur_emoticons_id")]
	public uint curEmoticonsId
	{
		get
		{
			return __pbn__curEmoticonsId.GetValueOrDefault();
		}
		set
		{
			__pbn__curEmoticonsId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurEmoticonsId(uint curEmoticonsId)
	{
		if (!ProtoPoolBase.CheckDefault(curEmoticonsId))
		{
			this.curEmoticonsId = curEmoticonsId;
		}
	}

	public bool ShouldSerializeCurEmoticonsId()
	{
		return __pbn__curEmoticonsId.HasValue;
	}

	public void ResetCurEmoticonsId()
	{
		__pbn__curEmoticonsId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SocialEmoticons info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
		foreach (SocialWheel socialWheel in socialWheels)
		{
			if (socialWheel != null)
			{
				ProtoFactory.Recycle(socialWheel);
			}
		}
		socialWheels.Clear();
		ResetCurEmoticonsId();
	}
}
