using System.Collections.Generic;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class OEPOFDAKBCJ
{
	private GGIPNFAELMM[] KEKELANMDNA;

	public GGIPNFAELMM[] MNOPONDEPEB => KEKELANMDNA;

	public void PKBKGFGNFBL(KLEEELOBOAA JDFOKFJODHB)
	{
		if (JDFOKFJODHB == null)
		{
			return;
		}
		RepeatedField<NKPCJOIIJAG> repeatedField = JDFOKFJODHB.ACDBIDFPPPC;
		if (repeatedField == null || repeatedField.Count <= 0)
		{
			LoggerHelper.Error("DzConnectUserData SetData GateList is null");
			return;
		}
		List<GGIPNFAELMM> list = new List<GGIPNFAELMM>();
		for (int i = 0; i < repeatedField.Length; i++)
		{
			string text = repeatedField[i].LKJHIEJAJAL;
			if (text == null)
			{
				LoggerHelper.Error("DzConnectUserData SetData _address is null");
				continue;
			}
			string[] array = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array.Length < 2)
			{
				LoggerHelper.Error("DzConnectUserData SetData _address format Error");
				continue;
			}
			GGIPNFAELMM item = new GGIPNFAELMM
			{
				IJFEJPCDBKJ = array[0]
			};
			ushort.TryParse(array[1], out var result);
			item.ECMOCKMILON = result;
			list.Add(item);
		}
		KEKELANMDNA = list.ToArray();
	}

	public GGIPNFAELMM EAKHHICFHPB()
	{
		int num = KEKELANMDNA.Length;
		if (num <= 0)
		{
			return default;
		}
		int num2 = Random.Range(0, num);
		return KEKELANMDNA[num2];
	}

	public OEPOFDAKBCJ()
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
}
