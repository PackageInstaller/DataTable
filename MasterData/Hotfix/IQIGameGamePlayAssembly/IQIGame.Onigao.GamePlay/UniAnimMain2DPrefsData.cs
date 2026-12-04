using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class UniAnimMain2DPrefsData
{
	public Dictionary<long, Dictionary<int, UniAnimMain2DRecordData>> records = new Dictionary<long, Dictionary<int, UniAnimMain2DRecordData>>();
}
