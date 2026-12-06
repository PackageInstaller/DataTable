using System.Xml;

public class LTBSlgWeatherChange : LevelTriggerEventBase
{
	public COAALAOCJAO WeatherType;

	public int WeatherCfgId;

	private const string EIDDBKIMPJJ = "wheater_type";

	private const string GCFGLDOCDDB = "weather_cfgId";

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", 64.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{(int)WeatherType},{WeatherCfgId}");
		return true;
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		WeatherType = (COAALAOCJAO)int.Parse(JJFCCPGGFEN.GetAttribute("wheater_type"));
		WeatherCfgId = int.Parse(JJFCCPGGFEN.GetAttribute("weather_cfgId"));
		PNHMAIMCHNL(JJFCCPGGFEN);
	}

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 17.ToString());
		XmlElement pLDPOFHAAMB = PLDPOFHAAMB;
		int weatherType = (int)WeatherType;
		pLDPOFHAAMB.SetAttribute("wheater_type", weatherType.ToString());
		PLDPOFHAAMB.SetAttribute("weather_cfgId", WeatherCfgId.ToString());
		return PCBMEIKEKJN(PLDPOFHAAMB);
	}
}
