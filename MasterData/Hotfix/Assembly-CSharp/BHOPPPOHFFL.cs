using System;
using System.Collections.Generic;
using HT.Framework;
using UnityEngine;

public class BHOPPPOHFFL : MCKDKOLAOEB.ANINKHPPHEN
{
	private Color LDJMKDBBCHG = Color.white;

	private List<PHEJCDIMGGO> MMPDKICIOGI = new List<PHEJCDIMGGO>();

	private int OCJIIDHJMNB = -1;

	private int FDHEGCBHANG;

	private int GAPGNPDNANH;

	private int DIMCHLOBNBP;

	private int FFOGKAFPIGP;

	private bool BGNPEOJMNJI = true;

	private bool CKFLAJHENHA = true;

	private bool MDNIKMAODJP = true;

	private bool HNFDNEHAIHK = true;

	private Vector2 DHKGJFLBGNG = Vector2.zero;

	private Vector2 EDCMJEEDDGM = Vector2.zero;

	private PHEJCDIMGGO ANJKJKLGDIP = new PHEJCDIMGGO();

	public override void FAGHHFMMNLH()
	{
		Application.logMessageReceived += GNPOBPKODEM;
	}

	public BHOPPPOHFFL(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	private void GNPOBPKODEM(string FJPEDDJOIPP, string OKCDJEBPNLL, LogType PAPJDGEPNMB)
	{
		PHEJCDIMGGO aNJKJKLGDIP = ANJKJKLGDIP;
		aNJKJKLGDIP.FJGEBJEBPJG = DateTime.Now.ToString("HH:mm:ss");
		aNJKJKLGDIP.FDGEILFLDCM = FJPEDDJOIPP;
		aNJKJKLGDIP.OCECKAFCOOI = OKCDJEBPNLL;
		switch (PAPJDGEPNMB)
		{
		case LogType.Assert:
			aNJKJKLGDIP.NLCEOGLCJCH = "Fatal";
			FFOGKAFPIGP++;
			break;
		case LogType.Error:
		case LogType.Exception:
			aNJKJKLGDIP.NLCEOGLCJCH = "Error";
			DIMCHLOBNBP++;
			break;
		case LogType.Warning:
			aNJKJKLGDIP.NLCEOGLCJCH = "Warning";
			GAPGNPDNANH++;
			break;
		case LogType.Log:
			aNJKJKLGDIP.NLCEOGLCJCH = "Info";
			FDHEGCBHANG++;
			break;
		}
		aNJKJKLGDIP.MOLMKCBPIAH = "[" + IBBCCIFKNNG(aNJKJKLGDIP.NLCEOGLCJCH) + "] [" + aNJKJKLGDIP.FJGEBJEBPJG + "] " + aNJKJKLGDIP.FDGEILFLDCM;
		MMPDKICIOGI.Add(aNJKJKLGDIP);
		if (GAPGNPDNANH > 0)
		{
			LDJMKDBBCHG = Color.yellow;
		}
		if (DIMCHLOBNBP > 0)
		{
			LDJMKDBBCHG = Color.red;
		}
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void OONPKLNIDAK()
	{
		Application.logMessageReceived -= GNPOBPKODEM;
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		if (GUILayout.Button(IBBCCIFKNNG("Clear"), GUILayout.Width(60f), GUILayout.Height(20f)))
		{
			Gf2DebugManager.NEHNHKGKEHF.debugPool.LOGCFBDBEHB(MMPDKICIOGI);
			FFOGKAFPIGP = 0;
			GAPGNPDNANH = 0;
			DIMCHLOBNBP = 0;
			FDHEGCBHANG = 0;
			OCJIIDHJMNB = -1;
			LDJMKDBBCHG = Color.white;
		}
		GUI.contentColor = (BGNPEOJMNJI ? Color.white : Color.gray);
		BGNPEOJMNJI = GUILayout.Toggle(BGNPEOJMNJI, string.Format("{0} [{1}]", IBBCCIFKNNG("Info"), FDHEGCBHANG), GUILayout.Height(20f));
		GUI.contentColor = (CKFLAJHENHA ? Color.white : Color.gray);
		CKFLAJHENHA = GUILayout.Toggle(CKFLAJHENHA, string.Format("{0} [{1}]", IBBCCIFKNNG("Warning"), GAPGNPDNANH), GUILayout.Height(20f));
		GUI.contentColor = (MDNIKMAODJP ? Color.white : Color.gray);
		MDNIKMAODJP = GUILayout.Toggle(MDNIKMAODJP, string.Format("{0} [{1}]", IBBCCIFKNNG("Error"), DIMCHLOBNBP), GUILayout.Height(20f));
		GUI.contentColor = (HNFDNEHAIHK ? Color.white : Color.gray);
		HNFDNEHAIHK = GUILayout.Toggle(HNFDNEHAIHK, string.Format("{0} [{1}]", IBBCCIFKNNG("Fatal"), FFOGKAFPIGP), GUILayout.Height(20f));
		GUI.contentColor = Color.white;
		GUILayout.EndHorizontal();
		DHKGJFLBGNG = GUILayout.BeginScrollView(DHKGJFLBGNG, "Box", GUILayout.Height(200f));
		for (int i = 0; i < MMPDKICIOGI.Count; i++)
		{
			bool flag = false;
			Color contentColor = Color.white;
			switch (MMPDKICIOGI.get_Item(i).NLCEOGLCJCH)
			{
			case "Fatal":
				flag = HNFDNEHAIHK;
				contentColor = Color.magenta;
				break;
			case "Error":
				flag = MDNIKMAODJP;
				contentColor = Color.red;
				break;
			case "Info":
				flag = BGNPEOJMNJI;
				contentColor = Color.white;
				break;
			case "Warning":
				flag = CKFLAJHENHA;
				contentColor = Color.yellow;
				break;
			}
			if (flag)
			{
				GUILayout.BeginHorizontal();
				GUI.contentColor = contentColor;
				if (GUILayout.Toggle(OCJIIDHJMNB == i, MMPDKICIOGI.get_Item(i).MOLMKCBPIAH))
				{
					OCJIIDHJMNB = i;
				}
				GUILayout.FlexibleSpace();
				GUI.contentColor = Color.white;
				GUILayout.EndHorizontal();
			}
		}
		GUILayout.EndScrollView();
		EDCMJEEDDGM = GUILayout.BeginScrollView(EDCMJEEDDGM, "Box");
		if (OCJIIDHJMNB != -1)
		{
			GUILayout.Label(MMPDKICIOGI.get_Item(OCJIIDHJMNB).FDGEILFLDCM + "\r\n\r\n" + MMPDKICIOGI.get_Item(OCJIIDHJMNB).OCECKAFCOOI);
		}
		GUILayout.EndScrollView();
	}
}
