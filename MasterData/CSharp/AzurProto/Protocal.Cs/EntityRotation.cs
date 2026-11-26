using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntityRotation : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private float? __pbn__angle;

	[ProtoMember(1, Name = "angle")]
	public float angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAngle(float angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAngle();
	}
}
