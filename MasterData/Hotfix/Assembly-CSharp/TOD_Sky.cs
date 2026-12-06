using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class TOD_Sky : MonoBehaviour
{
	[CompilerGenerated]
	private int HIKEAKICKMI__BackingField;

	[CompilerGenerated]
	private int FNCEPONCLCD__BackingField;

	[CompilerGenerated]
	private Color AAGKJGEPPMP__BackingField;

	[CompilerGenerated]
	private Color MLBPCIKOBNO__BackingField;

	public Texture2D DitheringTexture;

	public int FFFDMLPLLMH
	{
		[CompilerGenerated]
		get
		{
			return HIKEAKICKMI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HIKEAKICKMI__BackingField = value;
		}
	}

	public int AOIEKJHKJMJ
	{
		[CompilerGenerated]
		get
		{
			return FNCEPONCLCD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNCEPONCLCD__BackingField = value;
		}
	}

	public Color HGAOPANKMGO
	{
		[CompilerGenerated]
		get
		{
			return AAGKJGEPPMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AAGKJGEPPMP__BackingField = value;
		}
	}

	public Color MLKLCPMCOKH
	{
		[CompilerGenerated]
		get
		{
			return MLBPCIKOBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLBPCIKOBNO__BackingField = value;
		}
	}

	private void HAJEGJIHIPJ()
	{
		Shader.SetGlobalTexture("TOD_BayerTexture", DitheringTexture);
		Shader.SetGlobalColor(FFFDMLPLLMH, MLKLCPMCOKH);
		Shader.SetGlobalColor(AOIEKJHKJMJ, HGAOPANKMGO);
	}

	public TOD_Sky()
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

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void NPDMGKJOMDO()
	{
		FFFDMLPLLMH = Shader.PropertyToID("TOD_SunSkyColor");
		AOIEKJHKJMJ = Shader.PropertyToID("TOD_MoonSkyColor");
	}
}
