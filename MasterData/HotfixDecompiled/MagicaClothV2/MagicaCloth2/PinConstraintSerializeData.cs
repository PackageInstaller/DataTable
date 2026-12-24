namespace MagicaCloth2
{
	[Serializable]
	public class PinConstraintSerializeData
	{
		public bool enablePin;

		public PinConstraintSerializeData Clone()
		{
			return new PinConstraintSerializeData
			{
				enablePin = enablePin
			};
		}
	}
}
