using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTransformSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curTranId;

	private uint? __pbn__curLevel;

	[ProtoMember(1, Name = "cur_tran_id")]
	public uint curTranId
	{
		get
		{
			return __pbn__curTranId.GetValueOrDefault();
		}
		set
		{
			__pbn__curTranId = value;
		}
	}

	[ProtoMember(2, Name = "cur_level")]
	public uint curLevel
	{
		get
		{
			return __pbn__curLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__curLevel = value;
		}
	}

	[ProtoMember(3, Name = "detail_data")]
	public GroupHero detailData { get; set; }

	[ProtoMember(4, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(5, Name = "skills")]
	public List<UnitSkillInfo> skills { get; } = new List<UnitSkillInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurTranId(uint curTranId)
	{
		if (!ProtoPoolBase.CheckDefault(curTranId))
		{
			this.curTranId = curTranId;
		}
	}

	public bool ShouldSerializeCurTranId()
	{
		return __pbn__curTranId.HasValue;
	}

	public void ResetCurTranId()
	{
		__pbn__curTranId = null;
	}

	public void SetCurLevel(uint curLevel)
	{
		if (!ProtoPoolBase.CheckDefault(curLevel))
		{
			this.curLevel = curLevel;
		}
	}

	public bool ShouldSerializeCurLevel()
	{
		return __pbn__curLevel.HasValue;
	}

	public void ResetCurLevel()
	{
		__pbn__curLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurTranId();
		ResetCurLevel();
		if (detailData != null)
		{
			ProtoFactory.Recycle(detailData);
			detailData = null;
		}
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		foreach (UnitSkillInfo skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
	}
}
