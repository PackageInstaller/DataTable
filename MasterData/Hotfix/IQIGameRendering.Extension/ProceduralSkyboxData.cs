using UnityEngine;

public class ProceduralSkyboxData : ScriptableObject
{
	public Material proceduralMaterial;

	public Material side6Material;

	public Gradient sunColor = new Gradient();

	public Gradient moonColor = new Gradient();

	public Gradient daySkyColor = new Gradient();

	public Gradient nightSkyColor = new Gradient();

	public Gradient daySkyLineColor = new Gradient();

	public Gradient nightSkyLineColor = new Gradient();

	public Gradient sunMieColor = new Gradient();

	public Gradient moonMieColor = new Gradient();

	public Gradient cloudDarkColor = new Gradient();

	public Gradient cloudBrightColor = new Gradient();

	public Gradient lightColor = new Gradient();

	public Gradient fogColor = new Gradient();
}
