using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public abstract class LNPJOBLDDJF
{
	private static Dictionary<string, Object> OEGPHBIANHI = new Dictionary<string, Object>();

	private static Dictionary<string, Dictionary<BCLOKMAGCIO, Material>> BMAMMJOHOCL = new Dictionary<string, Dictionary<BCLOKMAGCIO, Material>>();

	public static ABAIDPCHJDJ INDDMBILHMG = new ABAIDPCHJDJ();

	public static void HBLIAAAFPEH()
	{
		foreach (KeyValuePair<string, Object> item in OEGPHBIANHI)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
			}
		}
		OEGPHBIANHI.Clear();
		foreach (KeyValuePair<string, Dictionary<BCLOKMAGCIO, Material>> item2 in BMAMMJOHOCL)
		{
			foreach (KeyValuePair<BCLOKMAGCIO, Material> item3 in item2.Value)
			{
				if (item3.Value != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item3.Value);
				}
			}
		}
		BMAMMJOHOCL.Clear();
	}

	public abstract void BMEONLINMNA(MaskableGraphic IMBCFDACICP, Object MHKLKGLANFF);

	public abstract bool IOHHOHOIOKO(MaskableGraphic IMBCFDACICP);

	protected unsafe bool IGHOOPNAEBI(string LBAGFFMFJLC, string JLMCCIKDGNK)
	{
		if (string.IsNullOrEmpty(LBAGFFMFJLC) || string.IsNullOrEmpty(JLMCCIKDGNK))
		{
			return false;
		}
		if (LBAGFFMFJLC.Length < JLMCCIKDGNK.Length)
		{
			return false;
		}
		fixed (char* ptr = LBAGFFMFJLC)
		{
			fixed (char* ptr2 = JLMCCIKDGNK)
			{
				int num = LBAGFFMFJLC.Length - 1;
				for (int num2 = JLMCCIKDGNK.Length - 1; num2 >= 0; num2--)
				{
					if (ptr[num] != ptr2[num2])
					{
						return false;
					}
					num--;
				}
			}
		}
		return true;
	}

	protected LNPJOBLDDJF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected Material BNLNOINCDOG(string FFEGMLGELLA, BCLOKMAGCIO PAPJDGEPNMB)
	{
		Material value = null;
		if (!BMAMMJOHOCL.TryGetValue(FFEGMLGELLA, out var value2))
		{
			value2 = new Dictionary<BCLOKMAGCIO, Material>();
			BMAMMJOHOCL.Add(FFEGMLGELLA, value2);
		}
		if (value2.TryGetValue(PAPJDGEPNMB, out value))
		{
			return value;
		}
		string lJOKKHADJFE = "Assets/_UI/Fonts/" + FFEGMLGELLA + " " + PAPJDGEPNMB.ToString() + ".mat";
		value = Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<Material>(lJOKKHADJFE);
		if (value != null)
		{
			value2.Add(PAPJDGEPNMB, value);
		}
		return value;
	}

	protected static T DNBGJJIALIF<T>(string CJBFHLAAEMM) where T : Object
	{
		if (OEGPHBIANHI.TryGetValue(CJBFHLAAEMM, out var value) && value != null)
		{
			return value as T;
		}
		value = Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<T>(CJBFHLAAEMM);
		if (value != null)
		{
			OEGPHBIANHI.set_Item(CJBFHLAAEMM, value);
		}
		return value as T;
	}
}
