using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AlanTools.ArrayMeshTerrain;
using LogEngine;
using UnityEngine;

public class GPLKNMGLCPK : NNMDFGDHBIO
{
	private struct KBHJJPNFJMJ
	{
		public ArrayMeshTerrainTileRecord CFAGEAGKLIM;

		public Collider HJOOGFPJGEP;

		public Bounds NOOCIDIJLCD;
	}

	private const float JMCEJMDAMGB = 1f;

	private const int GEOOBNIAALG = 8;

	private readonly Dictionary<int, KBHJJPNFJMJ> JDONAFKJCAF = new Dictionary<int, KBHJJPNFJMJ>();

	private readonly RaycastHit[] AFKKCCDHJGN = new RaycastHit[8];

	private int MCCADIHEMKG;

	private Bounds DPLBDFHHNPK;

	private bool CENFACGKNJL;

	[CompilerGenerated]
	private uint GHPNBBOJNPD__BackingField;

	public int FLHKLHENNMP => JDONAFKJCAF.Count;

	public Bounds MOAKJLBFCCC
	{
		get
		{
			if (!CENFACGKNJL)
			{
				return default;
			}
			return DPLBDFHHNPK;
		}
	}

	public int LFFKEFLPEBG => MCCADIHEMKG;

	public uint OJKLFJCIMBC
	{
		[CompilerGenerated]
		get
		{
			return GHPNBBOJNPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHPNBBOJNPD__BackingField = value;
		}
	}

