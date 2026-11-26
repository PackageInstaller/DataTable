using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventTaskData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__totalCostStamina;

	[ProtoMember(1, Name = "total_cost_stamina")]
	public uint totalCostStamina
	{
		get
		{
			return __pbn__totalCostStamina.GetValueOrDefault();
		}
		set
		{
			__pbn__totalCostStamina = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTotalCostStamina(uint totalCostStamina)
	{
		if (!ProtoPoolBase.CheckDefault(totalCostStamina))
		{
			this.totalCostStamina = totalCostStamina;
		}
	}

	public bool ShouldSerializeTotalCostStamina()
	{
		return __pbn__totalCostStamina.HasValue;
	}

	public void ResetTotalCostStamina()
	{
		__pbn__totalCostStamina = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTotalCostStamina();
	}
}
