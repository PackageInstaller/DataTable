namespace VGame.Model
{
	public interface ICultivationCharacterPropertyChangeEvt<T> where T : ICultivationCharacterPropertyChangeInfo
	{
		int CmdID { get; set; }

		List<T> ChangeInfos { get; set; }
	}
}
