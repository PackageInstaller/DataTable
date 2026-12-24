namespace VGame.AutoTest
{
	[Serializable]
	public class ExpectSpec
	{
		[JsonProperty("mode")]
		public string Mode = "any";

		[JsonProperty("win")]
		public float Window = 1.2f;

		[JsonProperty("obs")]
		public List<ObservationSpec> Observations;

		public const string MODE_ANY = "any";

		public const string MODE_ALL = "all";

		[JsonIgnore]
		public bool HasObservations
		{
			get
			{
				if (Observations != null)
				{
					return Observations.Count > 0;
				}
				return false;
			}
		}

		public bool HasEventObservation()
		{
			if (Observations == null)
			{
				return false;
			}
			for (int i = 0; i < Observations.Count; i++)
			{
				if (Observations[i] != null && Observations[i].Kind == "evt")
				{
					return true;
				}
			}
			return false;
		}
	}
}
