namespace Lens.Gameplay.Utility;

public class HSVColor
{
	public float h;

	public float s;

	public float v;

	public HSVColor(float h, float s, float v)
	{
		this.h = h;
		this.s = s;
		this.v = v;
	}

	public HSVColor(float h, float s, float v, float sv_modifier)
	{
		this.h = h;
		this.s = s * sv_modifier;
		this.v = v * sv_modifier;
	}

	public override string ToString()
	{
		return $"( {h}, {s}, {v} )";
	}
}
