namespace VGame.Mono
{
	public class UndoSeralizedJson : MonoBehaviour
	{
		[NonSerialized]
		public string Json;

		[NonSerialized]
		public Func<string> BeforeRecoedSeralized;

		[NonSerialized]
		public Action<string> AfterUndoDeseralized;
	}
}
