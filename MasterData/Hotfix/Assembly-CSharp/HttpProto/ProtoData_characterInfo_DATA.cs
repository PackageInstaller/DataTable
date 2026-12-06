using System;

namespace HttpProto;

[Serializable]
public class ProtoData_characterInfo_DATA
{
	public ProtoData_characterInfo[] charaList;

	public int curCharaId;

	public ProtoData_characterInfo[] _charaList
	{
		get
		{
			if (charaList != null)
			{
				return charaList;
			}
			return new ProtoData_characterInfo[0];
		}
	}
}
