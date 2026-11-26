using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class S2CPlatformApplyHubNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sceneType;

	private ulong? __pbn__failTeamId;

	[ProtoMember(1, Name = "scene_type")]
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

	[ProtoMember(2, Name = "fail_team_id")]
	public ulong failTeamId
	{
		get
		{
			return __pbn__failTeamId.GetValueOrDefault();
		}
		set
		{
			__pbn__failTeamId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetFailTeamId(ulong failTeamId)
	{
		if (!ProtoPoolBase.CheckDefault(failTeamId))
		{
			this.failTeamId = failTeamId;
		}
	}

	public bool ShouldSerializeFailTeamId()
	{
		return __pbn__failTeamId.HasValue;
	}

	public void ResetFailTeamId()
	{
		__pbn__failTeamId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSceneType();
		ResetFailTeamId();
	}
}
