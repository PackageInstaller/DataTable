using System;
using System.Reflection;

public static class OJBIHMMBJMH
{
	public static T PIHEOOHNIPD<T>(string JNKJGPLPKNN) where T : Enum
	{
		FieldInfo[] fields = typeof(T).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (Attribute.GetCustomAttribute(fieldInfo, typeof(EIIEDFOBHKE)) is EIIEDFOBHKE eIIEDFOBHKE && eIIEDFOBHKE.CBKAMNBKFLA == JNKJGPLPKNN)
			{
				return (T)fieldInfo.GetValue(null);
			}
		}
		throw new ArgumentException("No enum value found for description '" + JNKJGPLPKNN + "'", "description");
	}

	public static string AOGICOKKCMM(this Enum IMBDBDFDNLH)
	{
		EIIEDFOBHKE eIIEDFOBHKE = (EIIEDFOBHKE)Attribute.GetCustomAttribute(IMBDBDFDNLH.GetType().GetField(IMBDBDFDNLH.ToString()), typeof(EIIEDFOBHKE));
		if (eIIEDFOBHKE != null)
		{
			return eIIEDFOBHKE.CBKAMNBKFLA;
		}
		return IMBDBDFDNLH.ToString();
	}
}
