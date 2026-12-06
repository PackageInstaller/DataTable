using System;
using System.Collections.Generic;

public static class KFAHIKCDGDL
{
	public const string PPPGCBJOKOO = "Battle.Freeze";

	public const string JEFDLOLKJAK = "Battle.Visible";

	public const string BEKIFDIIKJM = "Battle.Encounter";

	public const string MBBJKNPBANJ = "Actor.Shoot";

	public const string HGKBIPIJPOJ = "Flow.Wait";

	public const string MFKKAAABDMF = "Flow.WaitAll";

	public const string DGNDLHCECKO = "Flow.Signal";

	public const string IHCNFIANGGL = "Flow.FinishStage";

	public const string OJHNOAGENKE = "Screen.Fade";

	public const string CDNHLOIPKAK = "Avg.Play";

	public const string NAJBJAAOAMI = "Actor.Visible";

	public const string PDPBGDIFJIH = "Actor.PlaceAt";

	public const string EAMLLACBEGD = "Actor.Face";

	public const string HHPPDJKLMCO = "Actor.PlayAnim";

	public const string NAADFGJHBCB = "Actor.MoveTo";

	public const string OAOPJCANPIJ = "Camera.Activate";

	public const string LBOIPILJALE = "Camera.Move";

	public const string KJLNIPHHGGE = "Camera.Release";

	private static readonly HashSet<string> DMCGJPNFABL = new HashSet<string>(StringComparer.Ordinal)
	{
		"Battle.Freeze", "Battle.Visible", "Battle.Encounter", "Actor.Shoot", "Flow.Wait", "Flow.WaitAll", "Flow.Signal", "Flow.FinishStage", "Screen.Fade", "Avg.Play",
		"Actor.Visible", "Actor.PlaceAt", "Actor.Face", "Actor.PlayAnim", "Actor.MoveTo", "Camera.Activate", "Camera.Move", "Camera.Release"
	};

	public static ICollection<string> LIHJJMOOKNP => DMCGJPNFABL;

	public static bool IFJABGMAMOB(string OJAMANCMPFO)
	{
		if (!string.IsNullOrEmpty(OJAMANCMPFO))
		{
			return DMCGJPNFABL.Contains(OJAMANCMPFO);
		}
		return false;
	}
}
