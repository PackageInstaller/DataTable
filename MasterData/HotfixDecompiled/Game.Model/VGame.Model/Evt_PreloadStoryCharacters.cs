namespace VGame.Model
{
	public struct Evt_PreloadStoryCharacters
	{
		public ALoader Loader;

		public IReadOnlyCollection<int> Characters;

		public IReadOnlyCollection<int> ExemptCharacterIds;
	}
}
