using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseEntityBindPointComponent : TReusableEvtComponent
{
	public override uint MaxStore => 100u;

	public abstract Transform GetBindPoint(int pointId);

	public Transform GetBindPoint(EntityBindPointCommonType type)
	{
		return GetBindPoint((int)type);
	}

	public override void OnPoolReset()
	{
	}
}
