using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetMultiCampaignTeamOption : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__stay;

	[ProtoMember(1, Name = "stay")]
	public bool stay
	{
		get
		{
			return __pbn__stay == true;
		}
		set
		{
			__pbn__stay = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStay(bool stay)
	{
		if (!ProtoPoolBase.CheckDefault(stay))
		{
			this.stay = stay;
		}
	}

	public bool ShouldSerializeStay()
	{
		return __pbn__stay.HasValue;
	}

	public void ResetStay()
	{
		__pbn__stay = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStay();
	}
}
