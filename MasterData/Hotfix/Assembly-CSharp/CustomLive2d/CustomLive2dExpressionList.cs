using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dExpressionList : ScriptableObject
{
	[SerializeField]
	public CustomLive2dExpressionData[] ListExpression;

	[SerializeField]
	public int DrawableCount;

	public void AJCOJCMIPFJ(int DDAOIHHCADB, string ELCCGHFPCJJ, int EKBHLHACOJD, string BLDBPLGAPEH, CustomLive2dDrawableData IKJAJAGAAOA)
	{
		if (ListExpression != null && DDAOIHHCADB < ListExpression.Length)
		{
			ListExpression[DDAOIHHCADB].AJCOJCMIPFJ(EKBHLHACOJD, BLDBPLGAPEH, IKJAJAGAAOA);
		}
	}

	public void HBBINMMJLAM(int DDAOIHHCADB, string ELCCGHFPCJJ, string[] ADFNDAOIILE, float CEOGIOIBGAE = 0f)
	{
		if (ListExpression[DDAOIHHCADB] == null)
		{
			CustomLive2dExpressionData customLive2dExpressionData = ScriptableObject.CreateInstance<CustomLive2dExpressionData>();
			customLive2dExpressionData.name = ELCCGHFPCJJ;
			customLive2dExpressionData.MouthOpenValue = CEOGIOIBGAE;
			customLive2dExpressionData.LPGHBBNLIFA(ELCCGHFPCJJ, ADFNDAOIILE);
			ListExpression[DDAOIHHCADB] = customLive2dExpressionData;
		}
	}

	public void LPGHBBNLIFA(int GPBIPNLGMJB)
	{
		ListExpression = new CustomLive2dExpressionData[GPBIPNLGMJB];
	}

	public CustomLive2dExpressionList()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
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
