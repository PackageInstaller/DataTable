using System.Collections.Generic;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class EFFKFMJFMGB
{
	private GIBLGNHIBAB[] IJFEJPCDBKJ;

	public GIBLGNHIBAB[] MNOPONDEPEB => IJFEJPCDBKJ;

	public void PKBKGFGNFBL(KLEEELOBOAA JDFOKFJODHB)
	{
		if (JDFOKFJODHB == null)
		{
			return;
		}
		RepeatedField<NKPCJOIIJAG> repeatedField = JDFOKFJODHB.ACDBIDFPPPC;
		if (repeatedField == null || repeatedField.Count <= 0)
		{
			LoggerHelper.Error("DarKovConnectUserData SetData GateList is null");
			return;
		}
		List<GIBLGNHIBAB> list = new List<GIBLGNHIBAB>();
		for (int i = 0; i < repeatedField.Length; i++)
		{
			string text = repeatedField[i].LKJHIEJAJAL;
			if (text == null)
			{
				LoggerHelper.Error("DarKovConnectUserData SetData _address is null");
				continue;
			}
			string[] array = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array.Length < 2)
			{
				LoggerHelper.Error("DarKovConnectUserData SetData _address format Error");
				continue;
			}
			GIBLGNHIBAB item = new GIBLGNHIBAB
			{
				IJFEJPCDBKJ = array[0]
			};
			ushort.TryParse(array[1], out var result);
			item.ECMOCKMILON = result;
			list.Add(item);
		}
		IJFEJPCDBKJ = list.ToArray();
	}

	public EFFKFMJFMGB()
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

	public GIBLGNHIBAB EAKHHICFHPB()
	{
		int num = IJFEJPCDBKJ?.Length ?? 0;
		if (num <= 0)
		{
			return default;
		}
		int num2 = Random.Range(0, num);
		return IJFEJPCDBKJ[num2];
	}
}
