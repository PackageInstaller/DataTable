using UnityEngine;

[RequireComponent(typeof(Light))]
public class URPFlareLauncher : MonoBehaviour
{
	public bool directionalLight;

	public bool useLightIntensity;

	[SerializeField]
	public URPFlareAsset asset;

	[HideInInspector]
	public Light lightSource;

	private void OnEnable()
	{
		lightSource = GetComponent<Light>();
		Camera.main.GetComponent<URPLensFlare>().OGCOPCEHBKN(this);
	}

	private void Reset()
	{
		lightSource = GetComponent<Light>();
	}

	private void Update()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public URPFlareLauncher()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
