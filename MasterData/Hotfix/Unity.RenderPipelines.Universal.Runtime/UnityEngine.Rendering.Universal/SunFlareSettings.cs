namespace UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class SunFlareSettings : MonoBehaviour
{
	[Header("Scene Settings")]
	public Transform sun;

	private static SunFlareSettings _instance;

	private static Volume _SunFlaresVolume;

	public static SunFlareSettings instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType<SunFlareSettings>();
				if (_instance == null)
				{
					_SunFlaresVolume = FindSunFlaresVolume();
					GameObject gameObject = null;
					if (_SunFlaresVolume == null)
					{
						new GameObject("Scene Settings", typeof(SunFlareSettings));
					}
					else
					{
						gameObject = _SunFlaresVolume.gameObject;
						_instance = gameObject.GetComponent<SunFlareSettings>();
					}
					if (_instance == null)
					{
						_instance = gameObject.AddComponent<SunFlareSettings>();
					}
				}
			}
			return _instance;
		}
	}

	private static Volume FindSunFlaresVolume()
	{
		Volume[] array = Object.FindObjectsOfType<Volume>();
		foreach (Volume volume in array)
		{
			if (volume.sharedProfile != null && volume.sharedProfile.Has<SunFlares>())
			{
				_SunFlaresVolume = volume;
				return volume;
			}
		}
		return null;
	}

	private unsafe void OnEnable()
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_0007: Stack underflow*/;
		_ = 12398898f;
		/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void OnDisable()
	{
		_instance = null;
	}

	private unsafe void Start()
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_0007: Stack underflow*/;
		_ = 12398898f;
		/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public SunFlareSettings()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