	public override void BIAFEHHDHEF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((byte)/*Error near IL_0003: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool ICGNMAFLHGK(Vector3 MJKKFAGFKPA, out float KLCPEBDGJAM)
	{
		if (FPDCDGNBOOI(MJKKFAGFKPA, out var HCAMKFEPJJI))
		{
			KLCPEBDGJAM = HCAMKFEPJJI.FMGBEOFMIDM.y;
			return true;
		}
		KLCPEBDGJAM = 0f;
		return false;
	}

	public override void DMACILDKJIL()
	{
	}

	public void EEEIBOMBNPL(IKNOCIGCPDI OEOKDLCHBEC)
	{
		GameObject gameObject = OEOKDLCHBEC?.BJNGHCLFJAL;
		if (gameObject == null)
		{
			return;
		}
		ArrayMeshTerrainTileRecord component = gameObject.GetComponent<ArrayMeshTerrainTileRecord>();
		if (component == null)
		{
			return;
		}
		Collider component2 = gameObject.GetComponent<Collider>();
		if (component2 == null)
		{
			LoggerHelper.Error("[DarKovTerrain] Terrain tile has no collider. name:" + gameObject.name);
			return;
		}
		int instanceID = component2.GetInstanceID();
		if (!JDONAFKJCAF.ContainsKey(instanceID))
		{
			Bounds bounds = component2.bounds;
			JDONAFKJCAF.Add(instanceID, new KBHJJPNFJMJ
			{
				CFAGEAGKLIM = component,
				HJOOGFPJGEP = component2,
				NOOCIDIJLCD = bounds
			});
			OJKLFJCIMBC++;
			MCCADIHEMKG |= 1 << gameObject.layer;
			if (CENFACGKNJL)
			{
				DPLBDFHHNPK.Encapsulate(bounds);
				return;
			}
			DPLBDFHHNPK = bounds;
			CENFACGKNJL = true;
		}
	}

	public void GNCHLMIOCBK(IKNOCIGCPDI OEOKDLCHBEC)
	{
		GameObject gameObject = OEOKDLCHBEC?.BJNGHCLFJAL;
		if (!(gameObject == null))
		{
			Collider component = gameObject.GetComponent<Collider>();
			if (!(component == null) && JDONAFKJCAF.Remove(component.GetInstanceID()))
			{
				OJKLFJCIMBC++;
			}
		}
	}

	public bool FLGFFBODFBE(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, out GFGEGLLOJPE HCAMKFEPJJI)
	{
		HCAMKFEPJJI = default;
		if (MCCADIHEMKG == 0 || JDONAFKJCAF.Count == 0)
		{
			return false;
		}
		Vector3 vector = BHPNAHLMIHE - FEJNILNCPEL;
		float magnitude = vector.magnitude;
		if (magnitude <= Mathf.Epsilon)
		{
			return false;
		}
		int num = Physics.RaycastNonAlloc(FEJNILNCPEL, vector / magnitude, AFKKCCDHJGN, magnitude, MCCADIHEMKG, QueryTriggerInteraction.Ignore);
		if (num <= 0)
		{
			return false;
		}
		bool result = false;
		float num2 = float.MaxValue;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = AFKKCCDHJGN[i];
			if (!(raycastHit.distance >= num2) && !(raycastHit.collider == null) && JDONAFKJCAF.TryGetValue(raycastHit.collider.GetInstanceID(), out var value))
			{
				num2 = raycastHit.distance;
				HCAMKFEPJJI = new GFGEGLLOJPE
				{
					FMGBEOFMIDM = raycastHit.point,
					FKEOEKIOIKN = raycastHit.normal,
					CBMMNJHIOLH = raycastHit.distance,
					BFJKNEJKHCF = value.CFAGEAGKLIM.TerrainId,
					KCGCPKLAEOI = value.CFAGEAGKLIM.Tx,
					GFNHLFENBCK = value.CFAGEAGKLIM.Tz
				};
				result = true;
			}
		}
		return result;
	}

	public bool FPDCDGNBOOI(Vector3 MJKKFAGFKPA, out GFGEGLLOJPE HCAMKFEPJJI)
	{
		HCAMKFEPJJI = default;
		if (!CENFACGKNJL || JDONAFKJCAF.Count == 0)
		{
			return false;
		}
		Vector3 fEJNILNCPEL = new Vector3(MJKKFAGFKPA.x, DPLBDFHHNPK.max.y + 1f, MJKKFAGFKPA.z);
		Vector3 bHPNAHLMIHE = new Vector3(MJKKFAGFKPA.x, DPLBDFHHNPK.min.y - 1f, MJKKFAGFKPA.z);
		return FLGFFBODFBE(fEJNILNCPEL, bHPNAHLMIHE, out HCAMKFEPJJI);
	}

	public override void HFDIIEGCJFF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((byte)/*Error near IL_0003: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool BONFGBEPNPM(Vector3 MJKKFAGFKPA)
	{
		int KLOCPNNHDOL;
		int FEGOCKJALNN;
		int ONFDLIBHHFG;
		return FGIEGNJHICF(MJKKFAGFKPA, out KLOCPNNHDOL, out FEGOCKJALNN, out ONFDLIBHHFG);
	}

	public void NIJCKENBIHJ()
	{
		OJKLFJCIMBC++;
		JDONAFKJCAF.Clear();
		MCCADIHEMKG = 0;
		DPLBDFHHNPK = default;
		CENFACGKNJL = false;
	}

	public void PPMNCABJPFK(List<Bounds> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		PLDNADKNAIA.Clear();
		foreach (KBHJJPNFJMJ value in JDONAFKJCAF.Values)
		{
			PLDNADKNAIA.Add(value.NOOCIDIJLCD);
		}
	}

	public bool FGIEGNJHICF(Vector3 MJKKFAGFKPA, out int KLOCPNNHDOL, out int FEGOCKJALNN, out int ONFDLIBHHFG)
	{
		KLOCPNNHDOL = 0;
		FEGOCKJALNN = 0;
		ONFDLIBHHFG = 0;
		foreach (KBHJJPNFJMJ value in JDONAFKJCAF.Values)
		{
			Bounds nOOCIDIJLCD = value.NOOCIDIJLCD;
			if (!(MJKKFAGFKPA.x < nOOCIDIJLCD.min.x) && !(MJKKFAGFKPA.x > nOOCIDIJLCD.max.x) && !(MJKKFAGFKPA.z < nOOCIDIJLCD.min.z) && !(MJKKFAGFKPA.z > nOOCIDIJLCD.max.z))
			{
				KLOCPNNHDOL = value.CFAGEAGKLIM.TerrainId;
				FEGOCKJALNN = value.CFAGEAGKLIM.Tx;
				ONFDLIBHHFG = value.CFAGEAGKLIM.Tz;
				return true;
			}
		}
		return false;
	}
}
