using UnityEngine;
using UnityEngine.UI;

public static class LIDHFIKMHGB
{
	public static void CCMJGBPBCGI(Transform GEEAGJKNEPL, MHCNEIAEAKH DJHKCIMONGH)
	{
		Image component = GEEAGJKNEPL.Find("IconNor").GetComponent<Image>();
		if (!(component == null))
		{
			component.color = CLMBPFLCMDI(DJHKCIMONGH);
		}
	}

	public static Color CLMBPFLCMDI(MHCNEIAEAKH DJHKCIMONGH)
	{
		return DJHKCIMONGH switch
		{
			MHCNEIAEAKH.Black => new Color(0.102f, 0.1725f, 0.2f), 
			MHCNEIAEAKH.Default => new Color(0.7882f, 0.7843f, 0.8078f), 
			_ => new Color(0.7882f, 0.7843f, 0.8078f), 
		};
	}
}
