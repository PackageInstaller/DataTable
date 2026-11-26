using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetDuelGroupShowInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class PetInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__confId;

		private uint? __pbn__catchItem;

		private bool? __pbn__trial;

		[ProtoMember(1, Name = "conf_id")]
		public uint confId
		{
			get
			{
				return __pbn__confId.GetValueOrDefault();
			}
			set
			{
				__pbn__confId = value;
			}
		}

		[ProtoMember(2, Name = "catch_item")]
		public uint catchItem
		{
			get
			{
				return __pbn__catchItem.GetValueOrDefault();
			}
			set
			{
				__pbn__catchItem = value;
			}
		}

		[ProtoMember(3, Name = "trial")]
		public bool trial
		{
			get
			{
				return __pbn__trial == true;
			}
			set
			{
				__pbn__trial = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetConfId(uint confId)
		{
			if (!ProtoPoolBase.CheckDefault(confId))
			{
				this.confId = confId;
			}
		}

		public bool ShouldSerializeConfId()
		{
			return __pbn__confId.HasValue;
		}

		public void ResetConfId()
		{
			__pbn__confId = null;
		}

		public void SetCatchItem(uint catchItem)
		{
			if (!ProtoPoolBase.CheckDefault(catchItem))
			{
				this.catchItem = catchItem;
			}
		}

		public bool ShouldSerializeCatchItem()
		{
			return __pbn__catchItem.HasValue;
		}

		public void ResetCatchItem()
		{
			__pbn__catchItem = null;
		}

		public void SetTrial(bool trial)
		{
			if (!ProtoPoolBase.CheckDefault(trial))
			{
				this.trial = trial;
			}
		}

		public bool ShouldSerializeTrial()
		{
			return __pbn__trial.HasValue;
		}

		public void ResetTrial()
		{
			__pbn__trial = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetConfId();
			ResetCatchItem();
			ResetTrial();
		}
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__heroId;

	[ProtoMember(1, Name = "hero_id")]
	public uint heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "pets")]
	public List<PetInfo> pets { get; } = new List<PetInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(uint heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		foreach (PetInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
	}
}
