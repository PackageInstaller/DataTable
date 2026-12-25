using System;
using System.Text;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class TravelStageVO
{
	public HomeTravelEventPoolType EventPoolType;

	public DateTime StartDt;

	public DateTime EndDt;

	public double GetDuration()
	{
		return (EndDt - StartDt).TotalSeconds;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EventPoolType: ");
		stringBuilder.Append(EventPoolType.ToString());
		stringBuilder.Append(", StartDt: ");
		stringBuilder.Append(StartDt.ToString("yyyy-MM-dd HH:mm:ss:ms"));
		stringBuilder.Append(", EndDt: ");
		stringBuilder.Append(EndDt.ToString("yyyy-MM-dd HH:mm:ss:ms"));
		stringBuilder.Append(", Duration: ");
		stringBuilder.Append(GetDuration().ToString());
		stringBuilder.Append("s");
		return stringBuilder.ToString();
	}
}
