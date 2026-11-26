using System;

namespace Lens.Framework.Managers;

[Serializable]
public class QRetileParam
{
	public string LevelName;

	public int RetileRange_Low;

	public int RetileRange_Middle;

	public int RetileRange_High;

	public int RetileRange_Ultra;

	public QRetileParam Clone()
	{
		return new QRetileParam
		{
			LevelName = LevelName,
			RetileRange_Low = RetileRange_Low,
			RetileRange_Middle = RetileRange_Middle,
			RetileRange_High = RetileRange_High,
			RetileRange_Ultra = RetileRange_Ultra
		};
	}
}
