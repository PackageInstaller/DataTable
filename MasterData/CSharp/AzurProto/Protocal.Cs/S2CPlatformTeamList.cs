using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class S2CPlatformTeamList : ProtoPoolBase, IExtensible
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

	[ProtoMember(2, Name = "teams")]
	public List<MatchTeamData> teams { get; } = new List<MatchTeamData>();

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
		foreach (MatchTeamData team in teams)
		{
			if (team != null)
			{
				ProtoFactory.Recycle(team);
			}
		}
		teams.Clear();
	}
}
