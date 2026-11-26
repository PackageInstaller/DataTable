using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCExplorationSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__login;

	[ProtoMember(1, Name = "map_info")]
	public List<ExplorationMapInfo> mapInfoes { get; } = new List<ExplorationMapInfo>();

	[ProtoMember(2, Name = "mission_info")]
	public List<ExplorationMissionInfo> missionInfoes { get; } = new List<ExplorationMissionInfo>();

	[ProtoMember(3, Name = "login")]
	public bool login
	{
		get
		{
			return __pbn__login == true;
		}
		set
		{
			__pbn__login = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLogin(bool login)
	{
		if (!ProtoPoolBase.CheckDefault(login))
		{
			this.login = login;
		}
	}

	public bool ShouldSerializeLogin()
	{
		return __pbn__login.HasValue;
	}

	public void ResetLogin()
	{
		__pbn__login = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ExplorationMapInfo mapInfo in mapInfoes)
		{
			if (mapInfo != null)
			{
				ProtoFactory.Recycle(mapInfo);
			}
		}
		mapInfoes.Clear();
		foreach (ExplorationMissionInfo missionInfo in missionInfoes)
		{
			if (missionInfo != null)
			{
				ProtoFactory.Recycle(missionInfo);
			}
		}
		missionInfoes.Clear();
		ResetLogin();
	}
}
