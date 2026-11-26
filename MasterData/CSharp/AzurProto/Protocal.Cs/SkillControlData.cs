using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SkillControlData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__currSkillId;

	private bool? __pbn__currSkillEffectDone;

	private uint? __pbn__currSkillSubIndex;

	[ProtoMember(1, Name = "curr_skill_id")]
	public uint currSkillId
	{
		get
		{
			return __pbn__currSkillId.GetValueOrDefault();
		}
		set
		{
			__pbn__currSkillId = value;
		}
	}

	[ProtoMember(2, Name = "curr_skill_effect_done")]
	public bool currSkillEffectDone
	{
		get
		{
			return __pbn__currSkillEffectDone == true;
		}
		set
		{
			__pbn__currSkillEffectDone = value;
		}
	}

	[ProtoMember(4, Name = "curr_skill_sub_index")]
	public uint currSkillSubIndex
	{
		get
		{
			return __pbn__currSkillSubIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__currSkillSubIndex = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurrSkillId(uint currSkillId)
	{
		if (!ProtoPoolBase.CheckDefault(currSkillId))
		{
			this.currSkillId = currSkillId;
		}
	}

	public bool ShouldSerializeCurrSkillId()
	{
		return __pbn__currSkillId.HasValue;
	}

	public void ResetCurrSkillId()
	{
		__pbn__currSkillId = null;
	}

	public void SetCurrSkillEffectDone(bool currSkillEffectDone)
	{
		if (!ProtoPoolBase.CheckDefault(currSkillEffectDone))
		{
			this.currSkillEffectDone = currSkillEffectDone;
		}
	}

	public bool ShouldSerializeCurrSkillEffectDone()
	{
		return __pbn__currSkillEffectDone.HasValue;
	}

	public void ResetCurrSkillEffectDone()
	{
		__pbn__currSkillEffectDone = null;
	}

	public void SetCurrSkillSubIndex(uint currSkillSubIndex)
	{
		if (!ProtoPoolBase.CheckDefault(currSkillSubIndex))
		{
			this.currSkillSubIndex = currSkillSubIndex;
		}
	}

	public bool ShouldSerializeCurrSkillSubIndex()
	{
		return __pbn__currSkillSubIndex.HasValue;
	}

	public void ResetCurrSkillSubIndex()
	{
		__pbn__currSkillSubIndex = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurrSkillId();
		ResetCurrSkillEffectDone();
		ResetCurrSkillSubIndex();
	}
}
