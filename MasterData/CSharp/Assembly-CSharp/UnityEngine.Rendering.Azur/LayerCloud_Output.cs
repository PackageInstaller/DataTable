using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LayerCloud_Output
{
	public float alpha_Top;

	public float alpha_Middle;

	public float alpha_Bottom;

	[Header("Base")]
	[ColorUsage(false, true)]
	public Color bright;

	[ColorUsage(false, true)]
	public Color dark;

	[ColorUsage(false, true)]
	public Color edge;

	[Header("Sun Near")]
	public float sunRadius;

	[ColorUsage(false, true)]
	public Color sunBright;

	[ColorUsage(false, true)]
	public Color sunDark;

	[ColorUsage(false, true)]
	public Color sunEdge;

	[Header("Wisp")]
	[ColorUsage(true, true)]
	public Color wisp;

	[Header("Fog Intensity")]
	public float fog_Top;

	[Curve(0f, 0f, 1f, 1f)]
	[Tooltip("雾效强度")]
	public float fog_Middle;

	[Curve(0f, 0f, 1f, 1f)]
	[Tooltip("雾效强度")]
	public float fog_Bottom;

	public void Mul(float mul)
	{
		alpha_Top *= mul;
		alpha_Middle *= mul;
		alpha_Bottom *= mul;
		bright *= mul;
		dark *= mul;
		edge *= mul;
		sunRadius *= mul;
		sunBright *= mul;
		sunDark *= mul;
		sunEdge *= mul;
		wisp *= mul;
		fog_Top *= mul;
		fog_Bottom *= mul;
		fog_Middle *= mul;
	}

	public void Mix(LayerCloud_Output output, float weight)
	{
		alpha_Top += output.alpha_Top * weight;
		alpha_Middle += output.alpha_Middle * weight;
		alpha_Bottom += output.alpha_Bottom * weight;
		bright += output.bright * weight;
		dark += output.dark * weight;
		edge += output.edge * weight;
		sunRadius += output.sunRadius * weight;
		sunBright += output.sunBright * weight;
		sunDark += output.sunDark * weight;
		sunEdge += output.sunEdge * weight;
		wisp += output.wisp * weight;
		fog_Top += output.fog_Top * weight;
		fog_Middle += output.fog_Middle * weight;
		fog_Bottom += output.fog_Bottom * weight;
	}
}
