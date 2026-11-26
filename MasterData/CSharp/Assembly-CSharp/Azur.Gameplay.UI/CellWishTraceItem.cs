namespace Azur.Gameplay.UI;

public class CellWishTraceItem : UIModule
{
	private const string Active_Success = "Active_Success";

	private const string Active_Pending = "Active_Pending";

	private const string Txt_Success = "Txt_Success";

	private const string Txt_Pending = "Txt_Pending";

	public override void Created()
	{
	}

	public void SetSuccess(bool success)
	{
		bind.SetBool("Active_Success", success);
		bind.SetBool("Active_Pending", !success);
	}

	public void SetText(string txt)
	{
		bind.SetString("Txt_Success", txt);
		bind.SetString("Txt_Pending", txt);
	}
}
