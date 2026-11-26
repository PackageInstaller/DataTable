using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapPetItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__petId;

	private uint? __pbn__startTime;

	private bool? __pbn__finish;

	private uint? __pbn__like;

	private uint? __pbn__hate;

	private bool? __pbn__init;

	private uint? __pbn__fast;

	private uint? __pbn__hateValue;

	private uint? __pbn__likeValue;

	private uint? __pbn__keyNode;

	[ProtoMember(1, Name = "item_id")]
	public uint itemId
	{
		get
		{
			return __pbn__itemId.GetValueOrDefault();
		}
		set
		{
			__pbn__itemId = value;
		}
	}

	[ProtoMember(2, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(3, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(4, Name = "finish")]
	public bool finish
	{
		get
		{
			return __pbn__finish == true;
		}
		set
		{
			__pbn__finish = value;
		}
	}

	[ProtoMember(5, Name = "move")]
	public MoveInfo move { get; set; }

	[ProtoMember(6, Name = "like")]
	public uint like
	{
		get
		{
			return __pbn__like.GetValueOrDefault();
		}
		set
		{
			__pbn__like = value;
		}
	}

	[ProtoMember(7, Name = "hate")]
	public uint hate
	{
		get
		{
			return __pbn__hate.GetValueOrDefault();
		}
		set
		{
			__pbn__hate = value;
		}
	}

	[ProtoMember(8, Name = "init")]
	public bool init
	{
		get
		{
			return __pbn__init == true;
		}
		set
		{
			__pbn__init = value;
		}
	}

	[ProtoMember(9, Name = "fast")]
	public uint fast
	{
		get
		{
			return __pbn__fast.GetValueOrDefault();
		}
		set
		{
			__pbn__fast = value;
		}
	}

	[ProtoMember(10, Name = "hate_value")]
	public uint hateValue
	{
		get
		{
			return __pbn__hateValue.GetValueOrDefault();
		}
		set
		{
			__pbn__hateValue = value;
		}
	}

	[ProtoMember(11, Name = "like_value")]
	public uint likeValue
	{
		get
		{
			return __pbn__likeValue.GetValueOrDefault();
		}
		set
		{
			__pbn__likeValue = value;
		}
	}

	[ProtoMember(12, Name = "key_node")]
	public uint keyNode
	{
		get
		{
			return __pbn__keyNode.GetValueOrDefault();
		}
		set
		{
			__pbn__keyNode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetItemId(uint itemId)
	{
		if (!ProtoPoolBase.CheckDefault(itemId))
		{
			this.itemId = itemId;
		}
	}

	public bool ShouldSerializeItemId()
	{
		return __pbn__itemId.HasValue;
	}

	public void ResetItemId()
	{
		__pbn__itemId = null;
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetFinish(bool finish)
	{
		if (!ProtoPoolBase.CheckDefault(finish))
		{
			this.finish = finish;
		}
	}

	public bool ShouldSerializeFinish()
	{
		return __pbn__finish.HasValue;
	}

	public void ResetFinish()
	{
		__pbn__finish = null;
	}

	public void SetLike(uint like)
	{
		if (!ProtoPoolBase.CheckDefault(like))
		{
			this.like = like;
		}
	}

	public bool ShouldSerializeLike()
	{
		return __pbn__like.HasValue;
	}

	public void ResetLike()
	{
		__pbn__like = null;
	}

	public void SetHate(uint hate)
	{
		if (!ProtoPoolBase.CheckDefault(hate))
		{
			this.hate = hate;
		}
	}

	public bool ShouldSerializeHate()
	{
		return __pbn__hate.HasValue;
	}

	public void ResetHate()
	{
		__pbn__hate = null;
	}

	public void SetInit(bool init)
	{
		if (!ProtoPoolBase.CheckDefault(init))
		{
			this.init = init;
		}
	}

	public bool ShouldSerializeInit()
	{
		return __pbn__init.HasValue;
	}

	public void ResetInit()
	{
		__pbn__init = null;
	}

	public void SetFast(uint fast)
	{
		if (!ProtoPoolBase.CheckDefault(fast))
		{
			this.fast = fast;
		}
	}

	public bool ShouldSerializeFast()
	{
		return __pbn__fast.HasValue;
	}

	public void ResetFast()
	{
		__pbn__fast = null;
	}

	public void SetHateValue(uint hateValue)
	{
		if (!ProtoPoolBase.CheckDefault(hateValue))
		{
			this.hateValue = hateValue;
		}
	}

	public bool ShouldSerializeHateValue()
	{
		return __pbn__hateValue.HasValue;
	}

	public void ResetHateValue()
	{
		__pbn__hateValue = null;
	}

	public void SetLikeValue(uint likeValue)
	{
		if (!ProtoPoolBase.CheckDefault(likeValue))
		{
			this.likeValue = likeValue;
		}
	}

	public bool ShouldSerializeLikeValue()
	{
		return __pbn__likeValue.HasValue;
	}

	public void ResetLikeValue()
	{
		__pbn__likeValue = null;
	}

	public void SetKeyNode(uint keyNode)
	{
		if (!ProtoPoolBase.CheckDefault(keyNode))
		{
			this.keyNode = keyNode;
		}
	}

	public bool ShouldSerializeKeyNode()
	{
		return __pbn__keyNode.HasValue;
	}

	public void ResetKeyNode()
	{
		__pbn__keyNode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetPetId();
		ResetStartTime();
		ResetFinish();
		if (move != null)
		{
			ProtoFactory.Recycle(move);
			move = null;
		}
		ResetLike();
		ResetHate();
		ResetInit();
		ResetFast();
		ResetHateValue();
		ResetLikeValue();
		ResetKeyNode();
	}
}
