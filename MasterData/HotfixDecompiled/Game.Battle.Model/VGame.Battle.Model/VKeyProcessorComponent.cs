namespace VGame.Battle.Model
{
	public class VKeyProcessorComponent : Entity, IAwake
	{
		public readonly Dictionary<int, IVKeyHandler> handlers = new Dictionary<int, IVKeyHandler>();

		public readonly VKeyProcessorContext context = new VKeyProcessorContext();
	}
}
