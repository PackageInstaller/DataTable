namespace VGame.Model
{
	public interface ICultivationTeamPropertyChangeEvt<T> where T : ICultivationTeamPropertyChangeInfo
	{
		int CmdID { get; set; }

		T ChangeInfo { get; set; }
	}
}
