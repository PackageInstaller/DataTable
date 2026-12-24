namespace VGame.Model.Network
{
	public interface IResp : IMsg
	{
		RetInfo RetInfo { get; set; }
	}
}
