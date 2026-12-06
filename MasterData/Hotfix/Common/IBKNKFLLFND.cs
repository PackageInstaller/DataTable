using System;
using System.Collections.Generic;

internal class IBKNKFLLFND : NIFFDGHKJJJ
{
	private Dictionary<Type, global::CBJBMMNFNCJ<object>> AKICMCJLCFH = new Dictionary<Type, global::CBJBMMNFNCJ<object>>();

	public T EFNGODLGPNI<T>() where T : NDNCLKONPHL
	{
		Type typeFromHandle = typeof(T);
		if (AKICMCJLCFH.ContainsKey(typeFromHandle))
		{
			return (T)AKICMCJLCFH.get_Item(typeFromHandle).KIOMHMGBHLJ();
		}
		global::CBJBMMNFNCJ<object> cBJBMMNFNCJ = new global::CBJBMMNFNCJ<object>(16);
		AKICMCJLCFH.Add(typeFromHandle, cBJBMMNFNCJ);
		return (T)cBJBMMNFNCJ.KIOMHMGBHLJ();
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void EBOAHMIEDJI<T>(T AAKDAINNPBB) where T : NDNCLKONPHL
	{
		Type typeFromHandle = typeof(T);
		if (AKICMCJLCFH.ContainsKey(typeFromHandle))
		{
			AKICMCJLCFH.get_Item(typeFromHandle).GCOIBHGFMOC(AAKDAINNPBB);
		}
	}

	public void GCOIBHGFMOC()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
