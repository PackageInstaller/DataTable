namespace Utage;

public class AdvVoiceSetting : IAssetFileSoundSettingData, IAssetFileSettingData
{
	public StringGridRow RowData { get; private set; }

	public float IntroTime
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public float Volume => 1f;

	public AdvVoiceSetting(StringGridRow row)
	{
		RowData = row;
	}
}
