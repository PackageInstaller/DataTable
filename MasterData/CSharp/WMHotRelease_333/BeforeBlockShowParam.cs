public class BeforeBlockShowParam : IParam
{
	public BaseUnitCtrl block;

	public bool needShow = true;

	public override void Clear()
	{
		block = null;
		needShow = true;
	}
}
