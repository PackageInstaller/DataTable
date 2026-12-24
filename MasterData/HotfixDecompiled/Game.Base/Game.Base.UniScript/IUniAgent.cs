namespace Game.Base.UniScript
{
	public interface IUniAgent
	{
		bool Pause { get; }

		bool EditorPause { get; set; }
	}
}
