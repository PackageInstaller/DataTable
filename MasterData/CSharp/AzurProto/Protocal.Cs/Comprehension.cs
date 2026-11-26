using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Comprehension : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrId;

	private int? __pbn__value;

	private uint? __pbn__level;

	private uint? __pbn__curExp;

	private uint? __pbn__initLevel;

	private bool? __pbn__feedFruit;

	[ProtoMember(1, Name = "attr_id")]
	public uint attrId
	{
		get
		{
			return __pbn__attrId.GetValueOrDefault();
		}
		set
		{
			__pbn__attrId = value;
		}
	}

	[ProtoMember(2, Name = "value")]
	public int value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	[ProtoMember(3, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(4, Name = "cur_exp")]
	public uint curExp
	{
		get
		{
			return __pbn__curExp.GetValueOrDefault();
		}
		set
		{
			__pbn__curExp = value;
		}
	}

	[ProtoMember(5, Name = "init_level")]
	public uint initLevel
	{
		get
		{
			return __pbn__initLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__initLevel = value;
		}
	}

	[ProtoMember(6, Name = "feed_fruit")]
	public bool feedFruit
	{
		get
		{
			return __pbn__feedFruit == true;
		}
		set
		{
			__pbn__feedFruit = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrId(uint attrId)
	{
		if (!ProtoPoolBase.CheckDefault(attrId))
		{
			this.attrId = attrId;
		}
	}

	public bool ShouldSerializeAttrId()
	{
		return __pbn__attrId.HasValue;
	}

	public void ResetAttrId()
	{
		__pbn__attrId = null;
	}

	public void SetValue(int value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetCurExp(uint curExp)
	{
		if (!ProtoPoolBase.CheckDefault(curExp))
		{
			this.curExp = curExp;
		}
	}

	public bool ShouldSerializeCurExp()
	{
		return __pbn__curExp.HasValue;
	}

	public void ResetCurExp()
	{
		__pbn__curExp = null;
	}

	public void SetInitLevel(uint initLevel)
	{
		if (!ProtoPoolBase.CheckDefault(initLevel))
		{
			this.initLevel = initLevel;
		}
	}

	public bool ShouldSerializeInitLevel()
	{
		return __pbn__initLevel.HasValue;
	}

	public void ResetInitLevel()
	{
		__pbn__initLevel = null;
	}

	public void SetFeedFruit(bool feedFruit)
	{
		if (!ProtoPoolBase.CheckDefault(feedFruit))
		{
			this.feedFruit = feedFruit;
		}
	}

	public bool ShouldSerializeFeedFruit()
	{
		return __pbn__feedFruit.HasValue;
	}

	public void ResetFeedFruit()
	{
		__pbn__feedFruit = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetValue();
		ResetLevel();
		ResetCurExp();
		ResetInitLevel();
		ResetFeedFruit();
	}
}
