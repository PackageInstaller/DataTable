using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/Unit位置角度设置")]
public class DzDarkUnitTransCtrl : DzPlayableAssetBase
{
	[SerializeField]
	private EJPAJLKBCMA ctrlUnitType;

	[SerializeField]
	private uint unitId;

	[SerializeField]
	public OGKICHOLEEK DzUnitTransChange;

	[CompilerGenerated]
	private readonly double PLMINEJACMI__BackingField;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "UnitTransformCtrl";

	public override double duration
	{
		[CompilerGenerated]
		get
		{
			return PLMINEJACMI__BackingField;
		}
	}

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		return JIIDFEPFEID.HKMIGCJLPHO<NHHNINOFDBL>(this);
	}
}
