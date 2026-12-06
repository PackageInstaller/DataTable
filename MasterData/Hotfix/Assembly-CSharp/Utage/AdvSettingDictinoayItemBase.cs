namespace Utage;

public abstract class AdvSettingDictinoayItemBase : IAdvSettingData
{
	private string key;

	public string Key => key;

	public StringGridRow RowData { get; protected set; }

	internal void InitKey(string key)
	{
		this.key = key;
	}

	internal bool InitFromStringGridRowMain(StringGridRow row)
	{
		RowData = row;
		return InitFromStringGridRow(row);
	}

	public abstract bool InitFromStringGridRow(StringGridRow row);

	protected AdvSettingDictinoayItemBase()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
