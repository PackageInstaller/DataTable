using UnityEngine;

public class MFOLPCIEBIN : MCKDKOLAOEB.ANINKHPPHEN
{
	public MFOLPCIEBIN(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("Environment") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical("Box", GUILayout.Height(275f));
		GUILayout.Label(IBBCCIFKNNG("Product Name") + ": " + Application.productName);
		GUILayout.Label(IBBCCIFKNNG("Product Identifier") + ": " + Application.identifier);
		GUILayout.Label(IBBCCIFKNNG("Product Version") + ": " + Application.version);
		GUILayout.Label(IBBCCIFKNNG("Product DataPath") + ": " + Application.dataPath);
		GUILayout.Label(IBBCCIFKNNG("Company Name") + ": " + Application.companyName);
		GUILayout.Label(IBBCCIFKNNG("Unity Version") + ": " + Application.unityVersion);
		GUILayout.Label(IBBCCIFKNNG("Has Pro License") + ": " + IBBCCIFKNNG(Application.HasProLicense().ToString()));
		string text = IBBCCIFKNNG("NotReachable");
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			text = IBBCCIFKNNG("No Network");
		}
		else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
		{
			text = IBBCCIFKNNG("WiFi");
		}
		else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
		{
			text = IBBCCIFKNNG("Data Network");
		}
		GUILayout.Label(IBBCCIFKNNG("Internet State") + ": " + text);
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(IBBCCIFKNNG("Quit"), GUILayout.Height(20f)))
		{
			Application.Quit();
		}
		GUILayout.EndHorizontal();
	}
}
