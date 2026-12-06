using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GF2GestureDebug : MonoBehaviour
{
	protected static GF2GestureDebug HIBKCGELMJI;

	public Reporter Reporter;

	public bool IsShowGestureLog;

	public static int[] DebugPWD = new int[12]
	{
		273, 273, 274, 274, 276, 275, 276, 275, 98, 97,
		98, 97
	};

	public bool IsOpenAndroidDebug;

	public bool IsOpenPCDebug;

	public List<int> InputPWD = new List<int>();

	[SerializeField]
	public List<GF2GestureDebugImage> GF2GestureDebugImages;

	public static GF2GestureDebug IMEHFOJFKKB => HIBKCGELMJI;

	private void OALOMHABJMN(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE != DebugPWD[0])
		{
			CHMMHDJODBF();
		}
	}

	private void JCLJFOIFPHF()
	{
	}

	private void GGANELHFCAM()
	{
		if (IsOpenPCDebug)
		{
			return;
		}
		if (InputPWD.Count == DebugPWD.Length)
		{
			IsOpenPCDebug = true;
			InputPWD.Clear();
		}
		else if (Input.anyKeyDown)
		{
			int value = DebugPWD[InputPWD.Count];
			KeyCode keyCode = (KeyCode)Enum.ToObject(typeof(KeyCode), value);
			if (Input.GetKeyDown(keyCode))
			{
				InputPWD.Add((int)keyCode);
			}
			else
			{
				InputPWD.Clear();
			}
		}
	}

	private void OPMLFHONKHL()
	{
		if (GF2GestureDebugImages != null)
		{
			Vector2[] array = new Vector2[4]
			{
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(0f, 0f),
				new Vector2(1f, 0f)
			};
			string text = "";
			for (int i = 0; i < DebugPWD.Length; i++)
			{
				int num = DebugPWD[i];
				text = text + num + ", ";
			}
			for (int j = 0; j < GF2GestureDebugImages.Count; j++)
			{
				GF2GestureDebugImage gF2GestureDebugImage = GF2GestureDebugImages.get_Item(j);
				gF2GestureDebugImage.DIGOJDHEGMN(GKDFKOIPDKC);
				gF2GestureDebugImage.LBLKBMOLPIP(array[j]);
			}
		}
	}

	private bool HOFMEEAHMKO()
	{
		return IsOpenPCDebug;
	}

	public void MDDBIEDOKAH(bool HAGLNLAFGNA)
	{
	}

	private bool OOBBAFJOCKE()
	{
		return IsOpenAndroidDebug;
	}

	public void FJMIPKGKEHC(bool ECACABAAFDJ)
	{
		IsShowGestureLog = ECACABAAFDJ;
	}

	public bool KNMCBBJBAFB()
	{
		if (Debug.isDebugBuild)
		{
			return true;
		}
		if (!Singleton<ANOHKGCHPHH>.Instance.FBLIKIPELPP)
		{
			return false;
		}
		return HOFMEEAHMKO();
	}

	public virtual void OnDestroy()
	{
		HIBKCGELMJI = null;
	}

	private void Update()
	{
		GGANELHFCAM();
	}

	public void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
		else
		{
			Debug.LogError("Repeat XComponentSingleton" + typeof(GF2GestureDebug));
		}
		JCLJFOIFPHF();
	}

	public void CHMMHDJODBF(int JBEIADEKBDP = -1)
	{
		foreach (GF2GestureDebugImage gF2GestureDebugImage in GF2GestureDebugImages)
		{
			if (gF2GestureDebugImage.Index != JBEIADEKBDP)
			{
				gF2GestureDebugImage.EPDKAKLDBIC();
			}
		}
		InputPWD.Clear();
	}

	private void GKDFKOIPDKC(bool JNFINIOCLBP, int JFDBEBMJNEE)
	{
		if (IsShowGestureLog)
		{
			if (DebugPWD != null)
			{
				_ = DebugPWD.LongLength;
			}
			if (InputPWD != null)
			{
				_ = InputPWD.Count;
				_ = 0;
			}
		}
		if (!IsOpenAndroidDebug)
		{
			if (JFDBEBMJNEE == DebugPWD[0])
			{
				CHMMHDJODBF(JFDBEBMJNEE);
				InputPWD.Add(JFDBEBMJNEE);
			}
			else if ((InputPWD.Count > 0 && InputPWD.get_Item(0) != DebugPWD[0]) || InputPWD.Count >= DebugPWD.Length)
			{
				CHMMHDJODBF();
			}
			else if (DebugPWD[InputPWD.Count] == JFDBEBMJNEE)
			{
				InputPWD.Add(JFDBEBMJNEE);
				MMCFOOHPCHF();
			}
			else
			{
				CHMMHDJODBF();
			}
		}
	}

	public void OBPIIOCMJAD(Reporter IDDJEJBAKMJ)
	{
		Reporter = IDDJEJBAKMJ;
	}

	private void MMCFOOHPCHF()
	{
		if (InputPWD.Count == DebugPWD.Length)
		{
			for (int i = 0; i < InputPWD.Count; i++)
			{
				if (InputPWD.get_Item(i) != DebugPWD[i])
				{
					IsOpenAndroidDebug = false;
					return;
				}
			}
			IsOpenAndroidDebug = true;
		}
		else
		{
			IsOpenAndroidDebug = false;
		}
	}
}
