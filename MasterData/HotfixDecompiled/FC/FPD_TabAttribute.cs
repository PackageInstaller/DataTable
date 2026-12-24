public class FPD_TabAttribute : PropertyAttribute
{
	public string HeaderText;

	public float R;

	public float G;

	public float B;

	public string IconContent;

	public string ResourcesIconPath;

	public int IconSize;

	public string FoldVariable;

	public FPD_TabAttribute(string headerText, float r = 0.5f, float g = 0.5f, float b = 1f, string iconContent = "", string resourcesIconPath = "", int iconSize = 24, string foldVariable = "")
	{
		HeaderText = headerText;
		R = r;
		G = g;
		B = b;
		IconContent = iconContent;
		ResourcesIconPath = resourcesIconPath;
		IconSize = iconSize;
		FoldVariable = foldVariable;
	}
}
