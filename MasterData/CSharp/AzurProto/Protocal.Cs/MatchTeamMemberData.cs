using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchTeamMemberData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pid;

	private string __pbn__name;

	private uint? __pbn__lv;

	private uint? __pbn__controlHero;

	private uint? __pbn__uiStatus;

	private ulong? __pbn__ts;

	private uint? __pbn__ping;

	private uint? __pbn__sceneType;

	[ProtoMember(1, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(3, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(4, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(5, Name = "control_hero")]
	public uint controlHero
	{
		get
		{
			return __pbn__controlHero.GetValueOrDefault();
		}
		set
		{
			__pbn__controlHero = value;
		}
	}

	[ProtoMember(6, Name = "heros")]
	public List<MatchTeamHeroData> heros { get; } = new List<MatchTeamHeroData>();

	[ProtoMember(7, Name = "ui_status")]
	public uint uiStatus
	{
		get
		{
			return __pbn__uiStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__uiStatus = value;
		}
	}

	[ProtoMember(8, Name = "ts")]
	public ulong ts
	{
		get
		{
			return __pbn__ts.GetValueOrDefault();
		}
		set
		{
			__pbn__ts = value;
		}
	}

	[ProtoMember(9, Name = "attr")]
	public TeamMemberAttr attr { get; set; }

	[ProtoMember(10, Name = "ping")]
	public uint ping
	{
		get
		{
			return __pbn__ping.GetValueOrDefault();
		}
		set
		{
			__pbn__ping = value;
		}
	}

	[ProtoMember(11, Name = "pet_group")]
	public TeamMemberPetDuelGroup petGroup { get; set; }

	[ProtoMember(12, Name = "scene_type")]
	public uint sceneType
	{
		get
		{
			return __pbn__sceneType.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneType = value;
		}
	}

	[ProtoMember(13, Name = "wardrobe")]
	public WardrobeInfo wardrobe { get; set; }

	[ProtoMember(14, Name = "clothes")]
	public ClothesInfo clothes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetControlHero(uint controlHero)
	{
		if (!ProtoPoolBase.CheckDefault(controlHero))
		{
			this.controlHero = controlHero;
		}
	}

	public bool ShouldSerializeControlHero()
	{
		return __pbn__controlHero.HasValue;
	}

	public void ResetControlHero()
	{
		__pbn__controlHero = null;
	}

	public void SetUiStatus(uint uiStatus)
	{
		if (!ProtoPoolBase.CheckDefault(uiStatus))
		{
			this.uiStatus = uiStatus;
		}
	}

	public bool ShouldSerializeUiStatus()
	{
		return __pbn__uiStatus.HasValue;
	}

	public void ResetUiStatus()
	{
		__pbn__uiStatus = null;
	}

	public void SetTs(ulong ts)
	{
		if (!ProtoPoolBase.CheckDefault(ts))
		{
			this.ts = ts;
		}
	}

	public bool ShouldSerializeTs()
	{
		return __pbn__ts.HasValue;
	}

	public void ResetTs()
	{
		__pbn__ts = null;
	}

	public void SetPing(uint ping)
	{
		if (!ProtoPoolBase.CheckDefault(ping))
		{
			this.ping = ping;
		}
	}

	public bool ShouldSerializePing()
	{
		return __pbn__ping.HasValue;
	}

	public void ResetPing()
	{
		__pbn__ping = null;
	}

	public void SetSceneType(uint sceneType)
	{
		if (!ProtoPoolBase.CheckDefault(sceneType))
		{
			this.sceneType = sceneType;
		}
	}

	public bool ShouldSerializeSceneType()
	{
		return __pbn__sceneType.HasValue;
	}

	public void ResetSceneType()
	{
		__pbn__sceneType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPid();
		ResetName();
		ResetLv();
		ResetControlHero();
		foreach (MatchTeamHeroData hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		ResetUiStatus();
		ResetTs();
		if (attr != null)
		{
			ProtoFactory.Recycle(attr);
			attr = null;
		}
		ResetPing();
		if (petGroup != null)
		{
			ProtoFactory.Recycle(petGroup);
			petGroup = null;
		}
		ResetSceneType();
		if (wardrobe != null)
		{
			ProtoFactory.Recycle(wardrobe);
			wardrobe = null;
		}
		if (clothes != null)
		{
			ProtoFactory.Recycle(clothes);
			clothes = null;
		}
	}
}
