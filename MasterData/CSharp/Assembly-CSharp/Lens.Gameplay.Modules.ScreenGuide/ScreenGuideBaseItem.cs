using Azur.Gameplay.Core;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.ScreenGuide;

public abstract class ScreenGuideBaseItem : IClass
{
	private static int _idGenerator;

	public int ID { get; private set; }

	public abstract EScreenGuideLogicType logicType { get; }

	public EScreenGuideShowFlag showFlag { get; private set; }

	public EGuideIconType iconType { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(VarList args, EScreenGuideShowFlag showFlag, EGuideIconType iconType = EGuideIconType.Normal_Sub)
	{
		ID = ++_idGenerator;
		SetShowFlag(showFlag);
		SetIconType(iconType);
		InitArgs(args);
	}

	public void SetShowFlag(EScreenGuideShowFlag showFlag)
	{
		this.showFlag = showFlag;
	}

	public void SetIconType(EGuideIconType iconType)
	{
		this.iconType = iconType;
	}

	protected abstract void InitArgs(VarList args);

	public abstract bool TryGetGuidePos(out Vector3 guidePos);

	public virtual void OnReset()
	{
		ID = 0;
	}
}
