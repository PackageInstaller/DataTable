using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("收回奇波元素")]
public class TArenaControlElementParams : TElementParams
{
	[Flags]
	public enum EArenaControlType
	{
		None = 0,
		Recall = 2,
		NoRecall = 4,
		NoSummon = 8,
		All = -1
	}

	public EArenaControlType ArenaControlType;

	public int Duration;

	public override EElementType EElementType => EElementType.ArenaControlElement;

	public override Type RuntimeType => typeof(ArenaControlElement);
}
