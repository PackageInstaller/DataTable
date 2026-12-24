namespace VGame.ModelView
{
	public class TerrainViewComponent : Entity, IAwake, IDestroy
	{
		public int CreatingCount;

		public GameObject TerrainRoot { get; set; }

		public ERoundScoreType RoundScoreType { get; set; }

		public Vector3 InitPos { get; set; }
	}
}
