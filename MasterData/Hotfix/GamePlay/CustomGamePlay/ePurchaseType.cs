using System;

namespace CustomGamePlay;

[Flags]
public enum ePurchaseType
{
	Normal = 0,
	Preorder = 1,
	QuickBuy = 2,
	AI = 4
}
