using System;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Serializable]
public struct FBTAddBuffInfo
{
	[Name("BuffId", 0)]
	public int BuffId;

	[Name("Buff层数", 0)]
	public int Stack;
}
