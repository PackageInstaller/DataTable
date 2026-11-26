using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSComboEnd : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__comboNum;

	private ulong? __pbn__comboDamage;

	[ProtoMember(1, Name = "combo_num")]
	public uint comboNum
	{
		get
		{
			return __pbn__comboNum.GetValueOrDefault();
		}
		set
		{
			__pbn__comboNum = value;
		}
	}

	[ProtoMember(2, Name = "combo_damage")]
	public ulong comboDamage
	{
		get
		{
			return __pbn__comboDamage.GetValueOrDefault();
		}
		set
		{
			__pbn__comboDamage = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetComboNum(uint comboNum)
	{
		if (!ProtoPoolBase.CheckDefault(comboNum))
		{
			this.comboNum = comboNum;
		}
	}

	public bool ShouldSerializeComboNum()
	{
		return __pbn__comboNum.HasValue;
	}

	public void ResetComboNum()
	{
		__pbn__comboNum = null;
	}

	public void SetComboDamage(ulong comboDamage)
	{
		if (!ProtoPoolBase.CheckDefault(comboDamage))
		{
			this.comboDamage = comboDamage;
		}
	}

	public bool ShouldSerializeComboDamage()
	{
		return __pbn__comboDamage.HasValue;
	}

	public void ResetComboDamage()
	{
		__pbn__comboDamage = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetComboNum();
		ResetComboDamage();
	}
}
