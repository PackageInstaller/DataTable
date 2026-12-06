using System.Collections.Generic;
using UnityEngine;

namespace IWanna.EditorMono;

public class BackgroundMono : MonoBehaviour
{
	public KCNCGLJFFMN BgEnum;

	private SpriteRenderer JPOFFHHMLDM;

	public string NDOOMPLEEBK()
	{
		return BDEFENNKDGN(BgEnum, transform.position.x, transform.position.y, transform.localScale.x, transform.localScale.y);
	}

	private string LOCOPPIBNKO()
	{
		return BgEnum switch
		{
			KCNCGLJFFMN.A => "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ActivityPlatform_Back01.png", 
			KCNCGLJFFMN.B => "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ActivityPlatform_Back02.png", 
			KCNCGLJFFMN.AutumnBack => "Assets/ArtsResource/Scene/ThemeActivity/ActivityPlatform/Commoon/Textures/ActivityPlatform_Back03.png", 
			_ => "", 
		};
	}

	public BackgroundMono()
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

	public void LPGHBBNLIFA(bool KAKPGKPKHFL = false)
	{
		JPOFFHHMLDM = gameObject.AddComponent<SpriteRenderer>();
		FNOAEGPOJKD.HLBHOANMMLK(JPOFFHHMLDM, LOCOPPIBNKO(), KAKPGKPKHFL);
	}

	public void KAHDGHAEOPC(string DMLAAAJAFLL)
	{
		NECDOPLNAPI(DMLAAAJAFLL, out var EKDKKKFPMMI, out var PLMGEHDBGHL, out var DICDPMKDPDN, out var FBLKFLFEGKO, out var AKLJBIAOCOD);
		BgEnum = EKDKKKFPMMI;
		Vector3 position = transform.position;
		position.x = PLMGEHDBGHL;
		position.y = DICDPMKDPDN;
		transform.position = position;
		Vector3 localScale = transform.localScale;
		localScale.x = FBLKFLFEGKO;
		localScale.y = AKLJBIAOCOD;
		transform.localScale = localScale;
	}

	public static void NECDOPLNAPI(string DMLAAAJAFLL, out KCNCGLJFFMN EKDKKKFPMMI, out float PLMGEHDBGHL, out float DICDPMKDPDN, out float FBLKFLFEGKO, out float AKLJBIAOCOD)
	{
		PLMGEHDBGHL = 0f;
		DICDPMKDPDN = 0f;
		FBLKFLFEGKO = 1f;
		AKLJBIAOCOD = 1f;
		EKDKKKFPMMI = (KCNCGLJFFMN)0;
		if (!string.IsNullOrEmpty(DMLAAAJAFLL))
		{
			string[] array = DMLAAAJAFLL.Split('_');
			if (array.Length >= 5)
			{
				int.TryParse(array[0], out var result);
				EKDKKKFPMMI = (KCNCGLJFFMN)result;
				float.TryParse(array[1], out PLMGEHDBGHL);
				float.TryParse(array[2], out DICDPMKDPDN);
				float.TryParse(array[3], out FBLKFLFEGKO);
				float.TryParse(array[4], out AKLJBIAOCOD);
			}
		}
	}

	public static string BDEFENNKDGN(KCNCGLJFFMN EKDKKKFPMMI, float PLMGEHDBGHL, float DICDPMKDPDN, float FBLKFLFEGKO, float AKLJBIAOCOD)
	{
		return $"{(int)EKDKKKFPMMI}_{PLMGEHDBGHL}_{DICDPMKDPDN}_{FBLKFLFEGKO}_{AKLJBIAOCOD}";
	}

	public static string KFCFHCOKLAJ()
	{
		BackgroundMono[] array = LICACCHIBEC();
		if (array == null || array.Length == 0)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		BackgroundMono[] array2 = array;
		foreach (BackgroundMono backgroundMono in array2)
		{
			if (backgroundMono != null)
			{
				list.Add(backgroundMono.NDOOMPLEEBK());
			}
		}
		return string.Join(",", list);
	}

	public static BackgroundMono[] LICACCHIBEC()
	{
		return Object.FindObjectsOfType<BackgroundMono>();
	}
}
