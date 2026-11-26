using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class C2SPlatformGetTeamList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sceneType;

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

	[ProtoMember(2, Name = "filter_list")]
	public uint[] filterLists { get; set; }

	[ProtoMember(3, Name = "friends")]
	public uint[] friends { get; set; }

	[ProtoMember(4, Name = "ban")]
	public uint[] bans { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSceneType();
		filterLists = null;
		friends = null;
		bans = null;
	}
}
