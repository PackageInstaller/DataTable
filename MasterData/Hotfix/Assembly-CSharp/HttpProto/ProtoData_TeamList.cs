using System;

namespace HttpProto;

[Serializable]
public class ProtoData_TeamList
{
	public int curTeamId;

	public ProtoData_TeamBuddy[] list;

	public ProtoData_TeamBuddy[] _list => list ?? new ProtoData_TeamBuddy[0];
}
