using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTrialGroupChange : ProtoPoolBase, IExtensible
{
	[ProtoContract(Name = "trials")]
	public class Trials : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private int? __pbn__pos;

		private uint? __pbn__id;

		[ProtoMember(1, Name = "pos")]
		public int pos
		{
			get
			{
				return __pbn__pos.GetValueOrDefault();
			}
			set
			{
				__pbn__pos = value;
			}
		}

		[ProtoMember(2, Name = "id")]
		public uint id
		{
			get
			{
				return __pbn__id.GetValueOrDefault();
			}
			set
			{
				__pbn__id = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetPos(int pos)
		{
			if (!ProtoPoolBase.CheckDefault(pos))
			{
				this.pos = pos;
			}
		}

		public bool ShouldSerializePos()
		{
			return __pbn__pos.HasValue;
		}

		public void ResetPos()
		{
			__pbn__pos = null;
		}

		public void SetId(uint id)
		{
			if (!ProtoPoolBase.CheckDefault(id))
			{
				this.id = id;
			}
		}

		public bool ShouldSerializeId()
		{
			return __pbn__id.HasValue;
		}

		public void ResetId()
		{
			__pbn__id = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetPos();
			ResetId();
		}
	}

	private IExtension __pbn__extensionData;

	private bool? __pbn__open;

	private bool? __pbn__force;

	private uint? __pbn__trialId;

	[ProtoMember(1, Name = "open")]
	public bool open
	{
		get
		{
			return __pbn__open == true;
		}
		set
		{
			__pbn__open = value;
		}
	}

	[ProtoMember(2, Name = "force")]
	public bool force
	{
		get
		{
			return __pbn__force == true;
		}
		set
		{
			__pbn__force = value;
		}
	}

	[ProtoMember(3, Name = "trial_heros")]
	public List<Trials> trialHeros { get; } = new List<Trials>();

	[ProtoMember(4, Name = "trial_pets")]
	public List<Trials> trialPets { get; } = new List<Trials>();

	[ProtoMember(5, Name = "trial_control")]
	public Trials trialControl { get; set; }

	[ProtoMember(6, Name = "trial_id")]
	public uint trialId
	{
		get
		{
			return __pbn__trialId.GetValueOrDefault();
		}
		set
		{
			__pbn__trialId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpen(bool open)
	{
		if (!ProtoPoolBase.CheckDefault(open))
		{
			this.open = open;
		}
	}

	public bool ShouldSerializeOpen()
	{
		return __pbn__open.HasValue;
	}

	public void ResetOpen()
	{
		__pbn__open = null;
	}

	public void SetForce(bool force)
	{
		if (!ProtoPoolBase.CheckDefault(force))
		{
			this.force = force;
		}
	}

	public bool ShouldSerializeForce()
	{
		return __pbn__force.HasValue;
	}

	public void ResetForce()
	{
		__pbn__force = null;
	}

	public void SetTrialId(uint trialId)
	{
		if (!ProtoPoolBase.CheckDefault(trialId))
		{
			this.trialId = trialId;
		}
	}

	public bool ShouldSerializeTrialId()
	{
		return __pbn__trialId.HasValue;
	}

	public void ResetTrialId()
	{
		__pbn__trialId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOpen();
		ResetForce();
		foreach (Trials trialHero in trialHeros)
		{
			if (trialHero != null)
			{
				ProtoFactory.Recycle(trialHero);
			}
		}
		trialHeros.Clear();
		foreach (Trials trialPet in trialPets)
		{
			if (trialPet != null)
			{
				ProtoFactory.Recycle(trialPet);
			}
		}
		trialPets.Clear();
		if (trialControl != null)
		{
			ProtoFactory.Recycle(trialControl);
			trialControl = null;
		}
		ResetTrialId();
	}
}
