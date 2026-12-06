using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[LCKEAHJOPBF(ONHPIAFNBKA.No)]
public class LJFIALAHADH
{
	public static Dictionary<Type, CBEMBKFNLLH> OCBOMDOOCDH = new Dictionary<Type, CBEMBKFNLLH>();

	public static bool BGNLBNFKDCL(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == typeof(bool) || PAPJDGEPNMB == typeof(int) || PAPJDGEPNMB == typeof(uint) || PAPJDGEPNMB == typeof(float) || PAPJDGEPNMB == typeof(string) || PAPJDGEPNMB == typeof(char) || PAPJDGEPNMB == typeof(byte) || PAPJDGEPNMB == typeof(sbyte) || PAPJDGEPNMB == typeof(decimal) || PAPJDGEPNMB == typeof(double) || PAPJDGEPNMB == typeof(long) || PAPJDGEPNMB == typeof(ulong) || PAPJDGEPNMB == typeof(IntPtr) || PAPJDGEPNMB == typeof(UIntPtr) || PAPJDGEPNMB == typeof(short) || PAPJDGEPNMB == typeof(ushort))
		{
			return true;
		}
		return false;
	}

	public static FDJEAHAOCFE EDGHPJJFJPP(object BPNAMLNEDMJ, bool IAMMKDFIHGO)
	{
		object bPNAMLNEDMJ = BPNAMLNEDMJ;
		if (BPNAMLNEDMJ.GetType() == typeof(GBEHLFGGCCD))
		{
			bPNAMLNEDMJ = CDPOCEPJBCC.FFIDBACBGBP(((GBEHLFGGCCD)BPNAMLNEDMJ).GLDGLGAHGKL);
		}
		FDJEAHAOCFE fDJEAHAOCFE = null;
		try
		{
			return BOMNKFIBLFK(bPNAMLNEDMJ, IAMMKDFIHGO);
		}
		catch
		{
			return new FDJEAHAOCFE();
		}
	}

	public static void FCNODNEJIAO()
	{
		CDPOCEPJBCC.KGMHJINBNED();
	}

	public static List<PropertyInfo> MODEAEHDFAB(Type PAPJDGEPNMB)
	{
		List<PropertyInfo> list = new List<PropertyInfo>();
		Type type = PAPJDGEPNMB;
		while (type != null)
		{
			PropertyInfo[] properties = PAPJDGEPNMB.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
			if (properties.Length != 0)
			{
				PropertyInfo[] array = properties;
				foreach (PropertyInfo propertyInfo in array)
				{
					if (!BEFHDAIEBJL(list, propertyInfo.Name))
					{
						list.Add(propertyInfo);
					}
				}
			}
			type = type.BaseType;
		}
		return list;
	}

	public static List<FieldInfo> IABGEBDIELH(Type PAPJDGEPNMB)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		Type type = PAPJDGEPNMB;
		while (type != null)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (fields.Length != 0)
			{
				FieldInfo[] array = fields;
				foreach (FieldInfo item in array)
				{
					list.Add(item);
				}
			}
			type = type.BaseType;
		}
		return list;
	}

	public static List<GameObject> CDLCPNFMLMN(GameObject LLJMDMEOLKJ)
	{
		List<GameObject> list = new List<GameObject>();
		if (LLJMDMEOLKJ != null)
		{
			foreach (Transform item in LLJMDMEOLKJ.transform)
			{
				GameObject gameObject = item.gameObject;
				if (gameObject != null)
				{
					list.Add(gameObject);
				}
			}
		}
		return list;
	}

	public static CBEMBKFNLLH KJLAPPLKAAI(Type PAPJDGEPNMB)
	{
		if (OCBOMDOOCDH.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		value = new CBEMBKFNLLH();
		value.JMEANDNHGMI = KBGAMELKNBA(PAPJDGEPNMB);
		value.KAMLBOAHDOO = $"<C# Object> ({value.JMEANDNHGMI})";
		value.NCNLJJDIAOC = IABGEBDIELH(PAPJDGEPNMB);
		value.GDFKNGDGPMK = MODEAEHDFAB(PAPJDGEPNMB);
		OCBOMDOOCDH.set_Item(PAPJDGEPNMB, value);
		return value;
	}

	public static FDJEAHAOCFE BOMNKFIBLFK(object BPNAMLNEDMJ, bool IAMMKDFIHGO)
	{
		FDJEAHAOCFE fDJEAHAOCFE = new FDJEAHAOCFE();
		if (BPNAMLNEDMJ == null)
		{
			fDJEAHAOCFE.HEFNMPNECFI("null");
			return fDJEAHAOCFE;
		}
		Type type = BPNAMLNEDMJ.GetType();
		if (BGNLBNFKDCL(type))
		{
			if (type == typeof(bool))
			{
				fDJEAHAOCFE.HEFNMPNECFI(((bool)BPNAMLNEDMJ) ? "true" : "false");
			}
			else if (type == typeof(string))
			{
				fDJEAHAOCFE.HEFNMPNECFI("\"" + (string)BPNAMLNEDMJ + "\"");
			}
			else
			{
				fDJEAHAOCFE.HEFNMPNECFI(BPNAMLNEDMJ.ToString());
			}
		}
		else if (type.IsEnum)
		{
			fDJEAHAOCFE.HEFNMPNECFI(BPNAMLNEDMJ.ToString());
		}
		else if (type == typeof(ArrayList))
		{
			ArrayList arrayList = (ArrayList)BPNAMLNEDMJ;
			fDJEAHAOCFE.HEFNMPNECFI($"<C# ArrayList> Count = {arrayList.Count}");
			if (IAMMKDFIHGO)
			{
				int num = 0;
				foreach (object item in arrayList)
				{
					string lOFOELMBDBM = num.ToString();
					fDJEAHAOCFE.LNILLCFJMOJ(lOFOELMBDBM, item);
					num++;
				}
			}
		}
		else if (type == typeof(Hashtable))
		{
			Hashtable hashtable = (Hashtable)BPNAMLNEDMJ;
			fDJEAHAOCFE.HEFNMPNECFI($"<C# Hashtable> Count = {hashtable.Count}");
			if (IAMMKDFIHGO)
			{
				foreach (object key in hashtable.Keys)
				{
					string lOFOELMBDBM2 = key.ToString();
					fDJEAHAOCFE.LNILLCFJMOJ(lOFOELMBDBM2, hashtable.get_Item(key));
				}
			}
		}
		else if (type.IsArray)
		{
			Array array = (Array)BPNAMLNEDMJ;
			fDJEAHAOCFE.HEFNMPNECFI($"<C# Array> Length = {array.Length}");
			if (IAMMKDFIHGO)
			{
				int num2 = 0;
				foreach (object item2 in array)
				{
					string lOFOELMBDBM3 = num2.ToString();
					fDJEAHAOCFE.LNILLCFJMOJ(lOFOELMBDBM3, item2);
					num2++;
				}
			}
		}
		else
		{
			CBEMBKFNLLH cBEMBKFNLLH = KJLAPPLKAAI(type);
			if (cBEMBKFNLLH != null)
			{
				fDJEAHAOCFE.HEFNMPNECFI(cBEMBKFNLLH.KAMLBOAHDOO);
				if (IAMMKDFIHGO)
				{
					if (type == typeof(GameObject))
					{
						GameObject gameObject = (GameObject)BPNAMLNEDMJ;
						Component[] components = gameObject.GetComponents(typeof(Component));
						int num3 = 0;
						Component[] array2 = components;
						foreach (Component component in array2)
						{
							Type type2 = component.GetType();
							bool flag = type2.IsSubclassOf(typeof(MonoBehaviour));
							string lOFOELMBDBM4 = string.Format("Component_{0}_{1}{2}", num3, type2.Name, flag ? "_Script" : "");
							fDJEAHAOCFE.LNILLCFJMOJ(lOFOELMBDBM4, component);
							num3++;
						}
						List<GameObject> list = CDLCPNFMLMN(gameObject);
						num3 = 0;
						foreach (GameObject item3 in list)
						{
							string lOFOELMBDBM5 = $"Child_{num3}_{item3.name}";
							fDJEAHAOCFE.LNILLCFJMOJ(lOFOELMBDBM5, item3);
							num3++;
						}
					}
					foreach (FieldInfo item4 in cBEMBKFNLLH.NCNLJJDIAOC)
					{
						object value = item4.GetValue(BPNAMLNEDMJ);
						string name = item4.Name;
						fDJEAHAOCFE.LNILLCFJMOJ(name, value);
					}
					foreach (PropertyInfo item5 in cBEMBKFNLLH.GDFKNGDGPMK)
					{
						object bPNAMLNEDMJ = null;
						try
						{
							bPNAMLNEDMJ = item5.GetValue(BPNAMLNEDMJ, null);
						}
						catch (Exception)
						{
						}
						string name2 = item5.Name;
						fDJEAHAOCFE.LNILLCFJMOJ(name2, bPNAMLNEDMJ);
					}
				}
			}
		}
		return fDJEAHAOCFE;
	}

	public static bool BEFHDAIEBJL(List<PropertyInfo> HMCOMHLAFEH, string LOFOELMBDBM)
	{
		foreach (PropertyInfo item in HMCOMHLAFEH)
		{
			if (item.Name == LOFOELMBDBM)
			{
				return true;
			}
		}
		return false;
	}

	public LJFIALAHADH()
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

	public static string KBGAMELKNBA(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB.Namespace == "")
		{
			return PAPJDGEPNMB.Name;
		}
		return PAPJDGEPNMB.Namespace + "." + PAPJDGEPNMB.Name;
	}
}
